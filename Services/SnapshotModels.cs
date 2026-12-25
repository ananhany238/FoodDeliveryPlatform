using FoodDeliveryPlatform.Models.Orders;
using FoodDeliveryPlatform.Models.Restaurants;

namespace FoodDeliveryPlatform.Services;

public class ExtraSnapshot
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

public class DishSnapshot
{
    public string Kind { get; set; } = string.Empty;
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public decimal SmallPrice { get; set; }
    public decimal MediumPrice { get; set; }
    public decimal LargePrice { get; set; }
    public decimal DiscountPercent { get; set; }
    public List<int> ItemIds { get; set; } = new List<int>();
}

public class RestaurantSnapshot
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double X { get; set; }
    public double Y { get; set; }
    public List<DishSnapshot> Dishes { get; set; } = new List<DishSnapshot>();
    public List<ExtraSnapshot> Extras { get; set; } = new List<ExtraSnapshot>();
}

public class OrderItemSnapshot
{
    public int Id { get; set; }
    public int DishId { get; set; }
    public string DishName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public DishSize SelectedSize { get; set; }
    public decimal UnitPrice { get; set; }
}

public class OrderSnapshot
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int RestaurantId { get; set; }
    public int? DriverId { get; set; }
    public List<OrderItemSnapshot> Items { get; set; } = new List<OrderItemSnapshot>();
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? PromoCode { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal CancellationFee { get; set; }
    public double? DeliveryX { get; set; }
    public double? DeliveryY { get; set; }
}