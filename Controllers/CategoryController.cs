using Microsoft.AspNetCore.Mvc;
using AssignmentOne.Services;
using AssignmentOne.CQRS.Command;
using MediatR;

namespace AssignmentOne.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController  : ControllerBase
{
    private readonly ICategoryServices _categoryService;
    private readonly IMediator _mediator;

    public CategoryController(ICategoryServices categoryService, IMediator mediator)
    {
        _categoryService = categoryService;
        _mediator = mediator;
    }
    
    // [HttpGet]
    [HttpGet("get-all-categories")]
    public async Task<IActionResult> GetAllData()
    {
        var categories = await _categoryService.RetrieveAllCategories();
        return Ok(categories);
    }
    
    [HttpPost("create-category")]
    public async Task<IActionResult> Create([FromBody] CreateCategoryCommand command)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = _mediator.Send(command);
        return Ok(result);
    }

}