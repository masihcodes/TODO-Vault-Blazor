using Microsoft.EntityFrameworkCore;
using TODOs.API.DB;
using TODOs.Models.DOTs;
using TODOs.Models.Entities;
using TODOs.Models.Enums;

namespace TODOs.API.src.Services;


public interface IToDoService
{
    Task<ToDoResDto?> GetToDoAsync(Guid userId, Guid id, CancellationToken ct);
    Task<PagedResDto<ToDoResDto>?> GetToDosAsync(Guid userId, ToDoFilterDto filter, CancellationToken ct);
    Task<ToDoResDto?> CreateToDoAsync(Guid userId, CreateToDoDto todo, CancellationToken ct);
    Task<ToDoResDto?> UpdateToDoAsync(Guid userId, UpdateToDoDto todo, CancellationToken ct);
    Task<ToDoResDto?> DeleteToDoAsync(Guid userId, Guid id, CancellationToken ct);
}



public class ToDoService(Db db) : IToDoService
{
    public async Task<ToDoResDto?> GetToDoAsync(Guid userId, Guid id, CancellationToken ct)
    {
        Todo? res = await db.Todos.FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId, ct);
        if (res == null) return null;

        return new ToDoResDto
        {
            Id = res.Id,
            Task = res.Task,
            Status = res.Status,
            CreatedAt = res.CreatedAt,
            UpdatedAt = res.UpdatedAt,
            DueAt = res.DueAt
        };
    }

    public async Task<PagedResDto<ToDoResDto>?> GetToDosAsync(Guid userId, ToDoFilterDto filter, CancellationToken ct)
    {
        var resQuery = db.Todos.Where(t => t.UserId == userId);

        if (!string.IsNullOrWhiteSpace(filter.Search))
            resQuery = resQuery.Where(t => EF.Functions.ILike(t.Task, $"%{filter.Search}%"));

        if (filter.Status.HasValue)
            resQuery = resQuery.Where(t => t.Status == filter.Status.Value);

        if (filter.DueAt.HasValue)
            resQuery = resQuery.Where(t => t.DueAt <= filter.DueAt.Value.ToUniversalTime());

        var totalCount = await resQuery.CountAsync(ct);
        var totalPages = (int)Math.Ceiling(totalCount / (double)filter.PageSize);
        var offset = ((long)filter.Page - 1) * filter.PageSize;

        // if (filter.SortBy == SortBy.Task)
        //     resQuery = resQuery.OrderBy(t => t.Task).ThenBy(t => t.Id);
        // else if (filter.SortBy == SortBy.DueAt)
        //     resQuery = resQuery.OrderBy(t => t.DueAt).ThenBy(t => t.Id);
        // else if (filter.SortBy == SortBy.Status)
        //     resQuery = resQuery.OrderBy(t => t.Status).ThenBy(t => t.Id);
        // else if (filter.SortBy == SortBy.CreatedAt)
        //     resQuery = resQuery.OrderBy(t => t.CreatedAt).ThenBy(t => t.Id);
        // else if (filter.SortBy == SortBy.UpdatedAt)
        //     resQuery = resQuery.OrderBy(t => t.UpdatedAt).ThenBy(t => t.Id);
        // else
        //     resQuery = resQuery.OrderBy(t => t.Id);

        var orderedQuery = filter.SortBy switch
        {
            SortBy.Task => resQuery.OrderBy(t => t.Task).ThenBy(t => t.Id),
            SortBy.Status => resQuery.OrderBy(t => t.Status).ThenBy(t => t.Id),
            SortBy.CreatedAt => resQuery.OrderBy(t => t.CreatedAt).ThenBy(t => t.Id),
            SortBy.UpdatedAt => resQuery.OrderBy(t => t.UpdatedAt).ThenBy(t => t.Id),
            SortBy.DueAt => resQuery.OrderBy(t => t.DueAt).ThenBy(t => t.Id),
            _ => resQuery.OrderBy(t => t.Id)
        };

        var pagedQuery = orderedQuery.Skip((int)offset).Take(filter.PageSize);

        List<ToDoResDto> pagedToDo = offset >= totalCount ? [] : await pagedQuery.Select(t => new ToDoResDto
        {
            Id = t.Id,
            Task = t.Task,
            Status = t.Status,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            DueAt = t.DueAt,
        }).AsSplitQuery().ToListAsync(ct);

        return new PagedResDto<ToDoResDto>
        {
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages,
            Data = pagedToDo
        };
    }

    public async Task<ToDoResDto?> CreateToDoAsync(Guid userId, CreateToDoDto todo, CancellationToken ct)
    {
        var newTodo = new Todo
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Task = todo.Task,
            Status = todo.Status,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            DueAt = todo.DueAt.ToUniversalTime()
        };

        db.Todos.Add(newTodo);
        await db.SaveChangesAsync(ct);

        return new ToDoResDto
        {
            Id = newTodo.Id,
            Task = newTodo.Task,
            Status = newTodo.Status,
            CreatedAt = newTodo.CreatedAt,
            UpdatedAt = newTodo.UpdatedAt,
            DueAt = newTodo.DueAt
        };
    }

    public async Task<ToDoResDto?> UpdateToDoAsync(Guid userId, UpdateToDoDto todo, CancellationToken ct)
    {
        var oldToDo = await db.Todos.AsTracking().FirstOrDefaultAsync(t => t.Id == todo.Id && t.UserId == userId, ct);
        if (oldToDo == null) return null;

        if (!string.IsNullOrWhiteSpace(todo.Task))
            oldToDo.Task = todo.Task;


        if (todo.Status.HasValue)
            oldToDo.Status = todo.Status.Value;
        if (todo.DueAt.HasValue)
            oldToDo.DueAt = todo.DueAt.Value.ToUniversalTime();

        oldToDo.UpdatedAt = DateTime.UtcNow;

        // db.Todos.Update(oldToDo);
        await db.SaveChangesAsync(ct);

        return new ToDoResDto
        {
            Id = oldToDo.Id,
            Task = oldToDo.Task,
            Status = oldToDo.Status,
            CreatedAt = oldToDo.CreatedAt,
            UpdatedAt = oldToDo.UpdatedAt,
            DueAt = oldToDo.DueAt
        };
    }

    public async Task<ToDoResDto?> DeleteToDoAsync(Guid userId, Guid id, CancellationToken ct)
    {
        var oldToDo = await db.Todos.AsTracking().FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId, ct);
        if (oldToDo == null) return null;

        db.Todos.Remove(oldToDo);
        await db.SaveChangesAsync(ct);

        return new ToDoResDto
        {
            Id = oldToDo.Id,
            Task = oldToDo.Task,
            Status = oldToDo.Status,
            CreatedAt = oldToDo.CreatedAt,
            UpdatedAt = oldToDo.UpdatedAt,
            DueAt = oldToDo.DueAt
        };
    }
}
