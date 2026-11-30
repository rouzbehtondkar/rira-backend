namespace ViraTask.Server.Infrastructure.Discounts;

// این سرویس فقط قرارداد مشترک را می‌شناسد.
// بنابراین به Vip یا Seasonal یا Bulk وابسته نیست.
public sealed class OrderService
{
    // این متغیر هر کدام از روش‌های تخفیف را می‌تواند نگه دارد.
    private readonly IDiscountStrategy _discountStrategy;

    // روش تخفیف از بیرون به سرویس تحویل داده می‌شود.
    // به این کار تزریق وابستگی از طریق سازنده می‌گوییم.
    public OrderService(IDiscountStrategy discountStrategy)
    {
        // جلوگیری از ساخته شدن سرویس بدون روش تخفیف معتبر
        ArgumentNullException.ThrowIfNull(discountStrategy);

        _discountStrategy = discountStrategy;
    }

    public decimal CalculateDiscount(decimal orderAmount)
    {
        // مبلغ سفارش منفی معنی ندارد.
        if (orderAmount < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(orderAmount),
                "مبلغ سفارش نمی‌تواند منفی باشد.");
        }

        // نکته اصلی Strategy همین خط است:
        // سرویس نمی‌داند کدام کلاس اجرا می‌شود؛ فقط قرارداد را صدا می‌زند.
        // در زمان اجرا، پیاده‌سازی‌ای که به سازنده تحویل داده‌ایم اجرا می‌شود.
        var discount = _discountStrategy.CalculateDiscount(orderAmount);

        // کنترل می‌کنیم هیچ روش تخفیفی مبلغ نامعتبر برنگرداند.
        if (discount < 0 || discount > orderAmount)
        {
            throw new InvalidOperationException(
                "مبلغ تخفیف باید بین صفر و مبلغ سفارش باشد.");
        }

        return discount;
    }

    public decimal CalculateFinalPrice(decimal orderAmount)
    {
        // مبلغ نهایی = مبلغ سفارش - مبلغ تخفیف
        return orderAmount - CalculateDiscount(orderAmount);
    }
}
