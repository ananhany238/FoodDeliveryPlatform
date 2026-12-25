using FoodDeliveryPlatform.Exceptions;
using FoodDeliveryPlatform.Models.Users;

namespace FoodDeliveryPlatform.Services;

public class DriverService
{
    private readonly List<Driver> _drivers = new List<Driver>();

    public void AddDriver(Driver driver)
    {
        if (driver == null)
            throw new ArgumentNullException(nameof(driver), "Driver cannot be null.");

        if (_drivers.Any(d => d.Id == driver.Id))
            throw new DuplicateDriverException($"A driver with ID {driver.Id} already exists.");

        _drivers.Add(driver);
    }

    public Driver GetDriver(int id)
    {
        return _drivers.FirstOrDefault(d => d.Id == id)
            ?? throw new DriverNotFoundException($"Driver with ID {id} was not found.");
    }

    public List<Driver> GetAllDrivers()
    {
        return new List<Driver>(_drivers);
    }

    public List<Driver> GetAvailableDrivers()
    {
        return _drivers.Where(d => d.IsAvailable).ToList();
    }

    public void LoadDrivers(List<Driver> loaded)
    {
        if (loaded == null)
            throw new ArgumentNullException(nameof(loaded), "Driver list cannot be null.");

        _drivers.Clear();
        _drivers.AddRange(loaded);
    }
}