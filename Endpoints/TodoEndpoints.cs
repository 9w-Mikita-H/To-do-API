using TodoApp.Models;
using TodoApp.Services;

namespace TodoApp.Endpoints;

public static class TodoEndpoints
{
    public static IEndpointRouteBuilder MapTodoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/todo");

        // GET
        group.MapGet("/", async (ITodoService service) => await service.GetAllAsync());

        group.MapGet("/{id:int}", async (int id, ITodoService service) =>
        {
            var task = await service.GetByIdAsync(id);
            return task is not null ? Results.Ok(task) : Results.NotFound();
        });
        
        // POST
        group.MapPost("/", async (TodoTask todoTask, ITodoService service) =>
        {
            var created = await service.AddAsync(todoTask);
            return Results.Created($"/todo/{created.Id}", created);
        });
        
        // PUT
        group.MapPut("/{id:int}", async (int id, TodoTask todoTask, ITodoService service) =>
        {
            todoTask.Id = id;
            var updated = await service.UpdateAsync(todoTask);
            return updated ? Results.NoContent() : Results.NotFound();
        });
        
        // DELETE
        group.MapDelete("/{id:int}", async (int id, ITodoService service) =>
        {
            var deleted = await service.DeleteAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}