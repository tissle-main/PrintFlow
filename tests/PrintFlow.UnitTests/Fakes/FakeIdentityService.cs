using PrintFlow.Application.Abstractions;
using PrintFlow.Application.Common;
using PrintFlow.Application.Users;
using PrintFlow.Domain.Users;

namespace PrintFlow.UnitTests.Fakes;

internal sealed class FakeIdentityService(DateTimeOffset thisNow) : IIdentityService
{
    #region Instance
    private readonly List<UserResponse> users = [];
    private readonly Dictionary<Guid, string> passwords = [];

    public IReadOnlyList<UserResponse> Users
    {
        get => this.users;
    }

    public UserResponse Add(string email, string password, UserRole role)
    {
        UserResponse user = new(Guid.NewGuid(), email, role, thisNow);
        this.users.Add(user);
        this.passwords[user.Id] = password;
        return user;
    }
    #endregion

    #region IIdentityService
    public Task<UserResponse> CreateUserAsync(string email, string password, UserRole role, CancellationToken cancellationToken)
    {
        return Task.FromResult(this.Add(email, password, role));
    }
    public Task<UserResponse?> FindByCredentialsAsync(string email, string password, CancellationToken cancellationToken)
    {
        UserResponse? user = this.users.Find(u => u.Email == email && this.passwords[u.Id] == password);
        return Task.FromResult(user);
    }
    public Task<UserResponse?> FindByIdAsync(Guid userId, CancellationToken cancellationToken)
    {
        return Task.FromResult(this.users.Find(u => u.Id == userId));
    }
    public Task<PagedResponse<UserResponse>> ListUsersAsync(int page, int pageSize, CancellationToken cancellationToken)
    {
        List<UserResponse> items = this.users.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        return Task.FromResult(new PagedResponse<UserResponse>(items, page, pageSize, this.users.Count));
    }
    public Task<UserResponse?> ChangeRoleAsync(Guid userId, UserRole role, CancellationToken cancellationToken)
    {
        int index = this.users.FindIndex(u => u.Id == userId);
        if(index < 0)
        {
            return Task.FromResult<UserResponse?>(null);
        }
        this.users[index] = this.users[index] with
        {
            Role = role,
        };
        return Task.FromResult<UserResponse?>(this.users[index]);
    }
    #endregion
}