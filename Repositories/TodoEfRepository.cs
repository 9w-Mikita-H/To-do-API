using Microsoft.EntityFrameworkCore;
using TodoApp.Data;
using TodoApp.Models;

namespace TodoApp.Repositories;

public class TodoEfRepository : ITodoRepository
{
    private readonly TodoDbContext _context;

    public TodoEfRepository(TodoDbContext context) => _context = context;

    public async Task<List<TodoTask>> GetAllAsync() => await _context.TodoTasks.ToListAsync();

    public async Task<TodoTask?> GetByIdAsync(int id) => await _context.TodoTasks.FindAsync(id);

    public async Task<TodoTask> AddAsync(TodoTask todoTask)
    {
        _context.TodoTasks.Add(todoTask);
        await _context.SaveChangesAsync();
        return todoTask;
    }

    public async Task UpdateAsync(TodoTask todoTask)
    {
        _context.TodoTasks.Update(todoTask);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var todoTask = await _context.TodoTasks.FindAsync(id);

        if (todoTask is not null)
        {
            _context.TodoTasks.Remove(todoTask);
            await _context.SaveChangesAsync();
        }
    }
}