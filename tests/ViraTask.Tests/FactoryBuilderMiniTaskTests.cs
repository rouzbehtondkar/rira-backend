// این دستور، ابزارهای ساخت سفارش مرحله‌ای را برای آزمایش در دسترس قرار می‌دهد.
using ViraTask.Server.Infrastructure.Builders;

// این دستور، کارخانه ساخت روش‌های تخفیف را در دسترس قرار می‌دهد.
using ViraTask.Server.Infrastructure.Factories;

// این دستور، سرویس و قرارداد روش‌های تخفیف را در دسترس قرار می‌دهد.
using ViraTask.Server.Infrastructure.Discounts;

// این دستور، ویژگی‌ها و ابزارهای سنجش نتیجه آزمایش را فراهم می‌کند.
using Xunit;

// این فضای نام، آزمایش‌های پروژه را در مجموعه اصلی آزمایش‌ها قرار می‌دهد.
namespace ViraTask.Tests;

// این کلاس، رفتار کارخانه و سازنده مرحله‌ای را بررسی می‌کند.
public sealed class FactoryBuilderMiniTaskTests
{
    // این آزمایش بررسی می‌کند که کارخانه برای انتخاب مشتری ویژه، روش درست را بسازد.
    [Fact]
    public void Factory_CreatesVipDiscountStrategy()
    {
        // از کارخانه می‌خواهیم روش تخفیف مشتری ویژه را بسازد.
        var strategy = DiscountStrategyFactory.Create(DiscountKind.Vip);

        // روش ساخته‌شده را به سرویس سفارش تحویل می‌دهیم.
        var service = new OrderService(strategy);

        // تخفیف بیست درصدی باید مبلغ نهایی را به هشتصد هزار برساند.
        Assert.Equal(800_000m, service.CalculateFinalPrice(1_000_000m));
    }

    // این آزمایش بررسی می‌کند که کارخانه روش مناسبتی را درست می‌سازد.
    [Fact]
    public void Factory_CreatesSeasonalDiscountStrategy()
    {
        // روش تخفیف مناسبتی را از کارخانه درخواست می‌کنیم.
        var strategy = DiscountStrategyFactory.Create(DiscountKind.Seasonal);

        // سرویس را با روش ساخته‌شده ایجاد می‌کنیم.
        var service = new OrderService(strategy);

        // تخفیف پانزده درصدی باید مبلغ نهایی را به هشتصد و پنجاه هزار برساند.
        Assert.Equal(850_000m, service.CalculateFinalPrice(1_000_000m));
    }

    // این آزمایش بررسی می‌کند که کارخانه نوع تخفیف ناشناخته را رد کند.
    [Fact]
    public void Factory_RejectsUnknownDiscountKind()
    {
        // مقدار عددی خارج از گزینه‌های تعریف‌شده را به کارخانه می‌دهیم و انتظار خطا داریم.
        Assert.Throws<ArgumentOutOfRangeException>(
            () => DiscountStrategyFactory.Create((DiscountKind)999));
    }

    // این آزمایش بررسی می‌کند که سازنده مرحله‌ای یک سفارش چندقلمی را درست بسازد.
    [Fact]
    public void Builder_CreatesOrderWithMultipleItemsAndOptionalDetails()
    {
        // سفارش را با تعیین مشتری، افزودن دو کالا و تنظیم اطلاعات اختیاری مرحله‌به‌مرحله می‌سازیم.
        var order = new MiniOrderBuilder()
            .ForCustomer("روزبه")
            .AddItem("صفحه‌کلید", 1, 2_000_000m)
            .AddItem("ماوس", 2, 500_000m)
            .WithShippingAddress("تهران، خیابان نمونه")
            .WithNote("ارسال در ساعات اداری")
            .Build();

        // نام مشتری باید همان مقداری باشد که هنگام ساخت تعیین کردیم.
        Assert.Equal("روزبه", order.CustomerName);

        // دو قلم کالا باید در سفارش نهایی وجود داشته باشد.
        Assert.Equal(2, order.Items.Count);

        // مبلغ کل باید از جمع دو میلیون و یک میلیون به دست آید.
        Assert.Equal(3_000_000m, order.TotalAmount);

        // نشانی و توضیح اختیاری نیز باید حفظ شده باشند.
        Assert.Equal("تهران، خیابان نمونه", order.ShippingAddress);
        Assert.Equal("ارسال در ساعات اداری", order.Note);
    }

    // این آزمایش بررسی می‌کند که بدون تعیین نام مشتری، سفارش ساخته نمی‌شود.
    [Fact]
    public void Builder_RequiresCustomerName()
    {
        // یک کالا اضافه می‌کنیم، اما نام مشتری را تعیین نمی‌کنیم.
        var builder = new MiniOrderBuilder()
            .AddItem("صفحه‌کلید", 1, 2_000_000m);

        // هنگام ساخت سفارش باید خطای وضعیت نامعتبر رخ دهد.
        Assert.Throws<InvalidOperationException>(() => builder.Build());
    }

    // این آزمایش بررسی می‌کند که سفارش بدون کالا قابل ساخت نباشد.
    [Fact]
    public void Builder_RequiresAtLeastOneItem()
    {
        // نام مشتری را تعیین می‌کنیم، اما هیچ کالایی اضافه نمی‌کنیم.
        var builder = new MiniOrderBuilder()
            .ForCustomer("روزبه");

        // ساخت سفارش خالی باید با خطا متوقف شود.
        Assert.Throws<InvalidOperationException>(() => builder.Build());
    }

    // این آزمایش بررسی می‌کند که تعداد نامعتبر کالا پذیرفته نشود.
    [Fact]
    public void Builder_RejectsNonPositiveQuantity()
    {
        // تعداد صفر برای یک قلم کالا معتبر نیست و باید بلافاصله رد شود.
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new MiniOrderBuilder()
                .ForCustomer("روزبه")
                .AddItem("ماوس", 0, 500_000m));
    }
}
