// این دستور، مجموعه‌های فقط‌خواندنی را برای نگهداری اقلام سفارش در دسترس قرار می‌دهد.
using System.Collections.ObjectModel;

// این فضای نام، مدل سفارش تمرینی را در خود نگه می‌دارد.
namespace ViraTask.Server.Infrastructure.Builders;

// این کلاس، سفارش نهایی ساخته‌شده را نمایش می‌دهد.
public sealed class MiniOrder
{
    // این سازنده فقط از داخل همین مجموعه قابل فراخوانی است تا ساخت سفارش از مسیر سازنده مرحله‌ای انجام شود.
    internal MiniOrder(
        string customerName,
        IReadOnlyList<MiniOrderItem> items,
        string? shippingAddress,
        string? note)
    {
        // نام مشتری را در سفارش نهایی نگه می‌داریم.
        CustomerName = customerName;

        // یک نسخه مستقل و فقط‌خواندنی از اقلام می‌سازیم تا تغییر فهرست سازنده روی سفارش نهایی اثر نگذارد.
        Items = new ReadOnlyCollection<MiniOrderItem>(items.ToList());

        // نشانی ارسال اختیاری سفارش را نگه می‌داریم.
        ShippingAddress = shippingAddress;

        // توضیح اختیاری سفارش را نگه می‌داریم.
        Note = note;
    }

    // نام مشتری سفارش.
    public string CustomerName { get; }

    // اقلام ثبت‌شده در سفارش.
    public IReadOnlyList<MiniOrderItem> Items { get; }

    // نشانی ارسال که ممکن است وارد نشده باشد.
    public string? ShippingAddress { get; }

    // توضیح تکمیلی که ممکن است وارد نشده باشد.
    public string? Note { get; }

    // مبلغ کل سفارش از جمع مبلغ تمام اقلام به دست می‌آید.
    public decimal TotalAmount => Items.Sum(item => item.TotalPrice);
}
