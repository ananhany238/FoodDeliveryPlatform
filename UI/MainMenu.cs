namespace FoodDeliveryPlatform.UI;

public class MainMenu
{
    private const bool ShowErrorDetails = false;

    private readonly CustomerMenu _customerMenu;
    private readonly RestaurantMenu _restaurantMenu;
    private readonly DriverMenu _driverMenu;
    private readonly AdminMenu _adminMenu;

    public MainMenu(CustomerMenu customerMenu, RestaurantMenu restaurantMenu, DriverMenu driverMenu, AdminMenu adminMenu)
    {
        _customerMenu = customerMenu ?? throw new ArgumentNullException(nameof(customerMenu));
        _restaurantMenu = restaurantMenu ?? throw new ArgumentNullException(nameof(restaurantMenu));
        _driverMenu = driverMenu ?? throw new ArgumentNullException(nameof(driverMenu));
        _adminMenu = adminMenu ?? throw new ArgumentNullException(nameof(adminMenu));
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine(" Food Delivery Platform ");
            Console.WriteLine("1. Customer");
            Console.WriteLine("2. Restaurant");
            Console.WriteLine("3. Driver");
            Console.WriteLine("4. Admin");
            Console.WriteLine("5. Exit");
            int choice = ConsoleInput.ReadInt("Choose: ");

            try
            {
                switch (choice)
                {
                    case 1:
                        _customerMenu.Run();
                        break;
                    case 2:
                        _restaurantMenu.Run();
                        break;
                    case 3:
                        _driverMenu.Run();
                        break;
                    case 4:
                        _adminMenu.Run();
                        break;
                    case 5:
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            catch (Exception ex)
            {
                if (ShowErrorDetails)
                    Console.WriteLine("Something went wrong: " + ex);
                else
                    Console.WriteLine("Something went wrong: " + ex.Message);
            }
        }
    }
}