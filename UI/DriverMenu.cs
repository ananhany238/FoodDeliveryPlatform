using FoodDeliveryPlatform.Exceptions;
using FoodDeliveryPlatform.Models.Reviews;
using FoodDeliveryPlatform.Models.Users;
using FoodDeliveryPlatform.Services;

namespace FoodDeliveryPlatform.UI;

public class DriverMenu
{
    private readonly DriverService _driverService;
    private readonly RatingService _ratingService;

    public DriverMenu(DriverService driverService, RatingService ratingService)
    {
        _driverService = driverService ?? throw new ArgumentNullException(nameof(driverService));
        _ratingService = ratingService ?? throw new ArgumentNullException(nameof(ratingService));
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine(" Driver Menu ");
            Console.WriteLine("1. View my rating and reviews");
            Console.WriteLine("2. Change my availability");
            Console.WriteLine("3. Back");
            int choice = ConsoleInput.ReadInt("Choose: ");

            try
            {
                switch (choice)
                {
                    case 1:
                        ShowRating();
                        break;
                    case 2:
                        ToggleAvailability();
                        break;
                    case 3:
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            catch (Exception ex) when (ex is InvalidReviewException
                or InvalidRatingException
                or InvalidOrderStatusException
                or DriverNotFoundException
                or NoDriverAvailableException
                or StorageException
                or ArgumentException)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    private void ShowRating()
    {
        int id = ConsoleInput.ReadInt("Driver id: ");
        Driver driver = _driverService.GetDriver(id);

        Console.WriteLine($"Driver {driver.Id} | Available: {driver.IsAvailable}");
        Console.WriteLine($"Average rating: {driver.Average:F1} from {driver.RatingsCount} reviews");

        List<Review> reviews = _ratingService.GetReviewsFor(driver.Id, ReviewTargetType.Driver);

        if (reviews.Count == 0)
        {
            Console.WriteLine("No reviews yet.");
            return;
        }

        foreach (Review review in reviews)
        {
            Console.WriteLine(review);
            if (review.Comment != "")
                Console.WriteLine("   " + review.Comment);
        }
    }

    private void ToggleAvailability()
    {
        int id = ConsoleInput.ReadInt("Driver id: ");
        Driver driver = _driverService.GetDriver(id);

        if (driver.IsAvailable)
        {
            driver.MarkAsBusy();
            Console.WriteLine("You are now marked as busy.");
        }
        else
        {
            driver.MarkAsAvailable();
            Console.WriteLine("You are now marked as available.");
        }
    }
}