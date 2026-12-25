using FoodDeliveryPlatform.Models.Orders;

namespace FoodDeliveryPlatform.Interfaces;

public interface ITrackable
{
    OrderStatus GetCurrentStatus();
}