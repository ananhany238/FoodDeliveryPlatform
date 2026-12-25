using System.Text.Json.Serialization;

namespace FoodDeliveryPlatform.Models.Restaurants;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(RegularDish), "regular")]
[JsonDerivedType(typeof(CustomizableDish), "customizable")]
[JsonDerivedType(typeof(ComboDish), "combo")]
public abstract class Dish
{
    private int _id;
    private int _restaurantId;
    private string _name = string.Empty;

    public int Id
    {
        get { return _id; }
        private set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Dish ID must be greater than zero.", nameof(Id));
            }
            _id = value;
        }
    }

    public int RestaurantId
    {
        get { return _restaurantId; }
        private set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Restaurant ID must be greater than zero.", nameof(RestaurantId));
            }
            _restaurantId = value;
        }
    }

    public string Name
    {
        get { return _name; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Dish name cannot be empty.", nameof(Name));
            }
            _name = value.Trim();
        }
    }

    [JsonIgnore]
    public virtual bool HasSizes
    {
        get { return false; }
    }

    protected Dish(int id, int restaurantId, string name)
    {
        Id = id;
        RestaurantId = restaurantId;
        Name = name;
    }

    public void UpdateName(string newName)
    {
        Name = newName;
    }

    public abstract decimal CalculatePrice(DishSize size, List<Extra>? extras = null);

    protected static decimal AddExtras(decimal price, List<Extra>? extras)
    {
        if (extras == null)
        {
            return price;
        }

        foreach (Extra extra in extras)
        {
            if (extra != null)
            {
                price += extra.Price;
            }
        }

        return price;
    }
}