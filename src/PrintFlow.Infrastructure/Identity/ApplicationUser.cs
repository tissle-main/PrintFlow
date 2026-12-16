using Microsoft.AspNetCore.Identity;

namespace PrintFlow.Infrastructure.Identity;

internal sealed class ApplicationUser : IdentityUser<Guid>
{
    public DateTimeOffset CreatedAt { get; set; }
}