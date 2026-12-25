using FoodDeliveryPlatform.Exceptions;
using FoodDeliveryPlatform.Models.Promotions;
using FoodDeliveryPlatform.Models.Orders;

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

    public List<PromoCode> GetAllPromoCodes()
    {
        return new List<PromoCode>(_promoCodes);
    }

    public void LoadPromoCodes(List<PromoCode> loaded)
    {
        if (loaded == null)
            throw new ArgumentNullException(nameof(loaded));

        _promoCodes.Clear();
        _promoCodes.AddRange(loaded);
    }

    public void ApplyPromoCode(Order order, string code)
    {
        if (order == null)
            throw new ArgumentNullException(nameof(order));

        PromoCode promo = GetPromoCode(code);

        if (!promo.IsValid(order.TotalPrice))
            throw new InvalidPromoCodeException("Promo code is expired or inactive.");

        if (order.TotalPrice < promo.MinimumOrderAmount)
            throw new InvalidPromoCodeException("Order amount is less than the minimum required amount.");

        decimal discount;

        if (promo is FreeDeliveryPromo)
        {
            discount = promo.CalculateDiscount(order.DeliveryFee);
        }
        else
        {
            discount = promo.CalculateDiscount(order.TotalPrice);
        }

        order.ApplyPromoCode(promo, discount);
    }
}