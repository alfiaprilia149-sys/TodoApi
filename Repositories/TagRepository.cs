using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;
using TodoApi.Repositories.Interfaces;

namespace TodoApi.Repositories;

public class TagRepository : ITagRepository
{
    private readonly TodoDbContext _context;

    public TagRepository(TodoDbContext context)
    {
        _context = context;
    }

    public async Task<List<Tag>> GetAllAsync()
    {
        return await _context.Tags.ToListAsync();
    }

    public async Task<Tag?> GetByIdAsync(int id)
    {
        return await _context.Tags.FindAsync(id);
    }

    public async Task<Tag> AddAsync(Tag tag)
    {
        _context.Tags.Add(tag);

        await _context.SaveChangesAsync();

        return tag;
    }

    public async Task<Tag> UpdateAsync(Tag tag)
    {
        await _context.SaveChangesAsync();

        return tag;
    }

    public async Task DeleteAsync(Tag tag)
    {
        _context.Tags.Remove(tag);

        await _context.SaveChangesAsync();
    }
}
