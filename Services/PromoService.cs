namespace FoodDeliveryPlatform.Services;

public class PromoService 
{
    private List<PromoCode> _promoCodes = new List<PromoCode>();
    public void AddPromoCode(PromoCode promo)
    {
        if (promo == null)
            throw new ArgumentNullException(nameof(promo));

        foreach (PromoCode existingPromo in _promoCodes)
        {
            if (existingPromo.Code.Equals(
                promo.Code, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidPromoCodeException(
                    "This promo code already exists.");
            }
        }

        _promoCodes.Add(promo);
    }

    public PromoCode GetPromoCode(string code)
    {
        foreach (PromoCode promo in _promoCodes)
        {
            if (promo.Code.Equals(
                code, StringComparison.OrdinalIgnoreCase))
            {
                return promo;
            }
        }

        throw new InvalidPromoCodeException(
            "Promo code does not exist.");
    }

    public decimal CalculateDiscount(string code,decimal orderAmount,decimal deliveryFee)
    {
        if (orderAmount < 0 || deliveryFee < 0)
            throw new ArgumentException("Invalid amount.");

        PromoCode promo = GetPromoCode(code);

        if (!promo.IsValid())
            throw new InvalidPromoCodeException(
                "Promo code is expired or inactive.");

        if (orderAmount < promo.MinimumOrderAmount)
            throw new InvalidPromoCodeException(
                "Order amount is less than the minimum required amount.");

        if (promo is FreeDeliveryPromo)
            return promo.CalculateDiscount(deliveryFee);

        return promo.CalculateDiscount(orderAmount);
    }

    public decimal CalculateFinalPrice(string code,decimal orderAmount,decimal deliveryFee)
    {
        decimal discount = CalculateDiscount(code, orderAmount, deliveryFee);

        return orderAmount + deliveryFee - discount;
    }

}
