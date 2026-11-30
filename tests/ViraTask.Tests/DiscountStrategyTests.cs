// این دستور، کلاس‌ها و قراردادهای مربوط به محاسبه تخفیف را برای آزمایش در دسترس قرار می‌دهد.
using Xunit;
using ViraTask.Server.Infrastructure.Discounts;

// این فضای نام، کلاس آزمایش‌های پروژه را در مجموعه آزمایش‌ها قرار می‌دهد.
namespace ViraTask.Tests;

// این کلاس، رفتار روش‌های مختلف تخفیف و سرویس سفارش را بررسی می‌کند.
// هدف این است که مطمئن شویم روش‌ها مستقل‌اند و سرویس با هر روش سازگار کار می‌کند.
public sealed class DiscountStrategyTests
{
    // این ویژگی، یک آزمایش را با چند ورودی متفاوت اجرا می‌کند.
    // ورودی اول مبلغ سفارش و ورودی دوم مقدار تخفیف مورد انتظار است.
    [Theory]
    [InlineData(1_000_000, 200_000)]
    [InlineData(500_000, 100_000)]
    // این تابع بررسی می‌کند که روش مشتری ویژه، بیست درصد مبلغ را تخفیف می‌دهد.
    public void VipStrategy_CalculatesTwentyPercent(decimal amount, decimal expected)
    {
        // یک نمونه از روش تخفیف مشتری ویژه می‌سازیم.
        var strategy = new VipDiscountStrategy();

        // مقدار واقعی را با مقدار مورد انتظار مقایسه می‌کنیم.
        Assert.Equal(expected, strategy.CalculateDiscount(amount));
    }

    // این ویژگی مشخص می‌کند که تابع زیر یک آزمایش مستقل است.
    [Fact]
    // این تابع بررسی می‌کند که روش مناسبتی، پانزده درصد تخفیف می‌دهد.
    public void SeasonalStrategy_CalculatesFifteenPercent()
    {
        // یک نمونه از روش تخفیف مناسبتی می‌سازیم.
        var strategy = new SeasonalDiscountStrategy();

        // انتظار داریم از سفارش یک میلیون تومانی، صد و پنجاه هزار تومان کم شود.
        Assert.Equal(150_000m, strategy.CalculateDiscount(1_000_000m));
    }

    // این ویژگی، تابع زیر را به عنوان یک آزمایش مستقل اجرا می‌کند.
    [Fact]
    // این تابع بررسی می‌کند که روش خرید عمده، ده درصد تخفیف می‌دهد.
    public void BulkStrategy_CalculatesTenPercent()
    {
        // یک نمونه از روش تخفیف خرید عمده می‌سازیم.
        var strategy = new BulkDiscountStrategy();

        // انتظار داریم از سفارش یک میلیون تومانی، صد هزار تومان کم شود.
        Assert.Equal(100_000m, strategy.CalculateDiscount(1_000_000m));
    }

    // این ویژگی، تابع زیر را به عنوان یک آزمایش مستقل اجرا می‌کند.
    [Fact]
    // این تابع بررسی می‌کند که سرویس، روش تحویل‌گرفته‌شده را برای محاسبه مبلغ نهایی به کار می‌برد.
    public void OrderService_ReturnsFinalPriceUsingInjectedStrategy()
    {
        // روش تخفیف مشتری ویژه را هنگام ساخت سرویس به آن تحویل می‌دهیم.
        var service = new OrderService(new VipDiscountStrategy());

        // از یک میلیون تومان، دویست هزار تومان کم می‌شود؛ مبلغ نهایی هشتصد هزار تومان است.
        Assert.Equal(800_000m, service.CalculateFinalPrice(1_000_000m));
    }

    // این ویژگی، تابع زیر را به عنوان یک آزمایش مستقل اجرا می‌کند.
    [Fact]
    // این تابع بررسی می‌کند که با تعویض روش تخفیف، نیازی به تغییر سرویس سفارش نیست.
    public void OrderService_CanChangeStrategyWithoutChangingService()
    {
        // این بار روش تخفیف مناسبتی را به همان سرویس تحویل می‌دهیم.
        var service = new OrderService(new SeasonalDiscountStrategy());

        // از یک میلیون تومان، صد و پنجاه هزار تومان کم می‌شود؛ مبلغ نهایی هشتصد و پنجاه هزار تومان است.
        Assert.Equal(850_000m, service.CalculateFinalPrice(1_000_000m));
    }

    // این ویژگی، تابع زیر را به عنوان یک آزمایش مستقل اجرا می‌کند.
    [Fact]
    // این تابع بررسی می‌کند که سرویس، مبلغ سفارش منفی را نمی‌پذیرد.
    public void OrderService_RejectsNegativeOrderAmount()
    {
        // برای ساخت سرویس، یک روش معتبر تخفیف به آن تحویل می‌دهیم.
        var service = new OrderService(new VipDiscountStrategy());

        // انتظار داریم محاسبه سفارش منفی با خطای مخصوص ورودی نامعتبر متوقف شود.
        Assert.Throws<ArgumentOutOfRangeException>(
            () => service.CalculateFinalPrice(-1m));
    }

    // این ویژگی، تابع زیر را به عنوان یک آزمایش مستقل اجرا می‌کند.
    [Fact]
    // این تابع ثابت می‌کند که می‌توان روش تازه‌ای افزود، بی‌آنکه سرویس سفارش را تغییر دهیم.
    public void OrderService_CanUseNewStrategyWithoutModification()
    {
        // روش آزمایشی تازه‌ای با نرخ پنج درصد را به سرویس تحویل می‌دهیم.
        var service = new OrderService(new EmployeeDiscountStrategy());

        // از یک میلیون تومان، پنجاه هزار تومان کم می‌شود؛ مبلغ نهایی نهصد و پنجاه هزار تومان است.
        Assert.Equal(950_000m, service.CalculateFinalPrice(1_000_000m));
    }

    // این کلاس فقط برای همین آزمایش ساخته شده تا امکان افزودن روش تازه را نشان دهد.
    // این کلاس قرارداد مشترک را می‌پذیرد و لازم نیست سرویس سفارش از وجود آن اطلاع داشته باشد.
    private sealed class EmployeeDiscountStrategy : IDiscountStrategy
    {
        // این تابع مقدار تخفیف روش آزمایشی تازه را محاسبه می‌کند.
        public decimal CalculateDiscount(decimal orderAmount)
        {
            // عدد پنج صدم یعنی پنج درصد مبلغ سفارش.
            return orderAmount * 0.05m;
        }
    }
}
