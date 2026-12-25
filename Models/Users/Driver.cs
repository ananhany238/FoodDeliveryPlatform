namespace FoodDeliveryPlatform.Models.Users;

public class Driver : User 
{
    public bool IsAvailable { get; set; } = true;
    public int? CurrentOrderId { get; set; }

    public Driver(int id, string name, string phone, bool isAvailable = true)
        : base(id, name, phone)
    {
        IsAvailable = isAvailable;
    }

    public bool PickUpOrder(int orderId)
    {
        if (!IsAvailable)
        {
            return false;
        }

        CurrentOrderId = orderId;
        IsAvailable = false;
        return true;
    }

    public void CompleteDelivery()
    {
        CurrentOrderId = null;
        IsAvailable = true;
    }

    public void MarkAsBusy()
    {
        IsAvailable = false;
    }

    public void MarkAsAvailable()
    {
        IsAvailable = true;
    }
}
