using MealDrop.API.Core.Entities;
using MealDrop.API.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace MealDrop.API.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly DeliveryDbContext _dbContext;

    public CategoriesController(DeliveryDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    [HttpPost]
    public IActionResult Create(CreateRestaurantCategoryCommand command)
    {
        var category = new Category(command.Title, command.Description);
        
        _dbContext.Categories.Add(category);
        
        return Ok(category.Id);
    }
}


public class CreateRestaurantCategoryCommand
{
    public string Title { get; set; } =  string.Empty;
    public string Description { get; set; }  = string.Empty;
}