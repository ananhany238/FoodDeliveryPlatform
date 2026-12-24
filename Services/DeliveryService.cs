using FoodDeliveryPlatform.Exceptions;
using FoodDeliveryPlatform.Models.Delivery;
using FoodDeliveryPlatform.Models.Orders;
using FoodDeliveryPlatform.Models.Users;

namespace FoodDeliveryPlatform.Services;

public class DeliveryService
{
    private const decimal BaseFee = 15m;
    private const decimal FeePerUnit = 2m;

    private readonly DriverService _driverService;

    public DeliveryService(DriverService driverService)
    {
        _driverService = driverService ?? throw new ArgumentNullException(nameof(driverService), "DriverService cannot be null.");
    }

    public Driver FindNearestDriver(Location pickup)
    {
        if (pickup == null)
            throw new ArgumentNullException(nameof(pickup), "Pickup location cannot be null.");

        Driver nearest = _driverService.GetAvailableDrivers()
            .OrderBy(d => d.Location.DistanceTo(pickup))
            .ThenByDescending(d => d.Average)
            .ThenBy(d => d.Id)
            .FirstOrDefault();

        if (nearest == null)
            throw new NoDriverAvailableException("No driver is available right now.");

        return nearest;
    }

    public decimal CalculateFee(Location restaurantLocation, Location customerLocation)
    {
        if (restaurantLocation == null)
            throw new ArgumentNullException(nameof(restaurantLocation), "Restaurant location cannot be null.");

        if (customerLocation == null)
            throw new ArgumentNullException(nameof(customerLocation), "Customer location cannot be null.");

        decimal distance = (decimal)restaurantLocation.DistanceTo(customerLocation);
        return Math.Round(BaseFee + distance * FeePerUnit, 2);
    }

    public Driver AssignDriver(Order order, Location pickup)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order), "Order cannot be null.");

        if (pickup == null)
            throw new ArgumentNullException(nameof(pickup), "Pickup location cannot be null.");

        if (order.DriverId != 0)
            throw new InvalidOperationException("This order already has a driver.");

        Driver driver = FindNearestDriver(pickup);
        order.AssignDriver(driver.Id);
        driver.MarkBusy();
        return driver;
    }

    public void ReleaseDriver(Driver driver)
    {
        if (driver == null)
            throw new ArgumentNullException(nameof(driver), "Driver cannot be null.");

        driver.MarkFree();
    }
}