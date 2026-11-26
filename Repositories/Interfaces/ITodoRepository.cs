using TodoApi.Models;

namespace TodoApi.Repositories.Interfaces;

public interface ITodoRepository
{
    Task<List<Todo>> GetAllAsync(
        int userId,
        string? search = null,
        int? categoryId = null
    );

    Task<Todo?> GetByIdAsync(int id, int userId);
    Task<bool> CategoryExistsAsync(int categoryId);
    Task<Todo> AddAsync(Todo todo);
    Task<Todo> UpdateAsync(Todo todo);
    Task DeleteAsync(Todo todo);
    Task<bool> AssignTagsAsync(
        int todoId,
        List<int> tagIds,
        int userId
    );

    Task<List<Tag>> GetTagsByTodoIdAsync(
        int todoId,
        int userId
    );
}
