using MealDrop.API.Core.Entities;
using MealDrop.API.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;

namespace MealDrop.API.Controllers;

public class OrdersController : Controller
{
    private readonly DeliveryDbContext _dbContext;
    public OrdersController(DeliveryDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    
    public IActionResult Create(CreateOrderCommand command)
    {
        //TODO: O que acontece se nao colocar o ToList, e outra estamos para cdaa OrderItemCM percorrendo e instanciando OrderItem mas onde isso e guardad? como e atribuido automaticamente a items de Order?
        var order = new Order(command.Items.Select(i => new OrderItem(i.ProductId, 10m, i.Quantity, i.Observation)).ToList(), command.RestaurantId, command.CustomerId, command.DeliveryFee);
        _dbContext.Orders.Add(order);
        
        return  Ok(order.Id);
    }
    
}

public class CreateOrderCommand
{
    public decimal DeliveryFee { get; set; }
    public List<OrderItemCommandModel> Items { get; set; } = [];
    public Guid RestaurantId { get; set; }
    public Guid CustomerId { get; set; }
}

public class OrderItemCommandModel
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public string Observation { get; set; } = string.Empty;
}