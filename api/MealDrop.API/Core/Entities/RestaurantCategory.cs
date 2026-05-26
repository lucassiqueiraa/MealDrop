namespace MealDrop.API.Core.Entities;

public class RestaurantCategory : BaseEntity
{
    public RestaurantCategory(Guid idRestaurant, Guid idCategory)
    {
        IdRestaurant = idRestaurant;
        IdCategory = idCategory;
    }

    public Guid IdRestaurant { get; set; }
    public Guid IdCategory { get; set; }
}