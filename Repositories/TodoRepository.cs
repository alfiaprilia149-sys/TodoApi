
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;
using TodoApi.Repositories.Interfaces;

namespace TodoApi.Repositories;

public class TodoRepository : ITodoRepository
{
    private readonly TodoDbContext _context;

    public TodoRepository(TodoDbContext context)
    {
        _context = context;
    }

    // Mengambil semua Todo milik User tertentu
    public async Task<List<Todo>> GetAllAsync(
        int userId,
        string? search = null,
        int? categoryId = null)
    {
        return await _context.Todos
            .Include(t => t.Category)
            .Where(t =>
                t.UserId == userId &&
                (string.IsNullOrWhiteSpace(search) ||
                 t.Title.Contains(search)) &&
                (!categoryId.HasValue ||
                 t.CategoryId == categoryId))
            .ToListAsync();
    }

    // Mengambil satu Todo berdasarkan ID dan pemiliknya
    public async Task<Todo?> GetByIdAsync(int id, int userId)
    {
        return await _context.Todos
            .Include(t => t.Category)
            .FirstOrDefaultAsync(t =>
                t.Id == id &&
                t.UserId == userId
            );
    }

    public async Task<bool> CategoryExistsAsync(int categoryId)
    {
        return await _context.Categories
            .AnyAsync(c => c.Id == categoryId);
    }

    // Menambahkan Todo baru
    public async Task<Todo> AddAsync(Todo todo)
    {
        _context.Todos.Add(todo);

        await _context.SaveChangesAsync();

        return await GetByIdAsync(todo.Id, todo.UserId)
            ?? throw new InvalidOperationException(
                "Todo tidak ditemukan setelah dibuat."
            );
    }

    // Memperbarui Todo
    public async Task<Todo> UpdateAsync(Todo todo)
    {
        await _context.SaveChangesAsync();

        return await GetByIdAsync(todo.Id, todo.UserId)
            ?? throw new InvalidOperationException(
                "Todo tidak ditemukan setelah diperbarui."
            );
    }

    // Menghapus Todo
    public async Task DeleteAsync(Todo todo)
    {
        _context.Todos.Remove(todo);

        await _context.SaveChangesAsync();
    }

    // Menghubungkan Tag dengan Todo milik User tertentu
    public async Task<bool> AssignTagsAsync(
        int todoId,
        List<int> tagIds,
        int userId)
    {
        var todo = await _context.Todos
            .Include(t => t.TodoTags)
            .FirstOrDefaultAsync(t =>
                t.Id == todoId &&
                t.UserId == userId
            );

        if (todo == null)
            return false;

        var existingTagIds = await _context.Tags
            .Where(t => tagIds.Contains(t.Id))
            .Select(t => t.Id)
            .ToListAsync();

        if (existingTagIds.Count != tagIds.Distinct().Count())
            return false;

        _context.TodoTags.RemoveRange(todo.TodoTags);

        foreach (var tagId in tagIds.Distinct())
        {
            _context.TodoTags.Add(new TodoTag
            {
                TodoId = todoId,
                TagId = tagId
            });
        }

        await _context.SaveChangesAsync();

        return true;
    }

    // Mengambil Tag dari Todo milik User tertentu
    public async Task<List<Tag>> GetTagsByTodoIdAsync(
        int todoId,
        int userId)
    {
        return await _context.TodoTags
            .Where(tt =>
                tt.TodoId == todoId &&
                tt.Todo.UserId == userId
            )
            .Select(tt => tt.Tag)
            .ToListAsync();
    }
}
