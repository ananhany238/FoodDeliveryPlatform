namespace FoodDeliveryPlatform.Models.Restaurants;

public class Dish
{
    private int _id;
    private int _restaurantId;
    private string _name = string.Empty;
    private bool _hasSizes;
    private decimal _basePrice;
    private decimal _smallPrice;
    private decimal _mediumPrice;
    private decimal _largePrice;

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

    public bool HasSizes
    {
        get { return _hasSizes; }
        private set { _hasSizes = value; }
    }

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

    public decimal SmallPrice
    {
        get { return _smallPrice; }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("Small price cannot be negative.", nameof(SmallPrice));
            }
            _smallPrice = value;
        }
    }

    public decimal MediumPrice
    {
        get { return _mediumPrice; }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("Medium price cannot be negative.", nameof(MediumPrice));
            }
            _mediumPrice = value;
        }
    }

    public decimal LargePrice
    {
        get { return _largePrice; }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("Large price cannot be negative.", nameof(LargePrice));
            }
            _largePrice = value;
        }
    }

    public Dish(int id, int restaurantId, string name, decimal basePrice)
    {
        Id = id;
        RestaurantId = restaurantId;
        Name = name;
        HasSizes = false;
        BasePrice = basePrice;
    }

    public Dish(
        int id,
        int restaurantId,
        string name,
        decimal smallPrice,
        decimal mediumPrice,
        decimal largePrice)
    {
        Id = id;
        RestaurantId = restaurantId;
        Name = name;
        HasSizes = true;
        SmallPrice = smallPrice;
        MediumPrice = mediumPrice;
        LargePrice = largePrice;
    }

    public void UpdateName(string newName)
    {
        Name = newName;
    }

    public void UpdateFixedPrice(decimal newBasePrice)
    {
        if (HasSizes)
        {
            throw new InvalidOperationException("This dish uses size prices, not a fixed base price.");
        }

        BasePrice = newBasePrice;
    }

    public void UpdateSizePrices(decimal smallPrice, decimal mediumPrice, decimal largePrice)
    {
        if (!HasSizes)
        {
            throw new InvalidOperationException("This dish does not use sizes.");
        }

        SmallPrice = smallPrice;
        MediumPrice = mediumPrice;
        LargePrice = largePrice;
    }

    public decimal CalculatePrice(DishSize size, List<Extra>? extras = null)
    {
        decimal price = 0m;

        if (HasSizes == false)
        {
            price = BasePrice;
        }
        else
        {
            if (size == DishSize.Small)
            {
                price = SmallPrice;
            }
            else if (size == DishSize.Medium)
            {
                price = MediumPrice;
            }
            else if (size == DishSize.Large)
            {
                price = LargePrice;
            }
        }

        if (extras != null && extras.Count > 0)
        {
            foreach (Extra extra in extras)
            {
                price = price + extra.Price;
            }
        }

        return price;
    }

    public override string ToString()
    {
        if (HasSizes == false)
        {
            return Name + " - " + BasePrice.ToString("0.00");
        }

        return Name + " (S:" + SmallPrice.ToString("0.00") +
               " / M:" + MediumPrice.ToString("0.00") +
               " / L:" + LargePrice.ToString("0.00") + ")";
    }
}