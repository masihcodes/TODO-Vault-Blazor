using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TODOs.API.src.Extensions;
using TODOs.API.src.Services;
using TODOs.Models.DOTs;

namespace TODOs.API.src.EndPoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/auth").WithTags("Auth");


        group.MapPost("/login", async ([FromServices] IAuthService services, [FromBody] LoginDto loginData, CancellationToken ct) =>
        {
            var res = await services.LoginAsync(loginData, ct);

            return res != null ? Results.Ok(res) : Results.Json(new ErrorResponseDto { Message = "Invalid username or password" }, statusCode: StatusCodes.Status401Unauthorized);
        });



        group.MapPost("/register", async ([FromServices] IAuthService services, [FromBody] RegisterDto registerData, CancellationToken ct) =>
        {
            var res = await services.RegisterAsync(registerData, ct);
            return res != null ? Results.Ok(res) : Results.BadRequest(new ErrorResponseDto { Message = "Invalid username or password" });
        });



        group.MapPost("/update", async ([FromServices] IAuthService services, ClaimsPrincipal user, UpdateUserDto updateData, CancellationToken ct) =>
        {
            var res = await services.UpdateUserAsync(user.GetExtractedId(), updateData, ct);
            return res != null ? Results.Ok(res) : Results.BadRequest(new ErrorResponseDto { Message = "Invalid user" });

        }).RequireAuthorization();



        group.MapDelete("/delete", async ([FromServices] IAuthService services, ClaimsPrincipal user, CancellationToken ct) =>
        {
            var res = await services.DeleteUserAsync(user.GetExtractedId(), ct);
            return res != null ? Results.Ok(res) : Results.BadRequest(new ErrorResponseDto { Message = "Invalid user" });

        }).RequireAuthorization();



        group.MapGet("/me", async ([FromServices] IAuthService services, ClaimsPrincipal user, CancellationToken ct) =>
        {
            var res = await services.MeAsync(user.GetExtractedId(), ct);
            return res != null ? Results.Ok(res) : Results.BadRequest(new ErrorResponseDto { Message = "Invalid user" });

        }).RequireAuthorization();
    }
}