// این فضای نام، این کلاس را در مجموعه روش‌های محاسبه تخفیف قرار می‌دهد.
namespace ViraTask.Server.Infrastructure.Discounts;

// این کلاس، روش تخفیف مناسبتی را پیاده‌سازی می‌کند.
// این روش مستقل از روش مشتری ویژه است و نرخ مخصوص خودش را دارد.
// برای افزودن این روش، نیازی به تغییر سرویس محاسبه سفارش نیست.
public sealed class SeasonalDiscountStrategy : IDiscountStrategy
{
    // این تابع مبلغ سفارش را دریافت می‌کند و مقدار تخفیف مناسبتی را برمی‌گرداند.
    public decimal CalculateDiscount(decimal orderAmount)
    {
        // عدد پانزده صدم یعنی پانزده درصد مبلغ سفارش.
        // برای نمونه، تخفیف سفارش یک میلیون تومانی برابر صد و پنجاه هزار تومان است.
        return orderAmount * 0.15m;
    }
}
