using FoodDeliveryPlatform.Models.Reviews;

namespace FoodDeliveryPlatform.Interfaces;

public interface IRateable
{
    double Average { get; }
    int Id { get; }
    int RatingsCount { get; }

    void AddRating(Review review);

}
