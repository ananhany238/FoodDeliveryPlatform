using FoodDeliveryPlatform.Exceptions;
using FoodDeliveryPlatform.Interfaces;
using FoodDeliveryPlatform.Models.Promotions;
using FoodDeliveryPlatform.Models.Restaurants;
using FoodDeliveryPlatform.Models.Users;


namespace FoodDeliveryPlatform.Models.Orders;
public class Order : ITrackable
{

    public int Id { get; private set; }
    public Customer Customer { get; private set; }
    public Restaurant Restaurant { get; private set; }
    public List<OrderItem> Items { get; private set; }
    public OrderStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public PromoCode? AppliedPromoCode { get; private set; }
    public decimal DeliveryFee { get; private set; }
    public decimal DiscountAmount { get; private set; }
    public int DriverId { get; private set; }
    public decimal CancellationFee { get; private set; }
    public decimal FinalPrice
    {
        get
        {
            return TotalPrice + DeliveryFee - DiscountAmount;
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

    public Order(int id,Customer customer,Restaurant restaurant,List<OrderItem> items)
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
        Items = new List<OrderItem>(items);

        Status = OrderStatus.Placed;
        CreatedAt = DateTime.Now;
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

    public void MarkPickedUp()
    {
        if (Status != OrderStatus.ReadyForPickup)
            throw new InvalidOrderStatusException(
                "Order must be ready before pickup.");

        Status = OrderStatus.PickedUp;
    }

    public void MarkDelivered()
    {
        if (Status != OrderStatus.PickedUp)
            throw new InvalidOrderStatusException(
                "Order must be picked up before delivery.");

        Status = OrderStatus.Delivered;
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Delivered || Status == OrderStatus.Cancelled)
            throw new InvalidOrderStatusException("This order cannot be cancelled.");

        decimal orderAmount = TotalPrice + DeliveryFee;

        switch (Status)
        {
            case OrderStatus.Placed:
                CancellationFee = 0;
                break;

            case OrderStatus.Accepted:
                CancellationFee = orderAmount * 0.10m;
                break;

            case OrderStatus.Preparing:
                CancellationFee = orderAmount * 0.25m;
                break;

            case OrderStatus.ReadyForPickup:
                CancellationFee = orderAmount * 0.50m;
                break;

            case OrderStatus.PickedUp:
                CancellationFee = orderAmount;
                break;
        }

        Status = OrderStatus.Cancelled;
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


    public OrderStatus GetCurrentStatus()
    {
        return Status;
    }

    public void AssignDriver(int driverId)
    {
        if (driverId <= 0)
            throw new ArgumentException("Invalid driver ID.");

        if (DriverId != 0)
            throw new InvalidOperationException(
                "This order already has a driver.");

        if (Status != OrderStatus.ReadyForPickup)
            throw new InvalidOrderStatusException(
                "A driver can only be assigned to an order that is ready for pickup.");

        DriverId = driverId;
    }
}
