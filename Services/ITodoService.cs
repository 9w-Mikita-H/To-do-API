using TodoApp.Models;

namespace TodoApp.Services;

// Бизнес логика над получением данных
public interface ITodoService
{
    Task<List<TodoTask>> GetAllAsync();
    Task<TodoTask?> GetByIdAsync(int id);
    Task<TodoTask> AddAsync(TodoTask todoTask); // Возвращение созданного объекта с заполненным id
    Task<bool> UpdateAsync(TodoTask todoTask);
    Task<bool> DeleteAsync(int id);
}