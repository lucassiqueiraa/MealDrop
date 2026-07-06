using MealDrop.API.Core.Enums;

namespace MealDrop.API.Core.Entities;

public class Product : BaseEntity
{
    public Product(string title, string description, string? photoUrl, ProductTypeEnum type, decimal price,
        Guid restaurantId)
    {
        Title = title;
        Description = description;
        PhotoUrl = photoUrl;
        Type = type;
        Price = price;
        RestaurantId = restaurantId;
    }

    public string Title { get; set; }
    public string Description { get; set; }
    public string? PhotoUrl { get; set; }
    public ProductTypeEnum Type { get; set; }
    public decimal Price { get; set; }
    public Guid RestaurantId { get; set; }
}