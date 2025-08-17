using MediatR;
using AssignmentOne.Models;
namespace AssignmentOne.CQRS.Queries;

public class GetAllCategoriesQuery : IRequest<IEnumerable<Category>>
{
    
}