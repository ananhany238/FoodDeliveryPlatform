namespace FoodDeliveryPlatform.Models.Users;

public class PremiumCustomer : Customer
{
    private decimal _discountPercent;

    public decimal DiscountPercent
    {
        get => _discountPercent;
        private set
        {
            if (value <= 0 || value > 100)
                throw new ArgumentException("Discount must be between 0 and 100.", nameof(DiscountPercent));
            _discountPercent = value;
        }
    }

    public PremiumCustomer(int id, string name, string phone, string address, decimal discountPercent)
        : base(id, name, phone, address)
    {
        DiscountPercent = discountPercent;
    }

    public override decimal ApplyDeliveryDiscount(decimal deliveryFee)
    {
        return Math.Round(deliveryFee * (100m - _discountPercent) / 100m, 2);
    }
}