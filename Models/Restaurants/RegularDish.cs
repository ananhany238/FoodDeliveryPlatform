namespace FoodDeliveryPlatform.Models.Restaurants;

public class RegularDish : Dish
{
    private decimal _basePrice;

    public decimal BasePrice
    {
        get { return _basePrice; }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("Base price cannot be negative.", nameof(BasePrice));
            }
            _basePrice = value;
        }
    }

    public RegularDish(int id, int restaurantId, string name, decimal basePrice)
        : base(id, restaurantId, name)
    {
        BasePrice = basePrice;
    }

    public void UpdateFixedPrice(decimal newBasePrice)
    {
        BasePrice = newBasePrice;
    }

    public override decimal CalculatePrice(DishSize size, List<Extra>? extras = null)
    {
        return AddExtras(BasePrice, extras);
    }

    public override string ToString()
    {
        return Name + " - " + BasePrice.ToString("0.00");
    }
}