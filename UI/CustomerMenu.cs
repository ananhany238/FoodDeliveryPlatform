using FoodDeliveryPlatform.Exceptions;
using FoodDeliveryPlatform.Models.Delivery;
using FoodDeliveryPlatform.Models.Orders;
using FoodDeliveryPlatform.Models.Restaurants;
using FoodDeliveryPlatform.Models.Reviews;
using FoodDeliveryPlatform.Models.Users;
using FoodDeliveryPlatform.Services;

namespace FoodDeliveryPlatform.UI;

public class CustomerMenu
{
    private readonly CustomerService _customerService;
    private readonly RestaurantService _restaurantService;
    private readonly CartService _cartService;
    private readonly OrderService _orderService;
    private readonly PromoService _promoService;
    private readonly DeliveryService _deliveryService;
    private readonly RatingService _ratingService;
    private readonly Action _saveData;

    private Customer? _customer;
    private Cart? _cart;
    private int _nextItemId = 1;

    public CustomerMenu(
        CustomerService customerService,
        RestaurantService restaurantService,
        CartService cartService,
        OrderService orderService,
        PromoService promoService,
        DeliveryService deliveryService,
        RatingService ratingService,
        Action saveData)
    {
        _saveData = saveData ?? throw new ArgumentNullException(nameof(saveData));
        _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
        _restaurantService = restaurantService ?? throw new ArgumentNullException(nameof(restaurantService));
        _cartService = cartService ?? throw new ArgumentNullException(nameof(cartService));
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        _promoService = promoService ?? throw new ArgumentNullException(nameof(promoService));
        _deliveryService = deliveryService ?? throw new ArgumentNullException(nameof(deliveryService));
        _ratingService = ratingService ?? throw new ArgumentNullException(nameof(ratingService));
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine(" Customer Menu ");
            Console.WriteLine(_customer == null ? "Not signed in" : "Signed in as " + _customer.Name);
            Console.WriteLine("1. Register");
            Console.WriteLine("2. Sign in");
            Console.WriteLine("3. Browse restaurants and menus");
            Console.WriteLine("4. Add a dish to my cart");
            Console.WriteLine("5. View my cart");
            Console.WriteLine("6. Remove an item from my cart");
            Console.WriteLine("7. Checkout");
            Console.WriteLine("8. My orders");
            Console.WriteLine("9. Cancel an order");
            Console.WriteLine("10. Rate an order");
            Console.WriteLine("11. Back");
            int choice = ConsoleInput.ReadInt("Choose: ");

            try
            {
                switch (choice)
                {
                    case 1:
                        Register();
                        break;
                    case 2:
                        SignIn();
                        break;
                    case 3:
                        Browse();
                        break;
                    case 4:
                        AddToCart();
                        break;
                    case 5:
                        ViewCart();
                        break;
                    case 6:
                        RemoveFromCart();
                        break;
                    case 7:
                        Checkout();
                        break;
                    case 8:
                        ShowOrders();
                        break;
                    case 9:
                        CancelOrder();
                        break;
                    case 10:
                        RateOrder();
                        break;
                    case 11:
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            catch (Exception ex) when (ex is InvalidCartException
                or InvalidOrderStatusException
                or InvalidPromoCodeException
                or InvalidReviewException
                or InvalidRatingException
                or NoDriverAvailableException
                or DriverNotFoundException
                or StorageException
                or ArgumentException
                or InvalidOperationException)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    private Customer RequireCustomer()
    {
        if (_customer == null)
            throw new InvalidOperationException("Please register or sign in first.");

        return _customer;
    }

    private void Register()
    {
        int id = ConsoleInput.ReadInt("New customer id: ");
        string name = ConsoleInput.ReadText("Name: ");
        string phone = ConsoleInput.ReadText("Phone: ");
        string address = ConsoleInput.ReadText("Address: ");

        Console.WriteLine("1. Standard customer");
        Console.WriteLine("2. Premium customer");
        int type = ConsoleInput.ReadInt("Choose: ");

        Customer customer;

        if (type == 1)
        {
            customer = new Customer(id, name, phone, address);
        }
        else if (type == 2)
        {
            decimal discount = ConsoleInput.ReadDecimal("Delivery discount percent (1 to 100): ");
            customer = new PremiumCustomer(id, name, phone, address, discount);
        }
        else
        {
            Console.WriteLine("Invalid choice.");
            return;
        }

        _customerService.AddCustomer(customer);
        _customer = customer;
        _cart = null;
        Console.WriteLine("Registered and signed in as " + customer.Name + ".");
    }

    private void SignIn()
    {
        int id = ConsoleInput.ReadInt("Customer id: ");
        _customer = _customerService.GetCustomer(id);
        _cart = null;
        Console.WriteLine("Welcome back, " + _customer.Name + ".");
    }

    private void Browse()
    {
        List<Restaurant> restaurants = _restaurantService.GetAllRestaurants();

        if (restaurants.Count == 0)
        {
            Console.WriteLine("No restaurants yet.");
            return;
        }

        foreach (Restaurant restaurant in restaurants)
            Console.WriteLine($"{restaurant} | Rating: {restaurant.Average:F1} ({restaurant.RatingsCount})");

        int id = ConsoleInput.ReadInt("Restaurant id to see its menu (0 to go back): ");

        if (id == 0)
            return;

        Restaurant chosen = _restaurantService.GetRestaurantById(id)
            ?? throw new ArgumentException("Restaurant not found.");

        Console.WriteLine("Menu of " + chosen.Name + ":");

        if (chosen.Menu.Dishes.Count == 0)
            Console.WriteLine("  No dishes yet.");

        foreach (Dish dish in chosen.Menu.Dishes)
            Console.WriteLine($"  [{dish.Id}] {dish}");

        if (chosen.Menu.Extras.Count > 0)
        {
            Console.WriteLine("Extras:");
            foreach (Extra extra in chosen.Menu.Extras)
                Console.WriteLine($"  [{extra.Id}] {extra}");
        }
    }

    private void AddToCart()
    {
        Customer customer = RequireCustomer();
        Cart cart;

        if (_cart == null || _cart.Items.Count == 0)
        {
            int restaurantId = ConsoleInput.ReadInt("Restaurant id: ");
            Restaurant restaurant = _restaurantService.GetRestaurantById(restaurantId)
                ?? throw new ArgumentException("Restaurant not found.");
            cart = new Cart(customer.Id, customer, restaurant);
            _cart = cart;
        }
        else
        {
            cart = _cart;
            Console.WriteLine("Adding to your cart from " + cart.Restaurant.Name + ".");
        }

        Restaurant current = cart.Restaurant;

        int dishId = ConsoleInput.ReadInt("Dish id: ");
        Dish dish = current.Menu.FindDishById(dishId)
            ?? throw new ArgumentException("Dish not found in this restaurant's menu.");

        int quantity = ConsoleInput.ReadInt("Quantity: ");
        DishSize size = dish.HasSizes ? ReadSize() : DishSize.Medium;

        List<Extra> extras = new List<Extra>();

        if (current.Menu.Extras.Count > 0)
        {
            foreach (Extra extra in current.Menu.Extras)
                Console.WriteLine($"  [{extra.Id}] {extra}");

            foreach (int extraId in ConsoleInput.ReadIdList("Extra ids (comma separated, empty for none): "))
            {
                Extra chosen = current.Menu.FindExtraById(extraId)
                    ?? throw new ArgumentException("Extra " + extraId + " not found.");
                extras.Add(chosen);
            }
        }

        CartItem item = new CartItem(_nextItemId++, dish, quantity, size, extras);
        _cartService.AddItemToCart(cart, item);
        Console.WriteLine("Added " + dish.Name + " x" + quantity + " to your cart.");
    }

    private void ViewCart()
    {
        if (_cart == null || _cart.Items.Count == 0)
        {
            Console.WriteLine("Your cart is empty.");
            return;
        }

        Console.WriteLine("Cart from " + _cart.Restaurant.Name + ":");

        foreach (CartItem item in _cart.Items)
        {
            decimal lineTotal = item.Dish.CalculatePrice(item.SelectedSize, item.SelectedExtras) * item.Quantity;
            Console.WriteLine($"  [{item.Id}] {item.Dish.Name} x{item.Quantity} - {lineTotal:0.00}");
        }

        Console.WriteLine("Subtotal: " + _cartService.GetCartTotal(_cart).ToString("0.00"));
    }

    private void RemoveFromCart()
    {
        if (_cart == null)
            throw new InvalidCartException("Your cart is empty.");

        int itemId = ConsoleInput.ReadInt("Item id to remove: ");
        _cartService.RemoveItemFromCart(_cart, itemId);
        Console.WriteLine("Item removed.");
    }

    private void Checkout()
    {
        Customer customer = RequireCustomer();

        if (_cart == null || _cart.Items.Count == 0)
            throw new InvalidCartException("Your cart is empty.");

        double x = ConsoleInput.ReadDouble("Delivery location x: ");
        double y = ConsoleInput.ReadDouble("Delivery location y: ");
        string code = ConsoleInput.ReadOptionalText("Promo code (empty for none): ");

        Order order = _orderService.PlaceOrder(_cart);
        _cart = null;

        order.SetDeliveryLocation(new Location(x, y));
        decimal fee = _deliveryService.CalculateFee(order.Restaurant.Location, order.DeliveryLocation!);
        fee = customer.ApplyDeliveryDiscount(fee);
        order.SetDeliveryFee(fee);

        if (code != "")
        {
            try
            {
                _promoService.ApplyPromoCode(order, code);
                Console.WriteLine("Promo code applied.");
            }
            catch (InvalidPromoCodeException ex)
            {
                Console.WriteLine("Promo code not applied: " + ex.Message);
            }
        }

        Console.WriteLine();
        Console.WriteLine("Order " + order.Id + " placed with " + order.Restaurant.Name + ".");
        Console.WriteLine("Items: " + order.TotalPrice.ToString("0.00"));
        Console.WriteLine("Delivery: " + order.DeliveryFee.ToString("0.00"));
        Console.WriteLine("Discount: " + order.DiscountAmount.ToString("0.00"));
        Console.WriteLine("Total to pay: " + order.FinalPrice.ToString("0.00"));

        try
        {
            _saveData();
        }
        catch (StorageException ex)
        {
            Console.WriteLine("The order was placed but could not be saved: " + ex.Message);
        }
    }

    private void ShowOrders()
    {
        Customer customer = RequireCustomer();

        List<Order> orders = _orderService.GetAllOrders()
            .Where(o => o.Customer.Id == customer.Id)
            .ToList();

        if (orders.Count == 0)
        {
            Console.WriteLine("You have no orders yet.");
            return;
        }

        foreach (Order order in orders)
        {
            string driver = order.Driver == null ? "no driver yet" : "driver " + order.Driver.Name;
            Console.WriteLine($"Order {order.Id} | {order.Restaurant.Name} | {order.GetCurrentStatus()} | to pay {order.AmountDue:0.00} | {driver}");
        }
    }

    private void CancelOrder()
    {
        Customer customer = RequireCustomer();
        int orderId = ConsoleInput.ReadInt("Order id to cancel: ");
        Order order = _orderService.GetOrder(orderId);

        if (order.Customer.Id != customer.Id)
            throw new ArgumentException("This is not your order.");

        Console.WriteLine("Cancelling now costs " + order.CalculateCancellationFee().ToString("0.00") + ".");
        Console.Write("Type yes to confirm: ");
        string? answer = Console.ReadLine();

        if (answer == null || answer.Trim().ToLowerInvariant() != "yes")
        {
            Console.WriteLine("The order was not cancelled.");
            return;
        }

        decimal fee = _orderService.CancelOrder(orderId);
        Console.WriteLine("Order " + orderId + " was cancelled. Cancellation charge: " + fee.ToString("0.00"));
    }

    private void RateOrder()
    {
        Customer customer = RequireCustomer();
        int orderId = ConsoleInput.ReadInt("Order id: ");

        Console.WriteLine("1. Rate the restaurant");
        Console.WriteLine("2. Rate the driver");
        int kind = ConsoleInput.ReadInt("Choose: ");

        if (kind != 1 && kind != 2)
        {
            Console.WriteLine("Invalid choice.");
            return;
        }

        ReviewTargetType type = kind == 1 ? ReviewTargetType.Restaurant : ReviewTargetType.Driver;
        int score = ConsoleInput.ReadInt("Score (1 to 5): ");
        string comment = ConsoleInput.ReadOptionalText("Comment (optional): ");

        _ratingService.SubmitReview(customer.Id, orderId, type, score, comment);
        Console.WriteLine("Thank you for your review.");
    }

    private static DishSize ReadSize()
    {
        while (true)
        {
            Console.WriteLine("1. Small   2. Medium   3. Large");
            int choice = ConsoleInput.ReadInt("Size: ");

            if (choice == 1)
                return DishSize.Small;
            if (choice == 2)
                return DishSize.Medium;
            if (choice == 3)
                return DishSize.Large;

            Console.WriteLine("Invalid choice.");
        }
    }
}