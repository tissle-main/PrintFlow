using System.Globalization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;
using PrintFlow.Application.Abstractions;
using PrintFlow.Application.Common;
using PrintFlow.Application.Errors;
using PrintFlow.Application.Users;
using PrintFlow.Domain.Users;
using PrintFlow.Infrastructure.Persistence;

namespace PrintFlow.Infrastructure.Identity;

internal sealed class IdentityService(
    UserManager<ApplicationUser> thisUserManager,
    PrintFlowDbContext thisDbContext,
    TimeProvider thisTimeProvider
) : IIdentityService
{
    #region Static
    private const string DuplicateEmailMessage = "A user with this email already exists.";

    private static UserResponse ToResponse(UserRow row)
    {
        return new UserResponse(
            Id: row.Id,
            Email: row.Email ?? "",
            Role: RoleIds.ToRole(row.RoleId),
            CreatedAt: row.CreatedAt
        );
    }
    private static void EnsureSucceeded(IdentityResult result)
    {
        if(result.Succeeded)
        {
            return;
        }
        if(result.Errors.Any(IsDuplicate))
        {
            throw new ConflictException(DuplicateEmailMessage);
        }
        Dictionary<string, string[]> errors = result.Errors.GroupBy(ToField).ToDictionary(
            keySelector: static g => g.Key,
            elementSelector: static g => g.Select(static e => e.Description).ToArray()
        );
        throw new RequestValidationException(errors);

        static bool IsDuplicate(IdentityError error)
        {
            return error.Code is nameof(IdentityErrorDescriber.DuplicateEmail) or nameof(IdentityErrorDescriber.DuplicateUserName);
        }
        static string ToField(IdentityError error)
        {
            if(error.Code.StartsWith("Password", StringComparison.Ordinal))
            {
                return "password";
            }
            return IsEmailError(error) ? "email" : "";
        }
        static bool IsEmailError(IdentityError error)
        {
            return error.Code.Contains("Email", StringComparison.Ordinal) || error.Code.Contains("UserName", StringComparison.Ordinal);
        }
    }
    private static bool IsUniqueViolation(DbUpdateException exception)
    {
        return exception.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
    }
    #endregion

    #region Instance
    private IQueryable<UserRow> QueryUsers(IQueryable<ApplicationUser> users)
    {
        var joined = users.Join(
            inner: thisDbContext.UserRoles,
            outerKeySelector: static u => u.Id,
            innerKeySelector: static ur => ur.UserId,
            resultSelector: static (u, ur) => new { User = u, ur.RoleId }
        );
        return joined.OrderBy(static x => x.User.CreatedAt).ThenBy(static x => x.User.Id).Select(
            static x => new UserRow(x.User.Id, x.User.Email, x.RoleId, x.User.CreatedAt)
        );
    }
    #endregion

    #region IIdentityService
    public async Task<UserResponse> CreateUserAsync(string email, string password, UserRole role, CancellationToken cancellationToken)
    {
        ApplicationUser user = new()
        {
            UserName = email,
            Email = email,
            CreatedAt = thisTimeProvider.GetUtcNow(),
        };
        await using IDbContextTransaction transaction = await thisDbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            EnsureSucceeded(await thisUserManager.CreateAsync(user, password));
            EnsureSucceeded(await thisUserManager.AddToRoleAsync(user, role.ToString()));
            await transaction.CommitAsync(cancellationToken);
        }
        catch(DbUpdateException ex) when(IsUniqueViolation(ex))
        {
            throw new ConflictException(DuplicateEmailMessage);
        }
        return new UserResponse(user.Id, email, role, user.CreatedAt);
    }
    public async Task<UserResponse?> FindByCredentialsAsync(string email, string password, CancellationToken cancellationToken)
    {
        ApplicationUser? user = await thisUserManager.FindByEmailAsync(email);
        if(user is null)
        {
            return null;
        }
        if(await thisUserManager.IsLockedOutAsync(user))
        {
            return null;
        }
        if(!await thisUserManager.CheckPasswordAsync(user, password))
        {
            await thisUserManager.AccessFailedAsync(user);
            return null;
        }
        if(user.AccessFailedCount > 0)
        {
            await thisUserManager.ResetAccessFailedCountAsync(user);
        }
        return await this.FindByIdAsync(user.Id, cancellationToken);
    }
    public async Task<UserResponse?> FindByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        IQueryable<ApplicationUser> users = thisDbContext.Users.Where(u => u.Id == userId);
        UserRow? row = await this.QueryUsers(users).SingleOrDefaultAsync(cancellationToken);
        if(row is null)
        {
            return null;
        }
        return ToResponse(row);
    }
    public async Task<PagedResponse<UserResponse>> ListUsersAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        int totalCount = await thisDbContext.Users.CountAsync(cancellationToken);
        IQueryable<UserRow> pageQuery = this.QueryUsers(thisDbContext.Users).Skip((page - 1) * pageSize).Take(pageSize);
        List<UserRow> rows = await pageQuery.ToListAsync(cancellationToken);
        return new PagedResponse<UserResponse>(rows.ConvertAll(ToResponse), page, pageSize, totalCount);
    }
    public async Task<UserResponse?> ChangeRoleAsync(Guid userId, UserRole role, CancellationToken cancellationToken)
    {
        ApplicationUser? user = await thisUserManager.FindByIdAsync(userId.ToString("D", CultureInfo.InvariantCulture));
        if(user is null)
        {
            return null;
        }
        await using IDbContextTransaction transaction = await thisDbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            IList<string> currentRoles = await thisUserManager.GetRolesAsync(user);
            EnsureSucceeded(await thisUserManager.RemoveFromRolesAsync(user, currentRoles));
            EnsureSucceeded(await thisUserManager.AddToRoleAsync(user, role.ToString()));
            await transaction.CommitAsync(cancellationToken);
        }
        catch(DbUpdateException ex) when(IsUniqueViolation(ex))
        {
            throw new ConflictException("The user's role was changed concurrently. Try again.");
        }
        return await this.FindByIdAsync(userId, cancellationToken);
    }
    #endregion
}