using MealDrop.API.Core.Entities;
using MealDrop.API.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace MealDrop.API.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly DeliveryDbContext _dbContext;
    public CustomersController(DeliveryDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    [HttpPost]
    public IActionResult Create(CreateCustomerCommand command)
    {
        var customer = new Customer(command.FullName, command.Email, command.BirthDate, command.Document, command.PhoneNumber); 
        _dbContext.Customers.Add(customer);
        
        return Ok(customer);
    }

    //api/customer/12312-123abe-213ass/addresses
    [HttpPost]
    [Route("{id}/addresses")]
    public IActionResult CreateAddress(CreateCustomerAddressCommand command, Guid id)
    {
        var customerAddress = new CustomerAddress(command.Nickname, command.Address1, command.Address2, command.ZipCode, command.District, 
            command.City, command.State, command.Country, id);
        
        var customer = _dbContext.Customers.SingleOrDefault(c => c.Id == id);
        if (customer == null)
        {
            return NotFound();
        }
        
        customer.Addresses.Add(customerAddress);
        
        return Ok(customerAddress.Id);
    }
}

public class CreateCustomerCommand
{
    public string FullName { get; set; } =  string.Empty;
    public string Email { get; set; }  = string.Empty;
    public DateTime BirthDate { get; set; }
    public string Document { get; set; } = string.Empty;
    public string PhoneNumber { get; set; }  = string.Empty;
}

public class CreateCustomerAddressCommand
{
    public string Nickname { get; set; } = string.Empty;
    public string Address1 { get; set; }  = string.Empty;
    public string? Address2 { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string District { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    // public Guid CustomerId { get; set; }
}