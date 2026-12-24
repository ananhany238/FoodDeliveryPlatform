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

        if (order == null || order.CustomerId != customerId)
            throw new InvalidReviewException("Invalid order or customer.");

        if (order.Status != OrderStatus.Delivered)
            throw new InvalidReviewException("Only delivered orders can be reviewed.");

        int targetId = targetType == ReviewTargetType.Restaurant ? order.RestaurantId : order.DriverId;

        bool alreadyReviewed = _reviews.Any(r => r.OrderId == order.Id && r.TargetType == targetType && r.TargetId == targetId);
        if (alreadyReviewed)
            throw new InvalidReviewException("You have already reviewed this item.");

        IRateable target = targetType == ReviewTargetType.Restaurant
            ? (IRateable)_restaurantService.GetRestaurant(targetId)
            : (IRateable)_driverService.GetDriver(targetId);

        if (target == null)
            throw new InvalidReviewException("The restaurant or driver for this order was not found.");

        Review review = new Review(customerId, targetId, targetType, orderId, score, comment);
        target.AddRating(review);
        _reviews.Add(review);
        return review;
    }

    public List<Review> GetReviewsFor(int targetId, ReviewTargetType targetType)
    {
        return _reviews.Where(r => r.TargetId == targetId && r.TargetType == targetType).ToList();
    }

    public List<Review> GetAllReviews()
    {
        return new List<Review>(_reviews);
    }
}