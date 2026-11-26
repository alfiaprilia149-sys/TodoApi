using TodoApi.Models;
using TodoApi.Repositories.Interfaces;

namespace TodoApi.Services;

public class TodoService
{
    private readonly ITodoRepository _todoRepository;

    public TodoService(ITodoRepository todoRepository)
    {
        _todoRepository = todoRepository;
    }

    public async Task<bool> AssignTagsAsync(
        int todoId,
        List<int> tagIds,
        int userId)
    {
        return await _todoRepository.AssignTagsAsync(
            todoId,
            tagIds,
            userId
        );
    }

    public async Task<List<Tag>> GetTagsByTodoIdAsync(
        int todoId,
        int userId)
    {
        return await _todoRepository.GetTagsByTodoIdAsync(
            todoId,
            userId
        );
    }

    public async Task<bool> CategoryExistsAsync(int? categoryId)
    {
        if (categoryId == null)
        {
            return true;
        }

        return await _todoRepository.CategoryExistsAsync(
            categoryId.Value
        );
    }

    public async Task<List<Todo>> GetAllAsync(
        int userId,
        string? search = null,
        int? categoryId = null)
    {
        return await _todoRepository.GetAllAsync(
            userId,
            search,
            categoryId
        );
    }

    public async Task<Todo?> GetByIdAsync(int id, int userId)
    {
        return await _todoRepository.GetByIdAsync(id, userId);
    }

    public async Task<Todo> CreateAsync(
        string title,
        bool isCompleted,
        int? categoryId,
        DateTime? dueDate,
        int userId)
    {
        var todo = new Todo(0, title)
        {
            IsCompleted = isCompleted,
            CategoryId = categoryId,
            DueDate = dueDate,
            UserId = userId
        };

        return await _todoRepository.AddAsync(todo);
    }

    public async Task<Todo?> UpdateAsync(
        int id,
        string title,
        bool isCompleted,
        int? categoryId,
        DateTime? dueDate,
        int userId)
    {
        var todo = await _todoRepository.GetByIdAsync(id, userId);

        if (todo == null)
        {
            return null;
        }

        todo.Title = title;
        todo.IsCompleted = isCompleted;
        todo.CategoryId = categoryId;
        todo.DueDate = dueDate;

        return await _todoRepository.UpdateAsync(todo);
    }

    public async Task<bool> DeleteAsync(int id, int userId)
    {
        var todo = await _todoRepository.GetByIdAsync(id, userId);
        if (todo == null)
        {
            return false;
        }
        await _todoRepository.DeleteAsync(todo);

        return true;
    }
}
