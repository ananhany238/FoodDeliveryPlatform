using FoodDeliveryPlatform.Models.Restaurants;

namespace FoodDeliveryPlatform.Models.Orders;

public class OrderItem
{
    public int Id { get; private set; }
    public int DishId { get; private set; }
    public string DishName { get; private set; }
    public int Quantity { get; private set; }
    public DishSize SelectedSize { get; private set; }

    public decimal UnitPrice { get; private set; }
    public decimal TotalPrice { get; private set; }

    public OrderItem(int id, CartItem cartItem)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid order item ID.");

        if (cartItem == null)
            throw new ArgumentNullException(nameof(cartItem));

        Id = id;
        DishId = cartItem.Dish.Id;
        DishName = cartItem.Dish.Name;
        Quantity = cartItem.Quantity;
        SelectedSize = cartItem.SelectedSize;

        UnitPrice = cartItem.CalculateTotal() / cartItem.Quantity;
        TotalPrice = UnitPrice * Quantity;
    }

    public OrderItem(int id, int dishId, string dishName, int quantity, DishSize selectedSize, decimal unitPrice)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid order item ID.");

        if (dishId <= 0)
            throw new ArgumentException("Invalid dish ID.");

        if (string.IsNullOrWhiteSpace(dishName))
            throw new ArgumentException("Dish name cannot be empty.");

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero.");

        if (unitPrice < 0)
            throw new ArgumentException("Unit price cannot be negative.");

        Id = id;
        DishId = dishId;
        DishName = dishName;
        Quantity = quantity;
        SelectedSize = selectedSize;
        UnitPrice = unitPrice;
        TotalPrice = unitPrice * quantity;
    }

    public override string ToString()
    {
        return $"{DishName} x {Quantity} - {TotalPrice:C}";
    }
}