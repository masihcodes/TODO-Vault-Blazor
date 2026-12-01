using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using TODOs.API.src.Services;
using TODOs.Models.DOTs;
using TODOs.Models.Enums;

namespace TODOs.API.src.Extensions;

public static class AuthExtensions
{
    public static void AddJwt(this IServiceCollection service, IConfiguration config)
    {
        service.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                RequireSignedTokens = true,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!)),
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                ValidateIssuer = true,
                ValidIssuer = config["Jwt:Issuer"],
                ValidateAudience = true,
                ValidAudience = config["Jwt:Audience"],
                ValidateLifetime = true,
                RequireExpirationTime = true,
                ClockSkew = TimeSpan.Zero,
                RoleClaimType = ClaimTypes.Role
            };

            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    if (context.Request.Cookies.TryGetValue("access_token", out var token))
                        context.Token = token;

                    return Task.CompletedTask;
                },

                OnTokenValidated = context =>
                {
                    string? sub = context.Principal?.FindFirstValue("sub");
                    string? name = context.Principal?.FindFirstValue(ClaimTypes.Name);
                    string? email = context.Principal?.FindFirstValue(ClaimTypes.Email);
                    string? role = context.Principal?.FindFirstValue(ClaimTypes.Role);

                    bool hasValidId = Guid.TryParse(sub, out var id) && id != Guid.Empty;
                    bool hasValidRole = role is not null && Enum.IsDefined(typeof(Role), role);

                    if (!hasValidId || string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || !hasValidRole)
                        context.Fail("The token does not contain a valid sub, Name, Email, or Role.");

                    return Task.CompletedTask;
                },

                OnChallenge = async context =>
                {
                    context.HandleResponse();

                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.Headers["WWW-Authenticate"] = "Bearer";

                    await context.Response.WriteAsJsonAsync(new ErrorResponseDto
                    {
                        Message = "UNAUTHORIZED, The access token is missing, expired, or invalid."
                    });
                },

                // OnMessageReceived = async context =>
                // {
                //     var request = context.Request;

                //     if (!request.HasJsonContentType() || request.ContentLength == 0)
                //     {
                //         return;
                //     }

                //     request.EnableBuffering();

                //     try
                //     {
                //         using var document = await JsonDocument.ParseAsync(
                //             request.Body,
                //             cancellationToken: context.HttpContext.RequestAborted);

                //         var root = document.RootElement;

                //         if (root.ValueKind == JsonValueKind.Object &&
                //             root.TryGetProperty("access_token", out var tokenElement) &&
                //             tokenElement.ValueKind == JsonValueKind.String)
                //         {
                //             context.Token = tokenElement.GetString();
                //         }
                //     }
                //     catch (JsonException)
                //     {
                //         context.Fail("Die Anfrage enthält ungültiges JSON.");
                //     }
                //     finally
                //     {
                //         request.Body.Position = 0;
                //     }
                // }
            };
        });

        service.AddAuthorization();
        service.AddScoped<IAuthService, AuthService>();
    }
}

