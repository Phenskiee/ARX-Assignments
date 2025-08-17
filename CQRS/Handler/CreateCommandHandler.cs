using MediatR;
using AssignmentOne.CQRS.Command;
using AssignmentOne.Dto;
using AssignmentOne.Interfaces;
using AssignmentOne.Models;

namespace AssignmentOne.CQRS.Handler;

public class CreateCommandHandler : IRequestHandler<CreateCategoryCommand, Category>
{
    private readonly ICategoryRepository _repository;

    public CreateCommandHandler(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<Category> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var result = await _repository.AddNewCategory(new CategoryDto
        {
            Name = request.Name,
            Description = request.Description
        });
        return result;
    }
}