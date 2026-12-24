namespace FoodDeliveryPlatform.Exceptions;

public class NoDriverAvailableException : Exception
{
    public NoDriverAvailableException(string message) : base(message)
    {
    }
}