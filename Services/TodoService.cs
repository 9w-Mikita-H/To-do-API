using TodoApp.Models;
using TodoApp.Repositories;

namespace TodoApp.Services;

public class TodoService : ITodoService
{
    private readonly ITodoRepository _repository;

    public TodoService(ITodoRepository repository) => _repository = repository;

    public async Task<List<TodoTask>> GetAllAsync() => await _repository.GetAllAsync();

    public async Task<TodoTask?> GetByIdAsync(int id) => await _repository.GetByIdAsync(id);
    
    public async Task<TodoTask> AddAsync(TodoTask todoTask)
    {
        if (string.IsNullOrWhiteSpace(todoTask.Title))
            throw new ArgumentException("Title cannot be empty");

        return await _repository.AddAsync(todoTask);
    }

    public async Task<bool> UpdateAsync(TodoTask todoTask)
    {
        var existing = await _repository.GetByIdAsync(todoTask.Id);

        if (existing is null)
            return false;

        // Безопасное обновление сущности
        existing.Title = todoTask.Title;
        existing.IsCompleted = todoTask.IsCompleted;
        
        await _repository.UpdateAsync(existing);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id);

        if (existing is null)
            return false;

        await _repository.DeleteAsync(id);
        return true;
    }
}