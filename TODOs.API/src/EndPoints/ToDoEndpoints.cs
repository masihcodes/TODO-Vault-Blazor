using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TODOs.API.src.Extensions;
using TODOs.API.src.Services;
using TODOs.Models.DOTs;

namespace TODOs.API.src.EndPoints;

public static class ToDoEndpoints
{
    public static void MapToDoEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/todos").RequireAuthorization().WithTags("ToDos");


        // GET: /api/v1/todos/id:Guid
        group.MapGet("/{id:guid}", async ([FromServices] IToDoService service, ClaimsPrincipal user, [FromRoute] Guid id, CancellationToken cancellationToken) =>
        {
            var userId = user.GetExtractedId();

            if (id == Guid.Empty)
                return Results.BadRequest(new ErrorResponseDto { Message = "Invalid Id" });

            var todo = await service.GetToDoAsync(userId, id, cancellationToken);
            return todo != null ? Results.Ok(todo) : Results.NotFound(new ErrorResponseDto { Message = "Todo not found" });
        });


        // GET ALL: /api/v1/todos
        group.MapPost("/", async ([FromServices] IToDoService service, ClaimsPrincipal user, [FromBody] ToDoFilterDto? filter, CancellationToken cancellationToken) =>
        {
            var userId = user.GetExtractedId();

            filter ??= new ToDoFilterDto();

            if (filter.Page < 1 || filter.PageSize < 1 || filter.PageSize > 200)
                return Results.BadRequest(new ErrorResponseDto { Message = "Invalid page or page size", });

            var todos = await service.GetToDosAsync(userId, filter, cancellationToken);
            return todos != null ? Results.Ok(todos) : Results.NotFound(new ErrorResponseDto { Message = "Todos not found" });
        });


        // CREATE: /api/v1/todos/create
        group.MapPost("/create", async ([FromServices] IToDoService service, ClaimsPrincipal user, [FromBody] CreateToDoDto todo, CancellationToken ct) =>
        {
            var userId = user.GetExtractedId();
            var createdTodo = await service.CreateToDoAsync(userId, todo, ct);
            return createdTodo != null ? Results.Ok(createdTodo) : Results.NotFound(new ErrorResponseDto { Message = "Todo not created" });
        });


        // UPDATE: /api/v1/todos/update
        group.MapPut("/Update", async ([FromServices] IToDoService service, ClaimsPrincipal user, [FromBody] UpdateToDoDto todo, CancellationToken ct) =>
        {
            var userId = user.GetExtractedId();
            var updatedTodo = await service.UpdateToDoAsync(userId, todo, ct);
            return updatedTodo != null ? Results.Ok(updatedTodo) : Results.NotFound(new ErrorResponseDto { Message = "Todo not updated" });
        });


        // DELETE: /api/v1/todos/delete/id:Guid
        group.MapDelete("/Delete/{id:guid}", async ([FromServices] IToDoService service, ClaimsPrincipal user, [FromRoute] Guid id, CancellationToken ct) =>
        {
            var userId = user.GetExtractedId();
            var deletedTodo = await service.DeleteToDoAsync(userId, id, ct);
            return deletedTodo != null ? Results.Ok(deletedTodo) : Results.NotFound(new ErrorResponseDto { Message = "Todo not deleted" });
        });
    }
}
