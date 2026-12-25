using FoodDeliveryPlatform.Exceptions;
using FoodDeliveryPlatform.Models.Delivery;
using FoodDeliveryPlatform.Models.Promotions;
using FoodDeliveryPlatform.Models.Restaurants;
using FoodDeliveryPlatform.Models.Reviews;
using FoodDeliveryPlatform.Models.Users;
using FoodDeliveryPlatform.Services;

namespace FoodDeliveryPlatform.UI;

public class AdminMenu
{
    private readonly RestaurantService _restaurantService;
    private readonly OrderService _orderService;
    private readonly DriverService _driverService;
    private readonly RatingService _ratingService;
    private readonly PromoService _promoService;
    private readonly DataManager _dataManager;

    public AdminMenu(RestaurantService restaurantService, OrderService orderService, DriverService driverService, RatingService ratingService, PromoService promoService, DataManager dataManager)
    {
        _restaurantService = restaurantService ?? throw new ArgumentNullException(nameof(restaurantService));
        _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        _driverService = driverService ?? throw new ArgumentNullException(nameof(driverService));
        _ratingService = ratingService ?? throw new ArgumentNullException(nameof(ratingService));
        _promoService = promoService ?? throw new ArgumentNullException(nameof(promoService));
        _dataManager = dataManager ?? throw new ArgumentNullException(nameof(dataManager));
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("Admin Menu");
            Console.WriteLine("1. Add a driver");
            Console.WriteLine("2. List all drivers");
            Console.WriteLine("3. List all reviews");
            Console.WriteLine("4. Show reviews for a restaurant or driver");
            Console.WriteLine("5. Add a promo code");
            Console.WriteLine("6. List promo codes");
            Console.WriteLine("7. Deactivate a promo code");
            Console.WriteLine("8. Save all data");
            Console.WriteLine("9. Add a restaurant");
            Console.WriteLine("10. Remove a restaurant");
            Console.WriteLine("11. Back");
            int choice = ConsoleInput.ReadInt("Choose: ");

            try
            {
                switch (choice)
                {
                    case 1:
                        AddDriver();
                        break;
                    case 2:
                        ListDrivers();
                        break;
                    case 3:
                        PrintReviews(_ratingService.GetAllReviews());
                        break;
                    case 4:
                        ShowReviewsForTarget();
                        break;
                    case 5:
                        AddPromo();
                        break;
                    case 6:
                        ListPromos();
                        break;
                    case 7:
                        DeactivatePromo();
                        break;
                    case 8:
                        _dataManager.SaveAll();
                        Console.WriteLine("Data saved.");
                        break;
                    case 9:
                        AddRestaurant();
                        break;
                    case 10:
                        RemoveRestaurant();
                        break;
                    case 11:
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            catch (Exception ex) when (ex is InvalidReviewException
                or InvalidRatingException
                or InvalidPromoCodeException
                or DriverNotFoundException
                or DuplicateDriverException
                or NoDriverAvailableException
                or StorageException
                or ArgumentException)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    private void AddRestaurant()
    {
        int id = ConsoleInput.ReadInt("New restaurant id: ");
        string name = ConsoleInput.ReadText("Name: ");
        string address = ConsoleInput.ReadText("Address: ");
        double x = ConsoleInput.ReadDouble("Location x: ");
        double y = ConsoleInput.ReadDouble("Location y: ");

        Restaurant restaurant = new Restaurant(id, name, address, new Location(x, y));

        if (_restaurantService.AddRestaurant(restaurant))
            Console.WriteLine("Restaurant added.");
        else
            Console.WriteLine("A restaurant with this id already exists.");
    }

    private void RemoveRestaurant()
    {
        int id = ConsoleInput.ReadInt("Restaurant id to remove: ");

        if (_restaurantService.GetRestaurantById(id) == null)
        {
            Console.WriteLine("Restaurant not found.");
            return;
        }

        if (_orderService.GetAllOrders().Any(order => order.Restaurant.Id == id))
        {
            Console.WriteLine("Cannot remove a restaurant that has orders.");
            return;
        }

        _restaurantService.RemoveRestaurant(id);
        Console.WriteLine("Restaurant removed.");
    }

    private void AddDriver()
    {
        int id = ConsoleInput.ReadInt("New driver id: ");
        string name = ConsoleInput.ReadText("Driver name: ");
        string phone = ConsoleInput.ReadText("Driver phone: ");
        double x = ConsoleInput.ReadDouble("Location x: ");
        double y = ConsoleInput.ReadDouble("Location y: ");

        Driver driver = new Driver(id, name, phone, new Location(x, y));
        _driverService.AddDriver(driver);
        Console.WriteLine("Driver added.");
    }

    private void ListDrivers()
    {
        List<Driver> drivers = _driverService.GetAllDrivers();

        if (drivers.Count == 0)
        {
            Console.WriteLine("No drivers yet.");
            return;
        }

        foreach (Driver driver in drivers)
            Console.WriteLine($"Driver {driver.Id} | {driver.Name} | Available: {driver.IsAvailable} | Rating: {driver.Average:F1} ({driver.RatingsCount})");
    }

    private void ShowReviewsForTarget()
    {
        Console.WriteLine("1. Restaurant");
        Console.WriteLine("2. Driver");
        int kind = ConsoleInput.ReadInt("Choose: ");

        if (kind != 1 && kind != 2)
        {
            Console.WriteLine("Invalid choice.");
            return;
        }

        ReviewTargetType type = kind == 1 ? ReviewTargetType.Restaurant : ReviewTargetType.Driver;
        int id = ConsoleInput.ReadInt("Id: ");
        PrintReviews(_ratingService.GetReviewsFor(id, type));
    }

    private void AddPromo()
    {
        Console.WriteLine("1. Percentage off the items");
        Console.WriteLine("2. Fixed amount off the items");
        Console.WriteLine("3. Free delivery");
        int kind = ConsoleInput.ReadInt("Choose: ");

        if (kind < 1 || kind > 3)
        {
            Console.WriteLine("Invalid choice.");
            return;
        }

        string code = ConsoleInput.ReadText("Code: ");
        int days = ConsoleInput.ReadInt("Valid for how many days from today: ");
        decimal minimum = ConsoleInput.ReadDecimal("Minimum order amount: ");
        DateTime expiry = DateTime.Now.AddDays(days);

        PromoCode promo;

        if (kind == 1)
        {
            decimal percentage = ConsoleInput.ReadDecimal("Percentage (1 to 100): ");
            promo = new PercentagePromo(code, expiry, minimum, percentage);
        }
        else if (kind == 2)
        {
            decimal amount = ConsoleInput.ReadDecimal("Discount amount: ");
            promo = new FixedPromo(code, expiry, minimum, amount);
        }
        else
        {
            promo = new FreeDeliveryPromo(code, expiry, minimum);
        }

        _promoService.AddPromoCode(promo);
        Console.WriteLine("Promo code added.");
    }

    private void ListPromos()
    {
        List<PromoCode> promos = _promoService.GetAllPromoCodes();

        if (promos.Count == 0)
        {
            Console.WriteLine("No promo codes yet.");
            return;
        }

        foreach (PromoCode promo in promos)
            Console.WriteLine($"{promo.Code} | {promo.GetType().Name} | expires {promo.ExpiryDate:yyyy-MM-dd} | active: {promo.IsActive} | minimum {promo.MinimumOrderAmount:0.00}");
    }

    private void DeactivatePromo()
    {
        string code = ConsoleInput.ReadText("Code to deactivate: ");
        _promoService.GetPromoCode(code).Deactivate();
        Console.WriteLine("Promo code deactivated.");
    }

    private static void PrintReviews(List<Review> reviews)
    {
        if (reviews.Count == 0)
        {
            Console.WriteLine("No reviews found.");
            return;
        }

        foreach (Review review in reviews)
            Console.WriteLine(review);
    }
}