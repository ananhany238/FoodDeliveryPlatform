using FoodDeliveryPlatform.Exceptions;
using FoodDeliveryPlatform.Models.Orders;
using FoodDeliveryPlatform.Models.Restaurants;
using FoodDeliveryPlatform.Models.Users;
using FoodDeliveryPlatform.Services;

namespace FoodDeliveryPlatform.UI;

public class CustomerMenu 
{
    private readonly Customer _customer;
    private readonly RestaurantService _restaurantService;
    private readonly CartService _cartService;
    private readonly List<Cart> _carts = new List<Cart>();
    private static int _nextCartId = 1;
    private static int _nextCartItemId = 1;
    private readonly OrderService _orderService;
    private readonly DeliveryService _deliveryService;
    private readonly PromoService _promoService;


    public CustomerMenu(Customer customer,RestaurantService restaurantService,CartService cartService,OrderService orderService,DeliveryService deliveryService,PromoService promoService)
    {
        _customer = customer ?? throw new ArgumentNullException(nameof(customer));
        _restaurantService = restaurantService ?? throw new ArgumentNullException(nameof(restaurantService));
        _cartService = cartService ?? throw new ArgumentNullException(nameof(cartService));
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        _deliveryService = deliveryService ?? throw new ArgumentNullException(nameof(deliveryService));
        _promoService = promoService ?? throw new ArgumentNullException(nameof(promoService));
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine($"=== Welcome {_customer.Name} ===");
            Console.WriteLine("1. View Restaurants");
            Console.WriteLine("2. View Restaurant Menu");
            Console.WriteLine("3. Add Dish to Cart");
            Console.WriteLine("4. View Cart");
            Console.WriteLine("5. Remove Item from Cart");
            Console.WriteLine("6. Update Cart Item");
            Console.WriteLine("7. Place Order");
            Console.WriteLine("8. Track Order");
            Console.WriteLine("9. Cancel Order");
            Console.WriteLine("10. Exit");

            int choice = ConsoleInput.ReadInt("Choose: ");

            try
            {
                switch (choice)
                {
                    case 1:
                        ViewRestaurants();
                        break;

                    case 2:
                        ViewRestaurantMenu();
                        break;

                    case 3:
                        AddDishToCart();
                        break;

                    case 4:
                        ViewCart();
                        break;

                    case 5:
                        RemoveItemFromCart();
                        break;

                    case 6:
                        UpdateCartItem();
                        break;

                    case 7:
                        PlaceOrder();
                        break;

                    case 8:
                        TrackOrder();
                        break;

                    case 9:
                        CancelOrder();
                        break;

                    case 10:
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    private void ViewRestaurants()
    {
        List<Restaurant> restaurants = _restaurantService.GetAllRestaurants();

        if (restaurants.Count == 0)
        {
            Console.WriteLine("No restaurants available.");
            return;
        }

        Console.WriteLine("\n=== Available Restaurants ===");

        foreach (Restaurant restaurant in restaurants)
        {
            Console.WriteLine(restaurant);
        }
    }

    private void ViewRestaurantMenu()
    {
        int restaurantId = ConsoleInput.ReadInt("Enter Restaurant ID: ");

        Restaurant? restaurant = _restaurantService.GetRestaurantById(restaurantId);

        if (restaurant == null)
        {
            Console.WriteLine("Restaurant not found.");
            return;
        }

        Console.WriteLine($"\n=== {restaurant.Name} Menu ===");

        if (restaurant.Menu.Dishes.Count == 0)
        {
            Console.WriteLine("No dishes available.");
        }
        else
        {
            foreach (Dish dish in restaurant.Menu.Dishes)
            {
                Console.WriteLine($"ID: {dish.Id} | {dish}");
            }
        }

        Console.WriteLine("\n=== Available Extras ===");

        if (restaurant.Menu.Extras.Count == 0)
        {
            Console.WriteLine("No extras available.");
        }
        else
        {
            foreach (Extra extra in restaurant.Menu.Extras)
            {
                Console.WriteLine($"ID: {extra.Id} | {extra}");
            }
        }
    }
    private Cart GetOrCreateCart(Restaurant restaurant)
    {
        foreach (Cart cart in _carts)
        {
            if (cart.Restaurant.Id == restaurant.Id)
                return cart;
        }

        Cart newCart = new Cart(
            _nextCartId++,
            _customer,
            restaurant
        );

        _carts.Add(newCart);

        return newCart;
    }

    private void AddDishToCart()
    {
        int restaurantId = ConsoleInput.ReadInt("Enter Restaurant ID: ");

        Restaurant? restaurant = _restaurantService.GetRestaurantById(restaurantId);

        if (restaurant == null)
        {
            Console.WriteLine("Restaurant not found.");
            return;
        }

        if (restaurant.Menu.Dishes.Count == 0)
        {
            Console.WriteLine("No dishes available.");
            return;
        }

        Console.WriteLine("\n=== Available Dishes ===");

        foreach (Dish dish in restaurant.Menu.Dishes)
        {
            Console.WriteLine($"ID: {dish.Id} | {dish}");
        }

        int dishId = ConsoleInput.ReadInt("Enter Dish ID: ");

        Dish? selectedDish = restaurant.Menu.FindDishById(dishId);

        if (selectedDish == null)
        {
            Console.WriteLine("Dish not found.");
            return;
        }

        int quantity = ConsoleInput.ReadInt("Enter Quantity: ");

        DishSize selectedSize = DishSize.Small;

        if (selectedDish.HasSizes)
        {
            Console.WriteLine("1. Small");
            Console.WriteLine("2. Medium");
            Console.WriteLine("3. Large");

            int sizeChoice = ConsoleInput.ReadInt("Choose Size: ");

            switch (sizeChoice)
            {
                case 1:
                    selectedSize = DishSize.Small;
                    break;

                case 2:
                    selectedSize = DishSize.Medium;
                    break;

                case 3:
                    selectedSize = DishSize.Large;
                    break;

                default:
                    Console.WriteLine("Invalid size.");
                    return;
            }
        }

        List<Extra> selectedExtras = new List<Extra>();

        if (restaurant.Menu.Extras.Count > 0)
        {
            Console.WriteLine("\n=== Available Extras ===");

            foreach (Extra extra in restaurant.Menu.Extras)
            {
                Console.WriteLine($"ID: {extra.Id} | {extra}");
            }

            Console.WriteLine("Enter Extra ID (0 to finish):");

            while (true)
            {
                int extraId = ConsoleInput.ReadInt("Extra ID: ");

                if (extraId == 0)
                    break;

                Extra? extra = restaurant.Menu.FindExtraById(extraId);

                if (extra == null)
                {
                    Console.WriteLine("Extra not found.");
                    continue;
                }

                selectedExtras.Add(extra);
                Console.WriteLine($"{extra.Name} added.");
            }
        }

        Cart cart = GetOrCreateCart(restaurant);

        CartItem cartItem = new CartItem(
            _nextCartItemId++,
            selectedDish,
            quantity,
            selectedSize,
            selectedExtras
        );

        _cartService.AddItemToCart(cart, cartItem);

        Console.WriteLine("Dish added to cart successfully.");
        Console.WriteLine($"Item Total: {cartItem.CalculateTotal():0.00}");
    }


    private void ViewCart()
    {
        if (_carts.Count == 0)
        {
            Console.WriteLine("You don't have any carts.");
            return;
        }

        Console.WriteLine("\n=== Your Carts ===");

        foreach (Cart cart in _carts)
        {
            Console.WriteLine();
            Console.WriteLine($"Cart ID: {cart.Id}");
            Console.WriteLine($"Restaurant: {cart.Restaurant.Name}");

            if (cart.Items.Count == 0)
            {
                Console.WriteLine("Cart is empty.");
                continue;
            }

            foreach (CartItem item in cart.Items)
            {
                Console.WriteLine($"Item ID: {item.Id} | {item}");
            }

            Console.WriteLine($"Subtotal: {_cartService.GetCartTotal(cart):0.00}");
        }
    }


    private void RemoveItemFromCart()
    {
        if (_carts.Count == 0)
        {
            Console.WriteLine("You don't have any carts.");
            return;
        }

        int restaurantId = ConsoleInput.ReadInt("Enter Restaurant ID: ");

        Cart? selectedCart = null;

        foreach (Cart cart in _carts)
        {
            if (cart.Restaurant.Id == restaurantId)
            {
                selectedCart = cart;
                break;
            }
        }

        if (selectedCart == null)
        {
            Console.WriteLine("Cart not found for this restaurant.");
            return;
        }

        if (selectedCart.Items.Count == 0)
        {
            Console.WriteLine("Cart is empty.");
            return;
        }

        foreach (CartItem item in selectedCart.Items)
        {
            Console.WriteLine($"Item ID: {item.Id} | {item}");
        }

        int itemId = ConsoleInput.ReadInt("Enter Item ID to remove: ");

        _cartService.RemoveItemFromCart(selectedCart, itemId);

        Console.WriteLine("Item removed successfully.");
    }

    private void PlaceOrder()
    {
        if (_carts.Count == 0)
        {
            Console.WriteLine("You don't have any carts.");
            return;
        }
        Console.WriteLine("\n=== Your Carts ===");

        foreach (Cart cart in _carts)
        {
            if (cart.Items.Count > 0)
            {
                Console.WriteLine(
                    $"Cart ID: {cart.Id} | Restaurant: {cart.Restaurant.Name} | Subtotal: {_cartService.GetCartTotal(cart):0.00}");
            }
        }

        int cartId = ConsoleInput.ReadInt("Enter Cart ID to place order: ");

        Cart? selectedCart = null;

        foreach (Cart cart in _carts)
        {
            if (cart.Id == cartId)
            {
                selectedCart = cart;
                break;
            }
        }

        if (selectedCart == null || selectedCart.Items.Count == 0)
        {
            Console.WriteLine("Cart not found or cart is empty.");
            return;
        }

        if (_customer.Location == null)
        {
            Console.WriteLine("Customer location is not set.");
            return;
        }

        if (selectedCart.Restaurant.Location == null)
        {
            Console.WriteLine("Restaurant location is not set.");
            return;
        }

        decimal deliveryFee = _deliveryService.CalculateFee(
            selectedCart.Restaurant.Location,
            _customer.Location
        );

        Order order = _orderService.PlaceOrder(selectedCart);

        order.SetDeliveryFee(deliveryFee);


        Console.WriteLine("\nDo you want to use a promo code?");
        Console.WriteLine("1. Yes");
        Console.WriteLine("2. No");

        int promoChoice = ConsoleInput.ReadInt("Choose: ");

        if (promoChoice == 1)
        {
            bool trying = true;

            while (trying)
            {
                string code;

                Console.Write("Enter Promo Code: ");
                code = Console.ReadLine() ?? "";

                try
                {
                    _promoService.ApplyPromoCode(order, code);

                    Console.WriteLine("Promo code applied successfully.");
                    trying = false;
                }
                catch (InvalidPromoCodeException ex)
                {
                    Console.WriteLine("Promo error: " + ex.Message);
                    Console.WriteLine("1. Try another code");
                    Console.WriteLine("2. Continue without promo code");

                    int choice = ConsoleInput.ReadInt("Choose: ");

                    if (choice == 2)
                        trying = false;
                }
            }
        }
        Console.WriteLine("\n=== Order Summary ===");
        Console.WriteLine($"Order ID: {order.Id}");
        Console.WriteLine($"Restaurant: {order.Restaurant.Name}");
        Console.WriteLine($"Subtotal: {order.TotalPrice:0.00}");
        Console.WriteLine($"Delivery Fee: {order.DeliveryFee:0.00}");
        Console.WriteLine($"Discount: {order.DiscountAmount:0.00}");
        Console.WriteLine($"Final Price: {order.FinalPrice:0.00}");
        Console.WriteLine($"Status: {order.Status}");
    }


    private void UpdateCartItem()
    {
        if (_carts.Count == 0)
        {
            Console.WriteLine("You don't have any carts.");
            return;
        }

        Console.WriteLine("\n=== Your Carts ===");

        foreach (Cart cart in _carts)
        {
            if (cart.Items.Count > 0)
            {
                Console.WriteLine(
                    $"Cart ID: {cart.Id} | Restaurant: {cart.Restaurant.Name}");
            }
        }

        int cartId = ConsoleInput.ReadInt("Enter Cart ID: ");

        Cart? selectedCart = null;

        foreach (Cart cart in _carts)
        {
            if (cart.Id == cartId)
            {
                selectedCart = cart;
                break;
            }
        }

        if (selectedCart == null || selectedCart.Items.Count == 0)
        {
            Console.WriteLine("Cart not found or cart is empty.");
            return;
        }

        Console.WriteLine("\n=== Cart Items ===");

        foreach (CartItem item in selectedCart.Items)
        {
            Console.WriteLine($"Item ID: {item.Id} | {item}");
        }

        int itemId = ConsoleInput.ReadInt("Enter Item ID: ");

        CartItem? selectedItem = null;

        foreach (CartItem item in selectedCart.Items)
        {
            if (item.Id == itemId)
            {
                selectedItem = item;
                break;
            }
        }

        if (selectedItem == null)
        {
            Console.WriteLine("Item not found.");
            return;
        }

        Console.WriteLine("\n1. Update Quantity");
        Console.WriteLine("2. Update Size");
        Console.WriteLine("3. Update Extras");

        int choice = ConsoleInput.ReadInt("Choose: ");

        switch (choice)
        {
            case 1:
                int quantity = ConsoleInput.ReadInt("Enter New Quantity: ");

                if (quantity <= 0)
                {
                    Console.WriteLine("Quantity must be greater than zero.");
                    return;
                }

                _cartService.UpdateItemQuantity(
                    selectedCart, itemId, quantity);

                Console.WriteLine("Quantity updated successfully.");
                break;

            case 2:
                if (!selectedItem.Dish.HasSizes)
                {
                    Console.WriteLine("This dish does not have different sizes.");
                    return;
                }

                Console.WriteLine("1. Small");
                Console.WriteLine("2. Medium");
                Console.WriteLine("3. Large");

                int sizeChoice = ConsoleInput.ReadInt("Choose New Size: ");

                DishSize newSize;

                switch (sizeChoice)
                {
                    case 1:
                        newSize = DishSize.Small;
                        break;

                    case 2:
                        newSize = DishSize.Medium;
                        break;

                    case 3:
                        newSize = DishSize.Large;
                        break;

                    default:
                        Console.WriteLine("Invalid size.");
                        return;
                }

                _cartService.UpdateItemSize(
                    selectedCart, itemId, newSize);

                Console.WriteLine("Size updated successfully.");
                break;

            case 3:
                List<Extra> newExtras = new List<Extra>();

                Console.WriteLine("\n=== Available Extras ===");

                foreach (Extra extra in selectedCart.Restaurant.Menu.Extras)
                {
                    Console.WriteLine($"ID: {extra.Id} | {extra}");
                }

                Console.WriteLine("Enter Extra ID (0 to finish):");

                while (true)
                {
                    int extraId = ConsoleInput.ReadInt("Extra ID: ");

                    if (extraId == 0)
                        break;

                    Extra? extra = selectedCart.Restaurant.Menu.FindExtraById(extraId);

                    if (extra == null)
                    {
                        Console.WriteLine("Extra not found.");
                        continue;
                    }

                    newExtras.Add(extra);
                    Console.WriteLine($"{extra.Name} added.");
                }

                _cartService.UpdateItemExtras(
                    selectedCart, itemId, newExtras);

                Console.WriteLine("Extras updated successfully.");
                break;

            default:
                Console.WriteLine("Invalid choice.");
                break;
        }

        Console.WriteLine(
            $"Updated Item Total: {selectedItem.CalculateTotal():0.00}");
    }

    private void TrackOrder()
    {
        List<Order> allOrders = _orderService.GetAllOrders();

        bool hasOrders = false;

        Console.WriteLine("\n=== Your Orders ===");

        foreach (Order order in allOrders)
        {
            if (order.Customer.Id == _customer.Id)
            {
                hasOrders = true;

                Console.WriteLine(
                    $"Order ID: {order.Id} | Restaurant: {order.Restaurant.Name} | Status: {order.Status}");
            }
        }

        if (!hasOrders)
        {
            Console.WriteLine("You don't have any orders.");
            return;
        }

        int orderId = ConsoleInput.ReadInt("Enter Order ID to track: ");

        Order selectedOrder;

        try
        {
            selectedOrder = _orderService.GetOrder(orderId);
        }
        catch (ArgumentException)
        {
            Console.WriteLine("Order not found.");
            return;
        }

        if (selectedOrder.Customer.Id != _customer.Id)
        {
            Console.WriteLine("This order does not belong to you.");
            return;
        }

        Console.WriteLine("\n=== Order Details ===");
        Console.WriteLine($"Order ID: {selectedOrder.Id}");
        Console.WriteLine($"Restaurant: {selectedOrder.Restaurant.Name}");
        Console.WriteLine($"Status: {selectedOrder.Status}");
        Console.WriteLine($"Created At: {selectedOrder.CreatedAt}");

        Console.WriteLine("\n=== Items ===");

        foreach (OrderItem item in selectedOrder.Items)
        {
            Console.WriteLine(item);
        }

        Console.WriteLine($"Final Price: {selectedOrder.FinalPrice:0.00}");
    }

    private void CancelOrder()
    {
        List<Order> allOrders = _orderService.GetAllOrders();
        bool hasOrders = false;

        Console.WriteLine("\n=== Your Orders ===");

        foreach (Order order in allOrders)
        {
            if (order.Customer.Id == _customer.Id &&
                order.Status != OrderStatus.Cancelled &&
                order.Status != OrderStatus.Delivered)
            {
                hasOrders = true;
                Console.WriteLine(
                    $"Order ID: {order.Id} | Restaurant: {order.Restaurant.Name} | Status: {order.Status}");
            }
        }

        if (!hasOrders)
        {
            Console.WriteLine("You don't have any orders that can be cancelled.");
            return;
        }

        int orderId = ConsoleInput.ReadInt("Enter Order ID to cancel: ");

        try
        {
            Order selectedOrder = _orderService.GetOrder(orderId);

            if (selectedOrder.Customer.Id != _customer.Id)
            {
                Console.WriteLine("This order does not belong to you.");
                return;
            }

            _orderService.CancelOrder(orderId);

            Console.WriteLine("\nOrder cancelled successfully!");
            Console.WriteLine($"Cancellation Fee: {selectedOrder.CancellationFee:F2}");
            Console.WriteLine(
                $"Final Amount After Cancellation: {selectedOrder.FinalPrice + selectedOrder.CancellationFee:F2}");
        }
        catch (InvalidOrderStatusException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }


}
