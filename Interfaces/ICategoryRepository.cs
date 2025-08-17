using AssignmentOne.Dto;
using AssignmentOne.Models;
namespace AssignmentOne.Interfaces;

public interface ICategoryRepository
{
    Task<IEnumerable<Category>> GetAllCategory();
    // Task<List<string>> AddNewCategory(string name);
    Task<Category> AddNewCategory(CategoryDto category);
}