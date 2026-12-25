using System.Text.Json.Serialization;

namespace FoodDeliveryPlatform.Models.Restaurants;

public class CustomizableDish : Dish
{
    private decimal _smallPrice;
    private decimal _mediumPrice;
    private decimal _largePrice;

    public decimal SmallPrice
    {
        get { return _smallPrice; }
        private set { _smallPrice = EnsureNotNegative(value, nameof(SmallPrice)); }
    }

    public decimal MediumPrice
    {
        get { return _mediumPrice; }
        private set { _mediumPrice = EnsureNotNegative(value, nameof(MediumPrice)); }
    }

    public decimal LargePrice
    {
        get { return _largePrice; }
        private set { _largePrice = EnsureNotNegative(value, nameof(LargePrice)); }
    }

    [JsonIgnore]
    public override bool HasSizes
    {
        get { return true; }
    }

    public CustomizableDish(int id, int restaurantId, string name, decimal smallPrice, decimal mediumPrice, decimal largePrice)
        : base(id, restaurantId, name)
    {
        SmallPrice = smallPrice;
        MediumPrice = mediumPrice;
        LargePrice = largePrice;
    }

    public void UpdateSizePrices(decimal smallPrice, decimal mediumPrice, decimal largePrice)
    {
        SmallPrice = smallPrice;
        MediumPrice = mediumPrice;
        LargePrice = largePrice;
    }

    public override decimal CalculatePrice(DishSize size, List<Extra>? extras = null)
    {
        decimal price = size switch
        {
            DishSize.Small => SmallPrice,
            DishSize.Medium => MediumPrice,
            DishSize.Large => LargePrice,
            _ => throw new ArgumentException("Unknown dish size.", nameof(size))
        };

        return AddExtras(price, extras);
    }

    public override string ToString()
    {
        return Name + " (S:" + SmallPrice.ToString("0.00") +
               " / M:" + MediumPrice.ToString("0.00") +
               " / L:" + LargePrice.ToString("0.00") + ")";
    }

    private static decimal EnsureNotNegative(decimal value, string name)
    {
        if (value < 0)
        {
            throw new ArgumentException(name + " cannot be negative.", name);
        }

        return value;
    }
}