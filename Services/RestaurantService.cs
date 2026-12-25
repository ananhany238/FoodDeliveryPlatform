using FoodDeliveryPlatform.Models.Restaurants;

namespace FoodDeliveryPlatform.Services;

public class RestaurantService
{
    private List<Restaurant> _restaurants = new List<Restaurant>();

    public List<Restaurant> GetAllRestaurants()
    {
        return new List<Restaurant>(_restaurants);
    }

    public Restaurant? GetRestaurantById(int id)
    {
        for (int i = 0; i < _restaurants.Count; i++)
        {
            if (_restaurants[i].Id == id)
            {
                return _restaurants[i];
            }
        }

        return null;
    }

    public List<Restaurant> SearchRestaurantsByName(string name)
    {
        List<Restaurant> matches = new List<Restaurant>();

        if (string.IsNullOrWhiteSpace(name))
        {
            return matches;
        }

        string keyword = name.Trim().ToLowerInvariant();

        for (int i = 0; i < _restaurants.Count; i++)
        {
            if (_restaurants[i].Name.ToLowerInvariant().Contains(keyword))
            {
                matches.Add(_restaurants[i]);
            }
        }

        return matches;
    }

    public bool AddRestaurant(Restaurant restaurant)
    {
        if (restaurant == null)
        {
            return false;
        }

        if (GetRestaurantById(restaurant.Id) != null)
        {
            return false;
        }

        _restaurants.Add(restaurant);
        return true;
    }

    public bool RemoveRestaurant(int id)
    {
        for (int i = 0; i < _restaurants.Count; i++)
        {
            if (_restaurants[i].Id == id)
            {
                _restaurants.RemoveAt(i);
                return true;
            }
        }

        return false;
    }

    public bool AddDishToRestaurant(int restaurantId, Dish dish)
    {
        if (dish == null)
        {
            return false;
        }

        Restaurant? restaurant = GetRestaurantById(restaurantId);
        if (restaurant == null)
        {
            return false;
        }

        if (dish.RestaurantId != restaurant.Id)
        {
            return false;
        }

        restaurant.Menu.AddDish(dish);
        return true;
    }
}