// این فضای نام، این کلاس را در مجموعه روش‌های محاسبه تخفیف قرار می‌دهد.
namespace ViraTask.Server.Infrastructure.Discounts;

// این کلاس، روش تخفیف خرید عمده را پیاده‌سازی می‌کند.
// این روش نیز همان قرارداد مشترک را رعایت می‌کند، اما نرخ متفاوتی دارد.
public sealed class BulkDiscountStrategy : IDiscountStrategy
{
    // این تابع مبلغ سفارش را دریافت می‌کند و مقدار تخفیف خرید عمده را برمی‌گرداند.
    public decimal CalculateDiscount(decimal orderAmount)
    {
        // عدد ده صدم یعنی ده درصد مبلغ سفارش.
        // برای نمونه، تخفیف سفارش یک میلیون تومانی برابر صد هزار تومان است.
        return orderAmount * 0.10m;
    }
}
