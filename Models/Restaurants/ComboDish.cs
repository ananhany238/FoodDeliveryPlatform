using System.Text.Json.Serialization;

namespace FoodDeliveryPlatform.Models.Restaurants;

public class ComboDish : Dish
{
    private readonly List<Dish> _items;
    private decimal _discountPercent;

    public IReadOnlyList<Dish> Items
    {
        get { return _items; }
    }

    public decimal DiscountPercent
    {
        get { return _discountPercent; }
        private set
        {
            if (value < 0 || value > 100)
            {
                throw new ArgumentException("Discount must be between 0 and 100.", nameof(DiscountPercent));
            }
            _discountPercent = value;
        }
    }

    [JsonIgnore]
    public override bool HasSizes
    {
        get { return _items.Any(item => item.HasSizes); }
    }

    public ComboDish(int id, int restaurantId, string name, List<Dish> items, decimal discountPercent)
        : base(id, restaurantId, name)
    {
        if (items == null || items.Count < 2)
        {
            throw new ArgumentException("A combo must contain at least two dishes.", nameof(items));
        }

        foreach (Dish item in items)
        {
            if (item == null)
            {
                throw new ArgumentException("A combo cannot contain a null dish.", nameof(items));
            }

            if (item.RestaurantId != restaurantId)
            {
                throw new ArgumentException("All dishes in a combo must belong to the same restaurant.", nameof(items));
            }
        }

        _items = new List<Dish>(items);
        DiscountPercent = discountPercent;
    }

    public override decimal CalculatePrice(DishSize size, List<Extra>? extras = null)
    {
        decimal total = 0m;

        foreach (Dish item in _items)
        {
            total += item.CalculatePrice(size);
        }

        total = total * (100m - _discountPercent) / 100m;
        return Math.Round(AddExtras(total, extras), 2);
    }

    public override string ToString()
    {
        return Name + " (combo of " + _items.Count + " dishes, " + _discountPercent.ToString("0.##") + "% off)";
    }
}