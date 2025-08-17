using Microsoft.EntityFrameworkCore;
using AssignmentOne.Database;
using AssignmentOne.Dto;
using AssignmentOne.Models;
using AssignmentOne.Interfaces;

namespace AssignmentOne.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Category>> GetAllCategory()
    {
        return await _context.Categories.ToListAsync();
    }

    public async Task<Category> AddNewCategory(CategoryDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Category name is required", nameof(dto.Name));
        var category = new Category
        {
            Id = 1,
            Name = dto.Name,
            Description = dto.Description,
        };
        await _context.Categories.AddAsync(category);
        await _context.SaveChangesAsync();
        return category;
    }

}