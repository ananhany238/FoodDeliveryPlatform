using FoodDeliveryPlatform.Exceptions;
using FoodDeliveryPlatform.Interfaces;
using FoodDeliveryPlatform.Models.Orders;
using FoodDeliveryPlatform.Models.Reviews;

namespace FoodDeliveryPlatform.Services;

public class RatingService
{
    private readonly List<Review> _reviews = new List<Review>();
    private readonly OrderService _orderService;
    private readonly RestaurantService _restaurantService;
    private readonly DriverService _driverService;

    public RatingService(OrderService orderService, RestaurantService restaurantService, DriverService driverService)
    {
        _orderService = orderService;
        _restaurantService = restaurantService;
        _driverService = driverService;
    }

    public Review SubmitReview(int customerId, int orderId, ReviewTargetType targetType, int score, string comment = "")
    {
        Order order = _orderService.GetOrder(orderId);

        if (order.Customer.Id != customerId)
            throw new InvalidReviewException("Invalid order or customer.");

        if (order.Status != OrderStatus.Delivered)
            throw new InvalidReviewException("Only delivered orders can be reviewed.");

        int targetId;

        if (targetType == ReviewTargetType.Restaurant)
        {
            targetId = order.Restaurant.Id;
        }
        else
        {
            if (order.Driver == null)
                throw new InvalidReviewException("This order had no driver to review.");

            targetId = order.Driver.Id;
        }

        bool alreadyReviewed = _reviews.Any(r => r.OrderId == order.Id && r.TargetType == targetType && r.TargetId == targetId);
        if (alreadyReviewed)
            throw new InvalidReviewException("You have already reviewed this item.");

        IRateable? target = FindTarget(targetType, targetId);

        if (target == null)
            throw new InvalidReviewException("The restaurant or driver for this order was not found.");

        Review review = new Review(customerId, targetId, targetType, orderId, score, comment);
        target.AddRating(review);
        _reviews.Add(review);
        return review;
    }

    public void LoadReviews(List<Review> loaded)
    {
        if (loaded == null)
            throw new ArgumentNullException(nameof(loaded), "Review list cannot be null.");

        List<IRateable> targets = new List<IRateable>();

        foreach (Review review in loaded)
        {
            IRateable? target = FindTarget(review.TargetType, review.TargetId);

            if (target == null)
                throw new StorageException($"Review {review.Id} refers to a {review.TargetType} with id {review.TargetId} that does not exist.");

            targets.Add(target);
        }

        _reviews.Clear();
        _reviews.AddRange(loaded);

        for (int i = 0; i < loaded.Count; i++)
            targets[i].AddRating(loaded[i]);
    }

    public List<Review> GetReviewsFor(int targetId, ReviewTargetType targetType)
    {
        return _reviews.Where(r => r.TargetId == targetId && r.TargetType == targetType).ToList();
    }

    public List<Review> GetAllReviews()
    {
        return new List<Review>(_reviews);
    }

    private IRateable? FindTarget(ReviewTargetType targetType, int targetId)
    {
        if (targetType == ReviewTargetType.Restaurant)
            return _restaurantService.GetRestaurantById(targetId);

        try
        {
            return _driverService.GetDriver(targetId);
        }
        catch (DriverNotFoundException)
        {
            return null;
        }
    }
}