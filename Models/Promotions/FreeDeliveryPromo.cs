namespace FoodDeliveryPlatform.Models.Promotions;

public class FreeDeliveryPromo : PromoCode 
{
    public FreeDeliveryPromo(string code,DateTime expiryDate,decimal minimumOrderAmount)
    : base(code, expiryDate, minimumOrderAmount)
    {
    }

    public override decimal CalculateDiscount(decimal deliveryFee)
    {
        if (deliveryFee < 0)
            throw new ArgumentException(
                "Delivery fee cannot be negative.");

        return deliveryFee;
    }

}
