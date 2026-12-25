using FoodDeliveryPlatform.Exceptions;
using FoodDeliveryPlatform.Models.Orders;
using FoodDeliveryPlatform.Models.Restaurants;
using FoodDeliveryPlatform.Services;

namespace FoodDeliveryPlatform.UI;

public class RestaurantMenu
{
    private readonly RestaurantService _restaurantService;
    private readonly OrderService _orderService;

    public RestaurantMenu(RestaurantService restaurantService, OrderService orderService)
    {
        _restaurantService = restaurantService ?? throw new ArgumentNullException(nameof(restaurantService));
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
    }

    public void Run()
    {
        Console.Write("Enter your Restaurant ID: ");
        int restaurantId = int.Parse(Console.ReadLine() ?? "0");
        Restaurant? restaurant = _restaurantService.GetRestaurantById(restaurantId);

        if (restaurant == null)
        {
            Console.WriteLine("Restaurant not found.");
            return;
        }

        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine($"=== Restaurant Menu ({restaurant.Id} - {restaurant.Name}) ===");
            Console.WriteLine("1. View restaurant info");
            Console.WriteLine("2. Update restaurant name & address");
            Console.WriteLine("3. View menu (dishes & extras)");
            Console.WriteLine("4. Search dishes by name");
            Console.WriteLine("5. Add dish");
            Console.WriteLine("6. Update dish name");
            Console.WriteLine("7. Update dish price");
            Console.WriteLine("8. Remove dish");
            Console.WriteLine("9. Add extra");
            Console.WriteLine("10. Update extra name");
            Console.WriteLine("11. Update extra price");
            Console.WriteLine("12. Remove extra");
            Console.WriteLine("13. Search extras by name");
            Console.WriteLine("14. View my orders");
            Console.WriteLine("15. Accept order");
            Console.WriteLine("16. Start preparing order");
            Console.WriteLine("17. Mark order ready for pickup");
            Console.WriteLine("0. Back");

            Console.Write("Choose: ");
            int choice = int.Parse(Console.ReadLine() ?? "0");

            try
            {
                switch (choice)
                {
                    case 1:
                        Console.WriteLine(restaurant);
                        break;
                    case 2:
                        UpdateRestaurantInfo(restaurant);
                        break;
                    case 3:
                        ViewMenu(restaurant);
                        break;
                    case 4:
                        SearchDishes(restaurant);
                        break;
                    case 5:
                        AddDish(restaurant);
                        break;
                    case 6:
                        UpdateDishName(restaurant);
                        break;
                    case 7:
                        UpdateDishPrice(restaurant);
                        break;
                    case 8:
                        RemoveDish(restaurant);
                        break;
                    case 9:
                        AddExtra(restaurant);
                        break;
                    case 10:
                        UpdateExtraName(restaurant);
                        break;
                    case 11:
                        UpdateExtraPrice(restaurant);
                        break;
                    case 12:
                        RemoveExtra(restaurant);
                        break;
                    case 13:
                        SearchExtras(restaurant);
                        break;
                    case 14:
                        ViewOrders(restaurant.Id);
                        break;
                    case 15:
                        UpdateOrderStatus(restaurant.Id, "accept");
                        break;
                    case 16:
                        UpdateOrderStatus(restaurant.Id, "prepare");
                        break;
                    case 17:
                        UpdateOrderStatus(restaurant.Id, "ready");
                        break;
                    case 0:
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            catch (Exception ex) when (ex is ArgumentException
                or InvalidOperationException
                or InvalidOrderStatusException)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    private void UpdateRestaurantInfo(Restaurant restaurant)
    {
        Console.Write("New name: ");
        string newName = Console.ReadLine() ?? string.Empty;
        Console.Write("New address: ");
        string newAddress = Console.ReadLine() ?? string.Empty;

        restaurant.UpdateName(newName);
        restaurant.UpdateAddress(newAddress);
        Console.WriteLine("Restaurant updated.");
    }

    private void ViewMenu(Restaurant restaurant)
    {
        Console.WriteLine("--- Dishes ---");
        if (restaurant.Menu.Dishes.Count == 0)
            Console.WriteLine("No dishes.");
        else
            foreach (Dish dish in restaurant.Menu.Dishes)
                Console.WriteLine($"{dish.Id} - {dish}");

        Console.WriteLine("--- Extras ---");
        if (restaurant.Menu.Extras.Count == 0)
            Console.WriteLine("No extras.");
        else
            foreach (Extra extra in restaurant.Menu.Extras)
                Console.WriteLine($"{extra.Id} - {extra}");
    }

    private void SearchDishes(Restaurant restaurant)
    {
        Console.Write("Search dish keyword: ");
        string keyword = Console.ReadLine() ?? string.Empty;
        List<Dish> matches = restaurant.Menu.SearchDishesByName(keyword);

        if (matches.Count == 0)
        {
            Console.WriteLine("No matching dishes.");
            return;
        }

        foreach (Dish dish in matches)
            Console.WriteLine($"{dish.Id} - {dish}");
    }

    private void AddDish(Restaurant restaurant)
    {
        Console.Write("Dish ID: ");
        int dishId = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Dish name: ");
        string name = Console.ReadLine() ?? string.Empty;
        Console.Write("Has sizes S/M/L? (y/n): ");
        string hasSizes = (Console.ReadLine() ?? string.Empty).ToLowerInvariant();

        Dish dish;
        if (hasSizes == "y")
        {
            Console.Write("Small price: ");
            decimal s = decimal.Parse(Console.ReadLine() ?? "0");
            Console.Write("Medium price: ");
            decimal m = decimal.Parse(Console.ReadLine() ?? "0");
            Console.Write("Large price: ");
            decimal l = decimal.Parse(Console.ReadLine() ?? "0");
            dish = new Dish(dishId, restaurant.Id, name, s, m, l);
        }
        else
        {
            Console.Write("Base price: ");
            decimal price = decimal.Parse(Console.ReadLine() ?? "0");
            dish = new Dish(dishId, restaurant.Id, name, price);
        }

        bool added = _restaurantService.AddDishToRestaurant(restaurant.Id, dish);
        Console.WriteLine(added ? "Dish added." : "Could not add dish.");
    }

    private void UpdateDishName(Restaurant restaurant)
    {
        Console.Write("Dish ID: ");
        int dishId = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("New dish name: ");
        string newName = Console.ReadLine() ?? string.Empty;

        bool updated = restaurant.Menu.UpdateDishName(dishId, newName);
        Console.WriteLine(updated ? "Dish name updated." : "Dish not found.");
    }

    private void UpdateDishPrice(Restaurant restaurant)
    {
        Console.Write("Dish ID: ");
        int dishId = int.Parse(Console.ReadLine() ?? "0");
        Dish? dish = restaurant.Menu.FindDishById(dishId);
        if (dish == null)
        {
            Console.WriteLine("Dish not found.");
            return;
        }

        if (dish.HasSizes)
        {
            Console.Write("New small price: ");
            decimal s = decimal.Parse(Console.ReadLine() ?? "0");
            Console.Write("New medium price: ");
            decimal m = decimal.Parse(Console.ReadLine() ?? "0");
            Console.Write("New large price: ");
            decimal l = decimal.Parse(Console.ReadLine() ?? "0");
            restaurant.Menu.UpdateDishSizePrices(dishId, s, m, l);
        }
        else
        {
            Console.Write("New base price: ");
            decimal price = decimal.Parse(Console.ReadLine() ?? "0");
            restaurant.Menu.UpdateDishFixedPrice(dishId, price);
        }

        Console.WriteLine("Price updated.");
    }

    private void RemoveDish(Restaurant restaurant)
    {
        Console.Write("Dish ID: ");
        int dishId = int.Parse(Console.ReadLine() ?? "0");
        bool removed = restaurant.Menu.RemoveDish(dishId);
        Console.WriteLine(removed ? "Dish removed." : "Dish not found.");
    }

    private void AddExtra(Restaurant restaurant)
    {
        Console.Write("Extra ID: ");
        int extraId = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Extra name: ");
        string name = Console.ReadLine() ?? string.Empty;
        Console.Write("Extra price: ");
        decimal price = decimal.Parse(Console.ReadLine() ?? "0");

        Extra extra = new Extra(extraId, name, price);
        restaurant.Menu.AddExtra(extra);
        Console.WriteLine("Extra added.");
    }

    private void UpdateExtraName(Restaurant restaurant)
    {
        Console.Write("Extra ID: ");
        int extraId = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("New extra name: ");
        string newName = Console.ReadLine() ?? string.Empty;

        bool updated = restaurant.Menu.UpdateExtraName(extraId, newName);
        Console.WriteLine(updated ? "Extra name updated." : "Extra not found.");
    }

    private void UpdateExtraPrice(Restaurant restaurant)
    {
        Console.Write("Extra ID: ");
        int extraId = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("New extra price: ");
        decimal newPrice = decimal.Parse(Console.ReadLine() ?? "0");

        bool updated = restaurant.Menu.UpdateExtraPrice(extraId, newPrice);
        Console.WriteLine(updated ? "Extra price updated." : "Extra not found.");
    }

    private void RemoveExtra(Restaurant restaurant)
    {
        Console.Write("Extra ID: ");
        int extraId = int.Parse(Console.ReadLine() ?? "0");
        bool removed = restaurant.Menu.RemoveExtra(extraId);
        Console.WriteLine(removed ? "Extra removed." : "Extra not found.");
    }

    private void SearchExtras(Restaurant restaurant)
    {
        Console.Write("Search extra keyword: ");
        string keyword = Console.ReadLine() ?? string.Empty;
        List<Extra> matches = restaurant.Menu.SearchExtrasByName(keyword);

        if (matches.Count == 0)
        {
            Console.WriteLine("No matching extras.");
            return;
        }

        foreach (Extra extra in matches)
            Console.WriteLine($"{extra.Id} - {extra}");
    }

    private void ViewOrders(int restaurantId)
    {
        bool any = false;
        /*foreach (Order order in _orderService.GetAllOrders())
        {
            if (order.Restaurant.Id == restaurantId)
            {
                Console.WriteLine($"Order #{order.Id} | Customer: {order.Customer.Name} | Status: {order.Status} | Total: {order.FinalPrice:C}");
                any = true;
            }
        }*/

        if (!any)
            Console.WriteLine("No orders for this restaurant.");
    }
    
    private void UpdateOrderStatus(int restaurantId, string action)
    {
        Console.Write("Order ID: ");
        int orderId = int.Parse(Console.ReadLine() ?? "0");
        //Order order = _orderService.GetOrder(orderId);

        /*if (order.Restaurant.Id != restaurantId)
        {
            Console.WriteLine("This order does not belong to your restaurant.");
            return;
        }*/

        switch (action)
        {
            case "accept":
                //_orderService.AcceptOrder(orderId);
                Console.WriteLine("Order accepted.");
                break;
            case "prepare":
                //_orderService.StartPreparingOrder(orderId);
                Console.WriteLine("Order preparing.");
                break;
            case "ready":
                //_orderService.MarkReadyForPickup(orderId);
                Console.WriteLine("Order ready for pickup.");
                break;
        }
    }
}