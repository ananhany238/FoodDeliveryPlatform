namespace FoodDeliveryPlatform.Models.Promotions;

public class PercentagePromo : PromoCode 
{
    public decimal Percentage { get; private set; }

    public PercentagePromo(string code,DateTime expiryDate,decimal minimumOrderAmount,decimal percentage)
    : base(code, expiryDate, minimumOrderAmount)
    {
        if (percentage <= 0 || percentage > 100)
            throw new ArgumentException(
                "Percentage must be between 0 and 100.");

        Percentage = percentage;
    }

    public override decimal CalculateDiscount(decimal orderAmount)
    {
        if (orderAmount < MinimumOrderAmount)
            throw new ArgumentException(
                "Order amount is less than the minimum required amount.");

        return orderAmount * Percentage / 100;
    }

}
