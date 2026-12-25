using FoodDeliveryPlatform.Exceptions;
using FoodDeliveryPlatform.Models.Delivery;
using FoodDeliveryPlatform.Models.Orders;
using FoodDeliveryPlatform.Models.Restaurants;
using FoodDeliveryPlatform.Models.Users;
using FoodDeliveryPlatform.Services;

namespace FoodDeliveryPlatform.UI;

public class RestaurantMenu
{
    private readonly RestaurantService _restaurantService;
    private readonly OrderService _orderService;
    private readonly DeliveryService _deliveryService;

    public RestaurantMenu(RestaurantService restaurantService, OrderService orderService, DeliveryService deliveryService)
    {
        _restaurantService = restaurantService ?? throw new ArgumentNullException(nameof(restaurantService));
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        _deliveryService = deliveryService ?? throw new ArgumentNullException(nameof(deliveryService));
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine(" Restaurant Menu ");
            Console.WriteLine("1. List restaurants");
            Console.WriteLine("2. Add a dish");
            Console.WriteLine("3. Add a combo dish");
            Console.WriteLine("4. Add an extra");
            Console.WriteLine("5. View a restaurant's menu");
            Console.WriteLine("6. Manage orders");
            Console.WriteLine("7. Back");
            int choice = ConsoleInput.ReadInt("Choose: ");

            try
            {
                switch (choice)
                {
                    case 1:
                        ListRestaurants();
                        break;
                    case 2:
                        AddDish();
                        break;
                    case 3:
                        AddCombo();
                        break;
                    case 4:
                        AddExtra();
                        break;
                    case 5:
                        ViewMenu();
                        break;
                    case 6:
                        ManageOrders();
                        break;
                    case 7:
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

    private Restaurant ReadRestaurant()
    {
        int id = ConsoleInput.ReadInt("Restaurant id: ");
        return _restaurantService.GetRestaurantById(id)
            ?? throw new ArgumentException("Restaurant not found.");
    }

    private void ListRestaurants()
    {
        List<Restaurant> restaurants = _restaurantService.GetAllRestaurants();

        if (restaurants.Count == 0)
        {
            Console.WriteLine("No restaurants yet.");
            return;
        }

        foreach (Restaurant restaurant in restaurants)
            Console.WriteLine($"{restaurant} | Location {restaurant.Location} | Rating: {restaurant.Average:F1} ({restaurant.RatingsCount})");
    }

    private void AddDish()
    {
        Restaurant restaurant = ReadRestaurant();
        int dishId = ConsoleInput.ReadInt("New dish id: ");

        if (restaurant.Menu.FindDishById(dishId) != null)
            throw new ArgumentException("A dish with this id already exists in this menu.");

        string name = ConsoleInput.ReadText("Dish name: ");

        Console.WriteLine("1. One fixed price");
        Console.WriteLine("2. Small, medium and large prices");
        int kind = ConsoleInput.ReadInt("Choose: ");

        Dish dish;

        if (kind == 1)
        {
            decimal price = ConsoleInput.ReadDecimal("Price: ");
            dish = new RegularDish(dishId, restaurant.Id, name, price);
        }
        else if (kind == 2)
        {
            decimal small = ConsoleInput.ReadDecimal("Small price: ");
            decimal medium = ConsoleInput.ReadDecimal("Medium price: ");
            decimal large = ConsoleInput.ReadDecimal("Large price: ");
            dish = new CustomizableDish(dishId, restaurant.Id, name, small, medium, large);
        }
        else
        {
            Console.WriteLine("Invalid choice.");
            return;
        }

        _restaurantService.AddDishToRestaurant(restaurant.Id, dish);
        Console.WriteLine("Dish added.");
    }

    private void AddCombo()
    {
        Restaurant restaurant = ReadRestaurant();
        int comboId = ConsoleInput.ReadInt("New combo id: ");

        if (restaurant.Menu.FindDishById(comboId) != null)
            throw new ArgumentException("A dish with this id already exists in this menu.");

        string name = ConsoleInput.ReadText("Combo name: ");

        foreach (Dish existing in restaurant.Menu.Dishes)
            Console.WriteLine($"  [{existing.Id}] {existing}");

        List<Dish> items = new List<Dish>();

        foreach (int dishId in ConsoleInput.ReadIdList("Dish ids in the combo (comma separated): "))
        {
            Dish dish = restaurant.Menu.FindDishById(dishId)
                ?? throw new ArgumentException("Dish " + dishId + " not found.");
            items.Add(dish);
        }

        decimal discount = ConsoleInput.ReadDecimal("Discount percent (0 to 100): ");

        ComboDish combo = new ComboDish(comboId, restaurant.Id, name, items, discount);
        _restaurantService.AddDishToRestaurant(restaurant.Id, combo);
        Console.WriteLine("Combo added.");
    }

    private void AddExtra()
    {
        Restaurant restaurant = ReadRestaurant();
        int id = ConsoleInput.ReadInt("New extra id: ");

        if (restaurant.Menu.FindExtraById(id) != null)
            throw new ArgumentException("An extra with this id already exists in this menu.");

        string name = ConsoleInput.ReadText("Extra name: ");
        decimal price = ConsoleInput.ReadDecimal("Price: ");

        restaurant.Menu.AddExtra(new Extra(id, name, price));
        Console.WriteLine("Extra added.");
    }

    private void ViewMenu()
    {
        Restaurant restaurant = ReadRestaurant();
        Console.WriteLine("Menu of " + restaurant.Name + ":");

        if (restaurant.Menu.Dishes.Count == 0)
            Console.WriteLine("  No dishes yet.");

        foreach (Dish dish in restaurant.Menu.Dishes)
            Console.WriteLine($"  [{dish.Id}] {dish}");

        if (restaurant.Menu.Extras.Count > 0)
        {
            Console.WriteLine("Extras:");
            foreach (Extra extra in restaurant.Menu.Extras)
                Console.WriteLine($"  [{extra.Id}] {extra}");
        }
    }

    private void ManageOrders()
    {
        Restaurant restaurant = ReadRestaurant();
        bool managing = true;

        while (managing)
        {
            List<Order> orders = _orderService.GetAllOrders()
                .Where(o => o.Restaurant.Id == restaurant.Id)
                .ToList();

            Console.WriteLine();
            Console.WriteLine("Orders of " + restaurant.Name + ":");

            if (orders.Count == 0)
                Console.WriteLine("  No orders yet.");

            foreach (Order order in orders)
            {
                string driver = order.Driver == null ? "no driver" : "driver " + order.Driver.Name;
                Console.WriteLine($"  Order {order.Id} | {order.Customer.Name} | {order.GetCurrentStatus()} | {order.FinalPrice:0.00} | {driver}");
            }

            Console.WriteLine("1. Accept");
            Console.WriteLine("2. Start preparing");
            Console.WriteLine("3. Ready for pickup");
            Console.WriteLine("4. Assign nearest driver");
            Console.WriteLine("5. Picked up");
            Console.WriteLine("6. Delivered");
            Console.WriteLine("7. Back");
            int action = ConsoleInput.ReadInt("Choose: ");

            if (action == 7)
            {
                managing = false;
                continue;
            }

            if (action < 1 || action > 6)
            {
                Console.WriteLine("Invalid choice.");
                continue;
            }

            try
            {
                int orderId = ConsoleInput.ReadInt("Order id: ");
                Order order = _orderService.GetOrder(orderId);

                if (order.Restaurant.Id != restaurant.Id)
                    throw new ArgumentException("This order belongs to another restaurant.");

                switch (action)
                {
                    case 1:
                        _orderService.AcceptOrder(orderId);
                        break;
                    case 2:
                        _orderService.StartPreparingOrder(orderId);
                        break;
                    case 3:
                        _orderService.MarkReadyForPickup(orderId);
                        break;
                    case 4:
                        Driver driver = _deliveryService.AssignDriver(order, restaurant.Location);
                        Console.WriteLine("Driver " + driver.Name + " was assigned.");
                        break;
                    case 5:
                        _orderService.MarkPickedUp(orderId);
                        break;
                    case 6:
                        _orderService.MarkDelivered(orderId);
                        break;
                }

                Console.WriteLine("Order " + orderId + " is now " + order.GetCurrentStatus() + ".");
            }
            catch (Exception ex) when (ex is InvalidOrderStatusException
                or NoDriverAvailableException
                or DriverNotFoundException
                or ArgumentException
                or InvalidOperationException)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }
}