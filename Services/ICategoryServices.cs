using AssignmentOne.CQRS.Command;
using AssignmentOne.Dto;
// using AssignmentOne.CQRS.Queries;
using AssignmentOne.Models;

namespace AssignmentOne.Services;

public interface ICategoryServices
{
    Task<IEnumerable<Category>> RetrieveAllCategories();
    Task<Category> Create(CategoryDto command);
    // Task<List<Category>> Handle(GetAllCategoriesQuery request);
    // Task<string> CreateCategoryAsync(string name);
}