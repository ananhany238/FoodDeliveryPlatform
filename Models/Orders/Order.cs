using FoodDeliveryPlatform.Exceptions;
using FoodDeliveryPlatform.Interfaces;
using FoodDeliveryPlatform.Models.Delivery;
using FoodDeliveryPlatform.Models.Promotions;
using FoodDeliveryPlatform.Models.Restaurants;
using FoodDeliveryPlatform.Models.Users;

namespace FoodDeliveryPlatform.Models.Orders;

public class Order : ITrackable
{
    private const decimal AcceptedCancellationRate = 0.10m;
    private const decimal PreparingCancellationRate = 0.50m;
    private const decimal ReadyCancellationRate = 0.75m;

    public int Id { get; private set; }
    public Customer Customer { get; private set; }
    public Restaurant Restaurant { get; private set; }
    public Driver? Driver { get; private set; }
    private readonly List<OrderItem> _items;
    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public PromoCode? AppliedPromoCode { get; private set; }
    public decimal DeliveryFee { get; private set; }
    public Location? DeliveryLocation { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public decimal CancellationFee { get; private set; }

    public decimal FinalPrice
    {
        get
        {
            return TotalPrice + DeliveryFee - DiscountAmount;
        }
    }

    public decimal AmountDue
    {
        get
        {
            return Status == OrderStatus.Cancelled ? CancellationFee : FinalPrice;
        }
    }

    public decimal TotalPrice
    {
        get
        {
            decimal total = 0;

            foreach (OrderItem item in Items)
            {
                total += item.TotalPrice;
            }

            return total;
        }
    }

    public Order(int id, Customer customer, Restaurant restaurant, List<OrderItem> items)
    {
        if (id <= 0)
            throw new ArgumentException("Invalid order ID.");

        if (customer == null)
            throw new ArgumentNullException(nameof(customer));

        if (restaurant == null)
            throw new ArgumentNullException(nameof(restaurant));

        if (items == null || items.Count == 0)
            throw new ArgumentException(
                "An order must contain at least one item.", nameof(items));

        foreach (OrderItem item in items)
        {
            if (item == null)
                throw new ArgumentException("Order cannot contain null items.");
        }

        Id = id;
        Customer = customer;
        Restaurant = restaurant;
        _items = new List<OrderItem>(items);

        Status = OrderStatus.Placed;
        CreatedAt = DateTime.Now;
    }

    public Order(
        int id,
        Customer customer,
        Restaurant restaurant,
        Driver? driver,
        List<OrderItem> items,
        OrderStatus status,
        DateTime createdAt,
        PromoCode? promo,
        decimal deliveryFee,
        decimal discountAmount,
        decimal cancellationFee)
        : this(id, customer, restaurant, items)
    {
        if (!Enum.IsDefined(status))
            throw new InvalidOrderStatusException("Unknown order status.");

        if (deliveryFee < 0)
            throw new ArgumentException("Invalid delivery fee.");

        if (discountAmount < 0 || discountAmount > TotalPrice + deliveryFee)
            throw new ArgumentException("Invalid discount amount.");

        if (promo == null && discountAmount != 0)
            throw new ArgumentException("A discount needs a promo code.");

        if (cancellationFee < 0)
            throw new ArgumentException("Invalid cancellation fee.");

        if (cancellationFee > 0 && status != OrderStatus.Cancelled)
            throw new InvalidOrderStatusException(
                "Only a cancelled order can have a cancellation fee.");

        if (driver == null && (status == OrderStatus.PickedUp || status == OrderStatus.Delivered))
            throw new InvalidOrderStatusException(
                "An order that was picked up or delivered must have a driver.");

        Status = status;
        CreatedAt = createdAt;
        Driver = driver;
        AppliedPromoCode = promo;
        DeliveryFee = deliveryFee;
        DiscountAmount = discountAmount;
        CancellationFee = cancellationFee;
    }

    public void Accept()
    {
        if (Status != OrderStatus.Placed)
            throw new InvalidOrderStatusException(
                "Only placed orders can be accepted.");

        Status = OrderStatus.Accepted;
    }

    public void StartPreparing()
    {
        if (Status != OrderStatus.Accepted)
            throw new InvalidOrderStatusException(
                "Only accepted orders can start preparing.");

        Status = OrderStatus.Preparing;
    }

    public void MarkReadyForPickup()
    {
        if (Status != OrderStatus.Preparing)
            throw new InvalidOrderStatusException(
                "Order must be preparing before it is ready.");

        Status = OrderStatus.ReadyForPickup;
    }

    public void AssignDriver(Driver driver)
    {
        if (driver == null)
            throw new ArgumentNullException(nameof(driver));

        if (Driver != null)
            throw new InvalidOrderStatusException(
                "This order already has a driver.");

        if (Status != OrderStatus.Accepted &&
            Status != OrderStatus.Preparing &&
            Status != OrderStatus.ReadyForPickup)
        {
            throw new InvalidOrderStatusException(
                "A driver can only be assigned to an accepted order that has not been picked up yet.");
        }

        if (!driver.PickUpOrder(Id))
            throw new InvalidOrderStatusException(
                "This driver is not available.");

        Driver = driver;
    }

    public void MarkPickedUp()
    {
        if (Status != OrderStatus.ReadyForPickup)
            throw new InvalidOrderStatusException(
                "Order must be ready before pickup.");

        if (Driver == null)
            throw new InvalidOrderStatusException(
                "A driver must be assigned before pickup.");

        Status = OrderStatus.PickedUp;
    }

    public void MarkDelivered()
    {
        if (Status != OrderStatus.PickedUp)
            throw new InvalidOrderStatusException(
                "Order must be picked up before delivery.");

        Status = OrderStatus.Delivered;
        Driver?.CompleteDelivery();
    }

    public decimal CalculateCancellationFee()
    {
        switch (Status)
        {
            case OrderStatus.Placed:
                return 0m;
            case OrderStatus.Accepted:
                return Math.Round(TotalPrice * AcceptedCancellationRate, 2);
            case OrderStatus.Preparing:
                return Math.Round(TotalPrice * PreparingCancellationRate, 2);
            case OrderStatus.ReadyForPickup:
                return Math.Round(TotalPrice * ReadyCancellationRate, 2);
            case OrderStatus.PickedUp:
                return FinalPrice;
            default:
                throw new InvalidOrderStatusException(
                    "This order cannot be cancelled.");
        }
    }

    public decimal Cancel()
    {
        decimal fee = CalculateCancellationFee();

        CancellationFee = fee;
        Status = OrderStatus.Cancelled;
        Driver?.CompleteDelivery();

        return fee;
    }

    public void SetDeliveryLocation(Location location)
    {
        DeliveryLocation = location ?? throw new ArgumentNullException(nameof(location));
    }

    public void SetDeliveryFee(decimal deliveryFee)
    {
        if (deliveryFee < 0)
            throw new ArgumentException("Invalid delivery fee.");

        if (AppliedPromoCode != null)
            throw new InvalidOperationException(
                "Cannot change delivery fee after applying a promo code.");

        DeliveryFee = deliveryFee;
    }

    public void ApplyPromoCode(PromoCode promo, decimal discountAmount)
    {
        if (promo == null)
            throw new ArgumentNullException(nameof(promo));

        if (AppliedPromoCode != null)
            throw new InvalidPromoCodeException(
                "Only one promo code can be applied to an order.");

        if (discountAmount < 0 || discountAmount > TotalPrice + DeliveryFee)
            throw new ArgumentException("Invalid discount amount.");

        AppliedPromoCode = promo;
        DiscountAmount = discountAmount;
    }

    public override string ToString()
    {
        return $"Order {Id} | {Restaurant.Name} | {Status} | {FinalPrice:0.00}";
    }

    public OrderStatus GetCurrentStatus()
    {
        return Status;
    }
}