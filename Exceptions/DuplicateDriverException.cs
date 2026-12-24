namespace FoodDeliveryPlatform.Exceptions;

public class DuplicateDriverException : Exception
{
    public DuplicateDriverException(string message) : base(message)
    {
    }
}