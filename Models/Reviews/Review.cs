using FoodDeliveryPlatform.Exceptions;

namespace FoodDeliveryPlatform.Models.Reviews;

public class Review
{
    private static int _nextId;
    private int _id;
    private int _customerId;
    private int _targetId;
    private ReviewTargetType _targetType;
    private int _orderId;
    private int _score;
    private string _comment;
    private DateTime _createdAt;

    public int Id { get => _id; }
    public int CustomerId { get => _customerId; }
    public int TargetId { get => _targetId; }
    public ReviewTargetType TargetType { get => _targetType; }
    public int OrderId { get => _orderId; }
    public string Comment { get => _comment; }
    public DateTime CreatedAt { get => _createdAt; }
    public int Score
    {
        get => _score;
        private set
        {
            if (value < 1 || value > 5)
                throw new InvalidRatingException("Score must be between 1 and 5.");
            _score = value;
        }
    }

    public Review(int customerId, int targetId, ReviewTargetType targetType, int orderId, int score, string comment = "")
    {
        EnsurePositive(customerId, "Customer id");
        EnsurePositive(targetId, "Target id");
        EnsurePositive(orderId, "Order id");
        Score = score;
        _id = ++_nextId;
        _customerId = customerId;
        _targetId = targetId;
        _targetType = targetType;
        _orderId = orderId;
        _comment = comment ?? "";
        _createdAt = DateTime.UtcNow;
    }

    private static void EnsurePositive(int value, string name)
    {
        if (value <= 0)
            throw new InvalidRatingException($"{name} must be a positive number.");
    }

    public override string ToString()
    {
        return $"Review #{Id} | Customer {CustomerId} -> {TargetType} {TargetId} | Score: {Score}/5 | {CreatedAt:yyyy-MM-dd}";
    }
}