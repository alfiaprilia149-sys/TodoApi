using TodoApi.Models;
using TodoApi.Repositories.Interfaces;

namespace TodoApi.Services;

public class CategoriesService
{
    private readonly ICategoryRepository _categoryRepository;
    public CategoriesService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }
    public async Task<List<Category>> GetAllAsync()
    {
        return await _categoryRepository.GetAllAsync();
    }
    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _categoryRepository.GetByIdAsync(id);
    }
    public async Task<Category> CreateAsync(string name)
    {
        var category = new Category
        {
            Name = name
        };
        return await _categoryRepository.AddAsync(category);
    }

    public async Task<Category?> UpdateAsync(int id, string name)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null)
        {
            return null;
        }
        category.Name = name;
        return await _categoryRepository.UpdateAsync(category);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);
        if (category == null)
        {
            return false;
        }
        await _categoryRepository.DeleteAsync(category);
        return true;
    }
}
