using MediatR;
using AssignmentOne.Models;

namespace AssignmentOne.CQRS.Command;

public class CreateCategoryCommand : IRequest<Category>
{
    public string Name { get; set; }
    public string Description { get; set; }
}