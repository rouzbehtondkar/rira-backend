namespace ViraTask.Server.Infrastructure.Discounts;

// این سرویس فقط قرارداد تخفیف را می‌شناسد؛ نه کلاس‌های تخفیف را.
public sealed class OrderService
{
    private readonly IDiscountStrategy _discountStrategy;

    public OrderService(IDiscountStrategy discountStrategy)
    {
        ArgumentNullException.ThrowIfNull(discountStrategy);
        _discountStrategy = discountStrategy;
    }

    public decimal CalculateDiscount(decimal orderAmount)
    {
        if (orderAmount < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(orderAmount),
                "مبلغ سفارش نمی‌تواند منفی باشد.");
        }

        var discount = _discountStrategy.CalculateDiscount(orderAmount);

        if (discount < 0 || discount > orderAmount)
        {
            throw new InvalidOperationException(
                "مبلغ تخفیف باید بین صفر و مبلغ سفارش باشد.");
        }

        return discount;
    }

    public decimal CalculateFinalPrice(decimal orderAmount)
    {
        return orderAmount - CalculateDiscount(orderAmount);
    }
}
