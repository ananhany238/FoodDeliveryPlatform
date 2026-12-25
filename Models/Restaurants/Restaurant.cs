using System.Text.Json.Serialization;
using FoodDeliveryPlatform.Exceptions;
using FoodDeliveryPlatform.Interfaces;
using FoodDeliveryPlatform.Models.Delivery;
using FoodDeliveryPlatform.Models.Reviews;

namespace FoodDeliveryPlatform.Models.Restaurants;

public class Restaurant : IRateable
{
    private int _id;
    private string _name = string.Empty;
    private string _address = string.Empty;
    private Location _location;
    private Menu _menu = new Menu();
    private readonly List<Review> _reviews = new List<Review>();

    public int Id
    {
        get { return _id; }
        private set
        {
            if (value <= 0)
            {
                throw new ArgumentException("Restaurant ID must be greater than zero.", nameof(Id));
            }
            _id = value;
        }
    }

    public string Name
    {
        get { return _name; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Restaurant name cannot be empty.", nameof(Name));
            }
            _name = value.Trim();
        }
    }

    public string Address
    {
        get { return _address; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Restaurant address cannot be empty.", nameof(Address));
            }
            _address = value.Trim();
        }
    }

    public Location Location
    {
        get { return _location; }
    }

    public Menu Menu
    {
        get { return _menu; }
    }

    [JsonIgnore]
    public double Average => _reviews.Count == 0 ? 0 : _reviews.Average(r => r.Score);

    [JsonIgnore]
    public int RatingsCount => _reviews.Count;

    public Restaurant(int id, string name, string address, Location location)
    {
        Id = id;
        Name = name;
        Address = address;
        _location = location ?? throw new ArgumentNullException(nameof(location), "Restaurant location cannot be null.");
    }

    public void UpdateName(string newName)
    {
        Name = newName;
    }

    public void UpdateAddress(string newAddress)
    {
        Address = newAddress;
    }

    public void AddRating(Review review)
    {
        if (review == null)
            throw new ArgumentNullException(nameof(review), "Review cannot be null.");

        if (review.TargetType != ReviewTargetType.Restaurant || review.TargetId != Id)
            throw new InvalidReviewException("This review is not for this restaurant.");

        _reviews.Add(review);
    }

    public override string ToString()
    {
        return Id + " - " + Name + " (" + Address + ")";
    }
}