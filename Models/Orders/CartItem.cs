using FoodDeliveryPlatform.Exceptions;
using FoodDeliveryPlatform.Models.Restaurants;

namespace FoodDeliveryPlatform.Models.Orders;

public class CartItem {

    public int Id { get; private set; }
    public Dish Dish { get; private set; }

    public int Quantity { get; private set; }

    public DishSize SelectedSize { get; private set; }

    public List<Extra> SelectedExtras { get; private set; }

    public CartItem(int id, Dish dish, int quantity,DishSize selectedSize, List<Extra>? selectedExtras = null)
    {
        if (id <= 0)
            throw new InvalidCartException("Invalid item ID.");

        if (dish == null)
            throw new ArgumentNullException(nameof(dish));

        if (quantity <= 0)
            throw new InvalidCartException("Quantity must be greater than zero.");

        Id = id;
        Dish = dish;
        Quantity = quantity;
        SelectedSize = selectedSize;
        SelectedExtras = selectedExtras ?? new List<Extra>();
    }


    //public decimal CalculateTotal()
    //{
    //    decimal unitPrice = Dish.CalculatePrice();

    //    foreach (Extra extra in SelectedExtras)
    //    {
    //        unitPrice += extra.Price;
    //    }

    //    return unitPrice * Quantity;
    //}


    // Update quantity
    public void UpdateQuantity(int quantity)
    {
        if (quantity <= 0)
        {
            throw new InvalidCartException(
                "Quantity must be greater than zero.");
        }

        Quantity = quantity;
    }

    public void UpdateSize(DishSize newSize)
    {
        SelectedSize = newSize;
    }

    public void UpdateExtras(List<Extra> newExtras)
    {
        if (newExtras == null)
        {
            throw new InvalidCartException("Extras list cannot be null.");
        }

        SelectedExtras = new List<Extra>(newExtras);
    }


    // ToString
    //public override string ToString()
    //{
    //    return $"{Dish.Name} x {Quantity} - {CalculateTotal():C}";
    //}




}
