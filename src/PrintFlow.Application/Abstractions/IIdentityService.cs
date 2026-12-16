using PrintFlow.Application.Common;
using PrintFlow.Application.Users;
using PrintFlow.Domain.Users;

namespace PrintFlow.Application.Abstractions;

public interface IIdentityService
{
    public abstract Task<UserResponse> CreateUserAsync(string email, string password, UserRole role, CancellationToken cancellationToken);
    public abstract Task<UserResponse?> FindByCredentialsAsync(string email, string password, CancellationToken cancellationToken);
    public abstract Task<UserResponse?> FindByIdAsync(Guid userId, CancellationToken cancellationToken);
    public abstract Task<PagedResponse<UserResponse>> ListUsersAsync(int page, int pageSize, CancellationToken cancellationToken);
    public abstract Task<UserResponse?> ChangeRoleAsync(Guid userId, UserRole role, CancellationToken cancellationToken);
}