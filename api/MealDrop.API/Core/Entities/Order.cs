using MealDrop.API.Core.Enums;

namespace MealDrop.API.Core.Entities;

public class Order : BaseEntity
{
    public Order(decimal totalPrice, List<OrderItem> items, Guid restaurantId)
    {
        RestaurantId = restaurantId;
        TotalPrice = totalPrice;
        Items = items;
        TotalPrice = items.Sum(i => i.TotalItemPrice);
        History = []; //TODO: Add a starting History Item
        Messages = [];
        Status = OrderStatusEnum.Requested;
    }
    public Guid RestaurantId { get; set; }
    public Guid? DeliveryPersonId { get; set; }
    public decimal TotalPrice { get; set; }
    public List<OrderItem> Items { get; set; }
    public List<OrderHistory> History { get; set; }
    public List<OrderMessage> Messages { get; set; }
    public OrderReview? Review { get; set; }
    public OrderStatusEnum Status { get; set; }

    public void SetDeliveryPersonId(Guid deliveryPersonId)
    {
        DeliveryPersonId = deliveryPersonId;
    }

    public void Accept()
    {
        if (Status != OrderStatusEnum.Requested)
        {
            throw new InvalidOperationException("Order is in invalid state.");
        }

        Status = OrderStatusEnum.Processing;
    }

    //Status -> ReadyForPickup sem  DeliveryPersonId atribuido, significa que nao tem entregador ainda logo nao está a caminho
    //Status -> ReadyForPickup com DeliveryPersonId, entregador achado e está a caminho para buscar pedido
    public void SetReadyForPickup()
    {
        if (Status != OrderStatusEnum.Processing)
        {
            throw new InvalidOperationException("Order is invalid state.");
        }

        Status = OrderStatusEnum.ReadyForPickup;
    }
}