using System.Text.Json.Serialization;

namespace FoodDeliveryPlatform.Models.Promotions;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
[JsonDerivedType(typeof(PercentagePromo), "percentage")]
[JsonDerivedType(typeof(FixedPromo), "fixed")]
[JsonDerivedType(typeof(FreeDeliveryPromo), "freedelivery")]
public abstract class PromoCode
{
    public string Code { get; private set; }
    public DateTime ExpiryDate { get; private set; }

    [JsonInclude]
    public bool IsActive { get; private set; }

    public decimal MinimumOrderAmount { get; private set; }

    protected PromoCode(string code, DateTime expiryDate, decimal minimumOrderAmount)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Invalid promo code.");

        if (minimumOrderAmount < 0)
            throw new ArgumentException("Invalid minimum order amount.");

        Code = code;
        ExpiryDate = expiryDate;
        MinimumOrderAmount = minimumOrderAmount;
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public bool IsValid(decimal orderAmount)
    {
        return IsActive &&
               DateTime.Now <= ExpiryDate &&
               orderAmount >= MinimumOrderAmount;
    }

    public override string ToString()
    {
        return $"{Code} ({GetType().Name}), minimum {MinimumOrderAmount:0.00}, expires {ExpiryDate:yyyy-MM-dd}";
    }

    public abstract decimal CalculateDiscount(decimal orderAmount);
}