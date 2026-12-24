using FoodDeliveryPlatform.Models.Users;


namespace FoodDeliveryPlatform.Services
{
    public class DriverService
    {
        private readonly List<Driver> _drivers = new List<Driver>();

        public void AddDriver(Driver driver)
        {
            //reject null drivers
            if (driver == null)
            {
                throw new ArgumentNullException(nameof(driver), "Driver cannot be null.");
            }
            //reject duplicate driver ids
            if (_drivers.Exists(d => d.Id == driver.Id))
            {
                throw new ArgumentException("A driver with the same ID already exists.");
            }
            _drivers.Add(driver);
        }

        public Driver GetDriver(int id)
        {
            return _drivers.FirstOrDefault(d => d.Id == id)
                ?? throw new KeyNotFoundException($"Driver with ID {id} was not found.");
        }
        //a list of all drivers
        public List<Driver> GetAllDrivers()
        {
            return new List<Driver>(_drivers);
        }
        //a list of all available drivers
        public List<Driver> GetAvailableDrivers()
        {
            return _drivers.Where(d => d.IsAvailable).ToList();
        }
    }
}
