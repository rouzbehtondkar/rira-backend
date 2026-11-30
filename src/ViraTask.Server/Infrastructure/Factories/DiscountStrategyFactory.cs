// این دستور، قرارداد و پیاده‌سازی‌های روش‌های تخفیف را در دسترس قرار می‌دهد.
using ViraTask.Server.Infrastructure.Discounts;

// این فضای نام، ابزار ساخت روش‌های تخفیف را در خود نگه می‌دارد.
namespace ViraTask.Server.Infrastructure.Factories;

// این کارخانه، بر اساس نوع درخواستی، نمونه مناسب روش تخفیف را می‌سازد.
public static class DiscountStrategyFactory
{
    // این تابع نوع تخفیف را دریافت می‌کند و نمونه سازگار با قرارداد تخفیف را برمی‌گرداند.
    public static IDiscountStrategy Create(DiscountKind discountKind)
    {
        // بر اساس انتخاب فراخواننده، کلاس مناسب را می‌سازیم.
        return discountKind switch
        {
            // برای مشتری ویژه، روش تخفیف بیست درصدی ساخته می‌شود.
            DiscountKind.Vip => new VipDiscountStrategy(),

            // برای تخفیف مناسبتی، روش پانزده درصدی ساخته می‌شود.
            DiscountKind.Seasonal => new SeasonalDiscountStrategy(),

            // برای خرید عمده، روش ده درصدی ساخته می‌شود.
            DiscountKind.Bulk => new BulkDiscountStrategy(),

            // اگر نوع ناشناخته‌ای ارسال شود، به جای ساخت شیء نامعتبر خطا می‌دهیم.
            _ => throw new ArgumentOutOfRangeException(
                nameof(discountKind),
                discountKind,
                "نوع تخفیف پشتیبانی نمی‌شود.")
        };
    }
}
