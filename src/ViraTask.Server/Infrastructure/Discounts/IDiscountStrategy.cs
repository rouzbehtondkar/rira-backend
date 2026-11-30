namespace ViraTask.Server.Infrastructure.Discounts;

// هر روش تخفیف باید این قرارداد مشترک را اجرا کند.
public interface IDiscountStrategy
{
    decimal CalculateDiscount(decimal orderAmount);
}
