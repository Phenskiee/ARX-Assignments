using MediatR;
using AssignmentOne.CQRS.Queries;
using AssignmentOne.Models;

using AssignmentOne.Interfaces;

namespace AssignmentOne.CQRS.Handler;

public class GetAllCategoryHandler : IRequestHandler<GetAllCategoriesQuery, IEnumerable<Category>>
{
    private readonly ICategoryRepository _repository;

    public GetAllCategoryHandler(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<Category>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
    {
        return await _repository.GetAllCategory();
    }
}