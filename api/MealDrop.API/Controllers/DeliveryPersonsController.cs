using MealDrop.API.Core.Entities;
using MealDrop.API.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace MealDrop.API.Controllers;

[ApiController]
[Route("api/delivery-persons")]
public class DeliveryPersonsController : Controller
{
    private readonly DeliveryDbContext _dbContext;
    
    public DeliveryPersonsController(DeliveryDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    [HttpPost]
    public IActionResult Create(CreateDeliveryPersonCommand command)
    {
        var deliveryPerson = new DeliveryPerson(command.FullName, command.Email, command.BirthDate, command.Document, command.PhoneNumber, command.FullAddress);
        _dbContext.DeliveryPersons.Add(deliveryPerson);
        
        return Ok(deliveryPerson.Id);
    }
}


public class CreateDeliveryPersonCommand
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; }  = string.Empty;
    public DateTime BirthDate { get; set; } 
    public string Document { get; set; }   = string.Empty;
    public string PhoneNumber { get; set; }   = string.Empty;
    public string FullAddress { get; set; }    = string.Empty;
}