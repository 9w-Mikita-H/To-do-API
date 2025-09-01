using TodoApp.Models;

namespace TodoApp.Repositories;

public interface ITodoRepository
{
    Task<List<TodoTask>> GetAllAsync();
    Task<TodoTask?> GetByIdAsync(int id);
    Task<TodoTask> AddAsync(TodoTask todoTask); // Возвращение созданного объекта с заполненным id
    Task UpdateAsync(TodoTask todoTask);
    Task DeleteAsync(int id);
}