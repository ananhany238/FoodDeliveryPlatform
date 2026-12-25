using FoodDeliveryPlatform.Exceptions;
using FoodDeliveryPlatform.Models.Restaurants;
using FoodDeliveryPlatform.Models.Users;

namespace FoodDeliveryPlatform.Models.Orders;

public class Cart
{
    public int Id { get; private set; }
    public Restaurant Restaurant { get; private set; }
    public Customer Customer { get; private set; }
    private readonly List<CartItem> _items = new List<CartItem>();
    public IReadOnlyList<CartItem> Items => _items.AsReadOnly();

    public Cart(int id, Customer customer, Restaurant restaurant)
    {
        if (id <= 0)
        {
            throw new InvalidCartException("Invalid cart ID.");
        }

        Customer = customer ?? throw new ArgumentNullException(nameof(customer));
        Restaurant = restaurant ?? throw new ArgumentNullException(nameof(restaurant));
        Id = id;

    }



    public void AddItem(CartItem item)
    {
        if (item == null)
        {
            throw new InvalidCartException("Cannot add a null item.");
        }

        if (item.Dish.RestaurantId != Restaurant.Id)
        {
            throw new InvalidCartException(
                "You cannot add items from different restaurants.");
        }

        _items.Add(item);
    }



    public void RemoveItem(int itemId)
    {
        CartItem? itemToRemove = null;

        foreach (CartItem item in Items)
        {
            if (item.Id == itemId)
            {
                itemToRemove = item;
                break;
            }
        }

        if (itemToRemove == null)
        {
            throw new InvalidCartException("Item not found in cart.");
        }

        _items.Remove(itemToRemove);
    }


    public decimal CalculateSubtotal()
    {
        decimal subtotal = 0;

        foreach (CartItem item in Items)
        {
            subtotal += item.CalculateTotal();
        }

        return subtotal;
    }

    public void Clear()
    {
        _items.Clear();
    }



    public override string ToString()
    {
        return $"Cart ID: {Id}\n" +
               $"Customer: {Customer.Name}\n" +
               $"Restaurant: {Restaurant.Name}\n" +
               $"Items Count: {Items.Count}\n" +
               $"Subtotal: {CalculateSubtotal():C}";
    }




}