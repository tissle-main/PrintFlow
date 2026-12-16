using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using PrintFlow.Api.Authentication;
using PrintFlow.Application.Abstractions;
using PrintFlow.Domain.Users;

namespace PrintFlow.Api.Extensions;

internal static class AuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
    {
        OptionsBuilder<JwtOptions> jwtOptions = services.AddOptions<JwtOptions>();
        jwtOptions.BindConfiguration(JwtOptions.SectionName);
        jwtOptions.Validate(
            validation: static options => options.IsValid(),
            failureMessage: $"Jwt:SigningKey must be at least {JwtOptions.MinSigningKeyBytes} bytes and Jwt:AccessTokenLifetime must be positive."
        );
        jwtOptions.ValidateOnStart();

        AuthenticationBuilder authentication = services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme);
        authentication.AddJwtBearer();
        OptionsBuilder<JwtBearerOptions> bearerOptions = services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme);
        bearerOptions.Configure<IOptions<JwtOptions>>(
            configureOptions: static void(JwtBearerOptions bearer, IOptions<JwtOptions> jwt) =>
            {
                JwtOptions settings = jwt.Value;
                bearer.MapInboundClaims = false;
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = settings.Issuer,
                    ValidAudience = settings.Audience,
                    IssuerSigningKey = settings.CreateSigningKey(),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    NameClaimType = JwtRegisteredClaimNames.Email,
                    RoleClaimType = AccessTokenClaims.Role,
                    ClockSkew = TimeSpan.FromSeconds(30),
                };
            }
        );

        AuthorizationBuilder authorization = services.AddAuthorizationBuilder();
        authorization.AddPolicy(AuthorizationPolicies.Admin, static policy =>
        {
            policy.RequireRole(nameof(UserRole.Admin));
        });

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddSingleton<IAccessTokenIssuer, AccessTokenIssuer>();
        return services;
    }
}