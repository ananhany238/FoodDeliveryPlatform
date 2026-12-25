namespace FoodDeliveryPlatform.Models.Promotions;

public class FixedPromo : PromoCode 
{
    public decimal DiscountAmount { get; private set; }

    public FixedPromo(string code,DateTime expiryDate,decimal minimumOrderAmount,decimal discountAmount)
    : base(code, expiryDate, minimumOrderAmount)
    {
        if (discountAmount <= 0)
            throw new ArgumentException(
                "Discount amount must be greater than zero.");

        DiscountAmount = discountAmount;
    }

    public override decimal CalculateDiscount(decimal orderAmount)
    {
        if (orderAmount < MinimumOrderAmount)
            throw new ArgumentException(
                "Order amount is less than the minimum required amount.");

        if (DiscountAmount > orderAmount)
            return orderAmount;

        return DiscountAmount;
    }

}
