namespace FoodDeliveryPlatform.Models.Orders;

public enum OrderStatus 
{ 
    Placed,
    Accepted,
    Preparing,
    ReadyForPickup,
    PickedUp, 
    Delivered, 
    Cancelled ,
}
