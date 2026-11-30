// این فضای نام، اجزای سازنده سفارش تمرینی را در کنار هم نگه می‌دارد.
namespace ViraTask.Server.Infrastructure.Builders;

// این نوع، یک قلم از سفارش را با نام کالا، تعداد و قیمت واحد نمایش می‌دهد.
public sealed record MiniOrderItem(
    string ProductName,
    int Quantity,
    decimal UnitPrice)
{
    // این ویژگی، مبلغ کل همین قلم سفارش را محاسبه می‌کند.
    public decimal TotalPrice => Quantity * UnitPrice;
}
