using AssignmentOne.CQRS.Command;
using AssignmentOne.CQRS.Queries;
using AssignmentOne.Dto;
using AssignmentOne.Interfaces;
using AssignmentOne.Models;
using MediatR;

namespace AssignmentOne.Services;

public class CategoryServices : ICategoryServices
{
    private readonly ICategoryRepository _service;

    public CategoryServices(ICategoryRepository service)
    {
        _service = service;
    }

    public async Task<IEnumerable<Category>> RetrieveAllCategories()
    {
        return await _service.GetAllCategory();
    }

    public async Task<Category> Create(CategoryDto category)
    {
        return await _service.AddNewCategory(category);
    }
}