using System.Text.Json.Serialization;
using FoodDeliveryPlatform.Exceptions;
using FoodDeliveryPlatform.Interfaces;
using FoodDeliveryPlatform.Models.Delivery;
using FoodDeliveryPlatform.Models.Reviews;

namespace FoodDeliveryPlatform.Models.Users;

public class Driver : User, IRateable
{
    private Location _location;
    private bool _isAvailable;
    private int? _currentOrderId;
    private readonly List<Review> _reviews = new List<Review>();

    public Location Location { get => _location; }
    public bool IsAvailable { get => _isAvailable; }
    public int? CurrentOrderId { get => _currentOrderId; }

    [JsonIgnore]
    public double Average => _reviews.Count == 0 ? 0 : _reviews.Average(r => r.Score);

    [JsonIgnore]
    public int RatingsCount => _reviews.Count;

    public Driver(int id, string name, string phone, Location location, bool isAvailable = true, int? currentOrderId = null)
        : base(id, name, phone)
    {
        if (currentOrderId != null && isAvailable)
            throw new ArgumentException("A driver with an active order cannot be available.");

        _location = location ?? throw new ArgumentNullException(nameof(location), "Driver location cannot be null.");
        _isAvailable = isAvailable;
        _currentOrderId = currentOrderId;
    }

    public void UpdateLocation(Location newLocation)
    {
        _location = newLocation ?? throw new ArgumentNullException(nameof(newLocation), "Driver location cannot be null.");
    }

    public bool PickUpOrder(int orderId)
    {
        if (!_isAvailable)
        {
            return false;
        }

        _currentOrderId = orderId;
        _isAvailable = false;
        return true;
    }

    public void CompleteDelivery()
    {
        _currentOrderId = null;
        _isAvailable = true;
    }

    public void MarkAsBusy()
    {
        _isAvailable = false;
    }

    public void MarkAsAvailable()
    {
        if (_currentOrderId != null)
            throw new InvalidOrderStatusException("This driver still has an active order.");

        _isAvailable = true;
    }

    public void AddRating(Review review)
    {
        if (review == null)
            throw new ArgumentNullException(nameof(review), "Review cannot be null.");

        if (review.TargetType != ReviewTargetType.Driver || review.TargetId != Id)
            throw new InvalidReviewException("This review is not for this driver.");

        _reviews.Add(review);
    }
}