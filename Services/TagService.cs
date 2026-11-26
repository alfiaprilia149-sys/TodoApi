using TodoApi.Models;
using TodoApi.Repositories.Interfaces;

namespace TodoApi.Services;

public class TagService
{
    private readonly ITagRepository _tagRepository;

    public TagService(ITagRepository tagRepository)
    {
        _tagRepository = tagRepository;
    }

    public async Task<List<Tag>> GetAllAsync()
    {
        return await _tagRepository.GetAllAsync();
    }

    public async Task<Tag?> GetByIdAsync(int id)
    {
        return await _tagRepository.GetByIdAsync(id);
    }

    public async Task<Tag> CreateAsync(string name)
    {
        var tag = new Tag
        {
            Name = name
        };
        return await _tagRepository.AddAsync(tag);
    }

    public async Task<Tag?> UpdateAsync(int id, string name)
    {
        var tag = await _tagRepository.GetByIdAsync(id);
        if (tag == null)
        {
            return null;
        }
        tag.Name = name;
        return await _tagRepository.UpdateAsync(tag);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var tag = await _tagRepository.GetByIdAsync(id);
        if (tag == null)
        {
            return false;
        }
        await _tagRepository.DeleteAsync(tag);
        return true;
    }
}
