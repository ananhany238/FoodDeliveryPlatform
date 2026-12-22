using FoodDeliveryPlatform.Exceptions;
using FoodDeliveryPlatform.Models.Orders;
using FoodDeliveryPlatform.Models.Restaurants;

namespace FoodDeliveryPlatform.Services;

public class CartService {
    public void AddItemToCart(Cart cart, CartItem item)
    {
        if (cart == null)
            throw new ArgumentNullException(nameof(cart));

        if (item == null)
            throw new ArgumentNullException(nameof(item));

        cart.AddItem(item);
    }

    public void UpdateItemQuantity(Cart cart,int itemId,int newQuantity)
    {
        if (cart == null)
            throw new ArgumentNullException(nameof(cart));

        foreach (CartItem item in cart.Items)
        {
            if (item.Id == itemId)
            {
                item.UpdateQuantity(newQuantity);
                return;
            }
        }

        throw new InvalidCartException("Item not found in cart.");
    }

    public void UpdateItemExtras(Cart cart, int itemId, List<Extra> newExtras)
    {
        if (cart == null)
            throw new ArgumentNullException(nameof(cart));

        if (newExtras == null)
            throw new ArgumentNullException(nameof(newExtras));

        foreach (CartItem item in cart.Items)
        {
            if (item.Id == itemId)
            {
                item.UpdateExtras(newExtras);
                return;
            }
        }

        throw new InvalidCartException("Item not found in cart.");
    }

    public void UpdateItemSize(Cart cart, int itemId, DishSize newSize)
    {
        if (cart == null)
            throw new ArgumentNullException(nameof(cart));

        foreach (CartItem item in cart.Items)
        {
            if (item.Id == itemId)
            {
                item.UpdateSize(newSize);
                return;
            }
        }

        throw new InvalidCartException("Item not found in cart.");
    }

    public void RemoveItemFromCart(Cart cart, int itemId)
    {
        if (cart == null)
            throw new ArgumentNullException(nameof(cart));

        cart.RemoveItem(itemId);
    }

    //public decimal GetCartTotal(Cart cart)
    //{
    //    if (cart == null)
    //        throw new ArgumentNullException(nameof(cart));

    //    return cart.CalculateSubtotal();
    //}

    public void ClearCart(Cart cart)
    {
        if (cart == null)
            throw new ArgumentNullException(nameof(cart));

        cart.Clear();
    }


}
