namespace FoodDeliveryPlatform.Models.Restaurants;

public class Menu
{
    private List<Dish> _dishes = new List<Dish>();
    private List<Extra> _extras = new List<Extra>();

    public List<Dish> Dishes
    {
        get { return _dishes; }
    }

    public List<Extra> Extras
    {
        get { return _extras; }
    }

    public void AddDish(Dish dish)
    {
        if (dish == null)
        {
            throw new ArgumentNullException(nameof(dish), "Dish cannot be null.");
        }

        _dishes.Add(dish);
    }

    public bool RemoveDish(int dishId)
    {
        for (int i = 0; i < _dishes.Count; i++)
        {
            if (_dishes[i].Id == dishId)
            {
                _dishes.RemoveAt(i);
                return true;
            }
        }

        return false;
    }

    public Dish? FindDishById(int dishId)
    {
        foreach (Dish dish in _dishes)
        {
            if (dish.Id == dishId)
            {
                return dish;
            }
        }

        return null;
    }

    public List<Dish> SearchDishesByName(string keyword)
    {
        List<Dish> matches = new List<Dish>();

        if (string.IsNullOrWhiteSpace(keyword))
        {
            return matches;
        }

        string normalized = keyword.Trim().ToLowerInvariant();

        foreach (Dish dish in _dishes)
        {
            if (dish.Name.ToLowerInvariant().Contains(normalized))
            {
                matches.Add(dish);
            }
        }

        return matches;
    }

    public bool UpdateDishName(int dishId, string newName)
    {
        Dish? dish = FindDishById(dishId);
        if (dish == null)
        {
            return false;
        }

        dish.UpdateName(newName);
        return true;
    }

    public bool UpdateDishFixedPrice(int dishId, decimal newBasePrice)
    {
        Dish? dish = FindDishById(dishId);
        if (dish == null)
        {
            return false;
        }

        if (dish is not RegularDish regularDish)
        {
            throw new InvalidOperationException("This dish does not use a fixed base price.");
        }

        regularDish.UpdateFixedPrice(newBasePrice);
        return true;
    }

    public bool UpdateDishSizePrices(int dishId, decimal smallPrice, decimal mediumPrice, decimal largePrice)
    {
        Dish? dish = FindDishById(dishId);
        if (dish == null)
        {
            return false;
        }

        if (dish is not CustomizableDish customizableDish)
        {
            throw new InvalidOperationException("This dish does not use sizes.");
        }

        customizableDish.UpdateSizePrices(smallPrice, mediumPrice, largePrice);
        return true;
    }

    public void AddExtra(Extra extra)
    {
        if (extra == null)
        {
            throw new ArgumentNullException(nameof(extra), "Extra cannot be null.");
        }

        _extras.Add(extra);
    }

    public bool RemoveExtra(int extraId)
    {
        for (int i = 0; i < _extras.Count; i++)
        {
            if (_extras[i].Id == extraId)
            {
                _extras.RemoveAt(i);
                return true;
            }
        }

        return false;
    }

    public Extra? FindExtraById(int extraId)
    {
        foreach (Extra extra in _extras)
        {
            if (extra.Id == extraId)
            {
                return extra;
            }
        }

        return null;
    }

    public List<Extra> SearchExtrasByName(string keyword)
    {
        List<Extra> matches = new List<Extra>();

        if (string.IsNullOrWhiteSpace(keyword))
        {
            return matches;
        }

        string normalized = keyword.Trim().ToLowerInvariant();

        foreach (Extra extra in _extras)
        {
            if (extra.Name.ToLowerInvariant().Contains(normalized))
            {
                matches.Add(extra);
            }
        }

        return matches;
    }

    public bool UpdateExtraName(int extraId, string newName)
    {
        Extra? extra = FindExtraById(extraId);
        if (extra == null)
        {
            return false;
        }

        extra.UpdateName(newName);
        return true;
    }

    public bool UpdateExtraPrice(int extraId, decimal newPrice)
    {
        Extra? extra = FindExtraById(extraId);
        if (extra == null)
        {
            return false;
        }

        extra.UpdatePrice(newPrice);
        return true;
    }
}