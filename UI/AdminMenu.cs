using FoodDeliveryPlatform.Exceptions;
using FoodDeliveryPlatform.Models.Delivery;
using FoodDeliveryPlatform.Models.Reviews;
using FoodDeliveryPlatform.Models.Users;
using FoodDeliveryPlatform.Services;

namespace FoodDeliveryPlatform.UI;

public class AdminMenu
{
    private readonly DriverService _driverService;
    private readonly RatingService _ratingService;
    private readonly JsonFileStorage _storage;

    public AdminMenu(DriverService driverService, RatingService ratingService, JsonFileStorage storage)
    {
        _driverService = driverService ?? throw new ArgumentNullException(nameof(driverService));
        _ratingService = ratingService ?? throw new ArgumentNullException(nameof(ratingService));
        _storage = storage ?? throw new ArgumentNullException(nameof(storage));
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine("=== Admin Menu ===");
            Console.WriteLine("1. Add a driver");
            Console.WriteLine("2. List all drivers");
            Console.WriteLine("3. List all reviews");
            Console.WriteLine("4. Show reviews for a restaurant or driver");
            Console.WriteLine("5. Save all data");
            Console.WriteLine("6. Back");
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
                        SaveAll();
                        break;
                    case 6:
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            catch (Exception ex) when (ex is InvalidReviewException
                or InvalidRatingException
                or DriverNotFoundException
                or DuplicateDriverException
                or NoDriverAvailableException
                or StorageException)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    private void AddDriver()
    {
        int id = ConsoleInput.ReadInt("New driver id: ");
        string name = ConsoleInput.ReadText("Driver name: ");
        double x = ConsoleInput.ReadDouble("Location x: ");
        double y = ConsoleInput.ReadDouble("Location y: ");

        Driver driver = new Driver(id, name, new Location(x, y));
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
            Console.WriteLine($"Driver {driver.Id} | Available: {driver.IsAvailable} | Rating: {driver.Average:F1} ({driver.RatingsCount})");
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

    private void SaveAll()
    {
        _storage.Save("drivers.json", _driverService.GetAllDrivers());
        _storage.Save("reviews.json", _ratingService.GetAllReviews());
        Console.WriteLine("Data saved.");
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