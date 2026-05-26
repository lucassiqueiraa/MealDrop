namespace MealDrop.API.Core.Enums;

public enum OrderStatusEnum
{
    Requested = 1,
    Processing = 2,
    ReadyForPickup = 3,
    InTransit = 4,
    Delivered = 5,
    Cancelled = 6,
}