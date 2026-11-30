// این فضای نام، سازنده مرحله‌ای سفارش تمرینی را در خود نگه می‌دارد.
namespace ViraTask.Server.Infrastructure.Builders;

// این کلاس، ساخت سفارش را به چند گام روشن و قابل‌خواندن تقسیم می‌کند.
public sealed class MiniOrderBuilder
{
    // نام مشتری تا زمان ساخته شدن سفارش در این متغیر نگهداری می‌شود.
    private string? _customerName;

    // اقلامی که به سفارش اضافه می‌شوند در این فهرست جمع‌آوری می‌شوند.
    private readonly List<MiniOrderItem> _items = [];

    // نشانی ارسال یک مقدار اختیاری است.
    private string? _shippingAddress;

    // توضیح سفارش نیز یک مقدار اختیاری است.
    private string? _note;

    // این تابع نام مشتری را تنظیم می‌کند و خود سازنده را برمی‌گرداند تا زنجیره فراخوانی ادامه پیدا کند.
    public MiniOrderBuilder ForCustomer(string customerName)
    {
        // نام خالی یا فقط شامل فاصله پذیرفته نمی‌شود.
        if (string.IsNullOrWhiteSpace(customerName))
        {
            // نام ویژگی نامعتبر را همراه با توضیح خطا اعلام می‌کنیم.
            throw new ArgumentException("نام مشتری الزامی است.", nameof(customerName));
        }

        // نام معتبر مشتری را نگه می‌داریم.
        _customerName = customerName.Trim();

        // بازگرداندن خود سازنده امکان فراخوانی مرحله بعد را فراهم می‌کند.
        return this;
    }

    // این تابع یک قلم کالا را به سفارش اضافه می‌کند.
    public MiniOrderBuilder AddItem(string productName, int quantity, decimal unitPrice)
    {
        // نام کالا باید مقدار معناداری داشته باشد.
        if (string.IsNullOrWhiteSpace(productName))
        {
            // اگر نام کالا معتبر نباشد، ادامه ساخت این قلم ممکن نیست.
            throw new ArgumentException("نام کالا الزامی است.", nameof(productName));
        }

        // تعداد کالا باید دست‌کم یک عدد باشد.
        if (quantity <= 0)
        {
            // تعداد صفر یا منفی را نمی‌پذیریم.
            throw new ArgumentOutOfRangeException(nameof(quantity), "تعداد کالا باید بیشتر از صفر باشد.");
        }

        // قیمت واحد نمی‌تواند منفی باشد.
        if (unitPrice < 0)
        {
            // قیمت منفی را به عنوان ورودی نامعتبر رد می‌کنیم.
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "قیمت کالا نمی‌تواند منفی باشد.");
        }

        // پس از اعتبارسنجی، قلم جدید را به فهرست سفارش اضافه می‌کنیم.
        _items.Add(new MiniOrderItem(productName.Trim(), quantity, unitPrice));

        // خود سازنده را برمی‌گردانیم تا بتوان قلم دیگری نیز اضافه کرد.
        return this;
    }

    // این تابع نشانی ارسال را تنظیم می‌کند؛ وارد کردن آن اجباری نیست.
    public MiniOrderBuilder WithShippingAddress(string? shippingAddress)
    {
        // اگر نشانی وارد شده باشد، فاصله‌های ابتدا و انتهای آن حذف می‌شوند.
        _shippingAddress = string.IsNullOrWhiteSpace(shippingAddress)
            ? null
            : shippingAddress.Trim();

        // امکان ادامه زنجیره ساخت را فراهم می‌کنیم.
        return this;
    }

    // این تابع توضیح اختیاری سفارش را تنظیم می‌کند.
    public MiniOrderBuilder WithNote(string? note)
    {
        // توضیح خالی را به صورت مقدار تهی نگه می‌داریم.
        _note = string.IsNullOrWhiteSpace(note)
            ? null
            : note.Trim();

        // خود سازنده را برمی‌گردانیم تا زنجیره فراخوانی ادامه یابد.
        return this;
    }

    // این تابع پس از تکمیل گام‌ها، سفارش نهایی را می‌سازد.
    public MiniOrder Build()
    {
        // بدون نام مشتری امکان ثبت سفارش وجود ندارد.
        if (string.IsNullOrWhiteSpace(_customerName))
        {
            // خطا مشخص می‌کند کدام بخش ضروری تنظیم نشده است.
            throw new InvalidOperationException("ابتدا باید نام مشتری را مشخص کنید.");
        }

        // سفارش باید دست‌کم یک قلم کالا داشته باشد.
        if (_items.Count == 0)
        {
            // ساخت سفارش خالی را متوقف می‌کنیم.
            throw new InvalidOperationException("سفارش باید دست‌کم یک قلم کالا داشته باشد.");
        }

        // یک نمونه نهایی با نسخه‌ای مستقل از فهرست اقلام می‌سازیم.
        return new MiniOrder(
            _customerName,
            _items,
            _shippingAddress,
            _note);
    }
}
