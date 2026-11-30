namespace ViraTask.Server.Infrastructure.Discounts;

// این قرارداد می‌گوید هر روش تخفیف باید یک کار مشترک انجام دهد:
// دریافت مبلغ سفارش و برگرداندن مبلغ تخفیف.
// خود این رابط نمی‌داند تخفیف چند درصد است؛ این تصمیم با کلاس‌های پیاده‌ساز است.
public interface IDiscountStrategy
{
    // ورودی: مبلغ کل سفارش
    // خروجی: مبلغی که باید از سفارش کم شود
    decimal CalculateDiscount(decimal orderAmount);
}
