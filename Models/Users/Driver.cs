namespace FoodDeliveryPlatform.Models.Users;

public class Driver : User
{
    public bool IsAvailable { get; private set; }
    public int? CurrentOrderId { get; private set; }

    public Driver(int id, string name, string phone, bool isAvailable = true)
        : base(id, name, phone)
    {
        IsAvailable = isAvailable;
    }

    public bool AssignOrder(int orderId)
    {
        if (!IsAvailable || orderId <= 0)
            return false;

        CurrentOrderId = orderId;
        IsAvailable = false;
        return true;
    }

    public void CompleteDelivery()
    {
        CurrentOrderId = null;
        IsAvailable = true;
    }

    public void SetAvailability(bool isAvailable)
    {
        if (isAvailable && CurrentOrderId != null)
            return;

        IsAvailable = isAvailable;
    }
}
