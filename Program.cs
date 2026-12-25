using FoodDeliveryPlatform.Exceptions;
using FoodDeliveryPlatform.Services;
using FoodDeliveryPlatform.UI;

namespace FoodDeliveryPlatform
{
    public class Program
    {
        static void Main(string[] args)
        {
            JsonFileStorage storage = new JsonFileStorage();

            CustomerService customerService = new CustomerService();
            RestaurantService restaurantService = new RestaurantService();
            DriverService driverService = new DriverService();
            OrderService orderService = new OrderService();
            CartService cartService = new CartService();
            PromoService promoService = new PromoService();
            DeliveryService deliveryService = new DeliveryService(driverService);
            RatingService ratingService = new RatingService(orderService, restaurantService, driverService);

            DataManager dataManager = new DataManager(storage, customerService, restaurantService, driverService, promoService, orderService, ratingService);

            bool canSave = true;

            try
            {
                dataManager.LoadAll();
            }
            catch (StorageException ex)
            {
                canSave = false;
                Console.WriteLine("Could not load saved data: " + ex.Message);
                Console.WriteLine("Saving on exit is turned off so the damaged file is not overwritten.");
            }

            CustomerMenu customerMenu = new CustomerMenu(customerService, restaurantService, cartService, orderService, promoService, deliveryService, ratingService, () =>
            {
                if (canSave)
                    dataManager.SaveAll();
            });
            RestaurantMenu restaurantMenu = new RestaurantMenu(restaurantService, orderService, deliveryService);
            DriverMenu driverMenu = new DriverMenu(driverService, ratingService, orderService);
            AdminMenu adminMenu = new AdminMenu(restaurantService, orderService, driverService, ratingService, promoService, dataManager);
            MainMenu mainMenu = new MainMenu(customerMenu, restaurantMenu, driverMenu, adminMenu);

            mainMenu.Run();

            if (canSave)
            {
                try
                {
                    dataManager.SaveAll();
                    Console.WriteLine("Data saved. Goodbye.");
                }
                catch (StorageException ex)
                {
                    Console.WriteLine("Could not save data: " + ex.Message);
                }
            }
        }
    }
}