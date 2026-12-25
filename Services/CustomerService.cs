using FoodDeliveryPlatform.Models.Users;

namespace FoodDeliveryPlatform.Services;

public class CustomerService
{
    private readonly List<Customer> _customers = new List<Customer>();

    public void AddCustomer(Customer customer)
    {
        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        if (_customers.Any(c => c.Id == customer.Id))
            throw new ArgumentException("A customer with this id already exists.");

        _customers.Add(customer);
    }

    public Customer GetCustomer(int id)
    {
        return _customers.FirstOrDefault(c => c.Id == id)
            ?? throw new ArgumentException("Customer not found.");
    }

    public List<Customer> GetAllCustomers()
    {
        return new List<Customer>(_customers);
    }

    public void LoadCustomers(List<Customer> loaded)
    {
        if (loaded == null)
            throw new ArgumentNullException(nameof(loaded));

        _customers.Clear();
        _customers.AddRange(loaded);
    }
}