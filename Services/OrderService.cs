using FoodDeliveryPlatform.Exceptions;
using FoodDeliveryPlatform.Models.Orders;

namespace FoodDeliveryPlatform.Services;

public class OrderService
{
    private List<Order> _orders = new List<Order>();

    private static int _nextOrderId = 1;

    public Order PlaceOrder(Cart cart)
    {
        if (cart == null)
            throw new ArgumentNullException(nameof(cart));

        if (cart.Items.Count == 0)
            throw new InvalidCartException("Cannot place an empty cart.");

        List<OrderItem> orderItems = new List<OrderItem>();

        int orderItemId = 1;

        foreach (CartItem cartItem in cart.Items)
        {
            OrderItem orderItem = new OrderItem(orderItemId, cartItem);

            orderItems.Add(orderItem);

            orderItemId++;
        }

        Order order = new Order(
            _nextOrderId,
            cart.Customer,
            cart.Restaurant,
            orderItems
        );

        _orders.Add(order);

        _nextOrderId++;

        cart.Clear();

        return order;
    }

    public Order GetOrder(int orderId)
    {
        foreach (Order order in _orders)
        {
            if (order.Id == orderId)
                return order;
        }

        throw new ArgumentException("Order not found.");
    }

    public List<Order> GetAllOrders()
    {
        return new List<Order>(_orders);
    }

    public void LoadOrders(List<Order> loaded)
    {
        if (loaded == null)
            throw new ArgumentNullException(nameof(loaded));

        if (loaded.Select(o => o.Id).Distinct().Count() != loaded.Count)
            throw new StorageException("orders.json contains two orders with the same id.");

        _orders.Clear();
        _orders.AddRange(loaded);

        if (loaded.Count > 0)
            _nextOrderId = Math.Max(_nextOrderId, loaded.Max(o => o.Id) + 1);
    }

    public void AcceptOrder(int orderId)
    {
        Order order = GetOrder(orderId);
        order.Accept();
    }

    public void StartPreparingOrder(int orderId)
    {
        Order order = GetOrder(orderId);
        order.StartPreparing();
    }

    public void MarkReadyForPickup(int orderId)
    {
        Order order = GetOrder(orderId);
        order.MarkReadyForPickup();
    }

    public void MarkPickedUp(int orderId)
    {
        Order order = GetOrder(orderId);
        order.MarkPickedUp();
    }

    public void MarkDelivered(int orderId)
    {
        Order order = GetOrder(orderId);
        order.MarkDelivered();
    }

    public decimal CancelOrder(int orderId)
    {
        Order order = GetOrder(orderId);
        return order.Cancel();
    }
}