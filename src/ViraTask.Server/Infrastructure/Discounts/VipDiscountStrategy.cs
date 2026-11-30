namespace ViraTask.Server.Infrastructure.Discounts;

// یک روش مشخص از قرارداد مشترک: تخفیف مشتری ویژه.
public sealed class VipDiscountStrategy : IDiscountStrategy
{
    public decimal CalculateDiscount(decimal orderAmount)
    {
        // پسوند m مشخص می‌کند عدد از نوع decimal است؛
        // برای محاسبات مالی از decimal استفاده می‌کنیم.
        return orderAmount * 0.20m;
    }
}
