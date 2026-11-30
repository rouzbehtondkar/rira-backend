using Microsoft.Extensions.Caching.Memory;
using ViraTask.Contracts.Employee.V1;

namespace ViraTask.Server.Infrastructure;

// این کلاس مثل انباردارِ قفسه‌ی دم‌دست فروشنده است.
// اگر اطلاعات کارمند در قفسه باشد، سریع تحویل می‌دهد؛ اگر نباشد، سرویس اصلی از پایگاه داده می‌خواند.
public sealed class MemoryEmployeeCache(
    // این انبارِ موقت را برای نگهداری و پیدا کردن اطلاعات به کلاس می‌دهیم.
    IMemoryCache memoryCache,
    // این ابزار برای ثبت اتفاق‌ها و خطاهای انبار استفاده می‌شود.
    ILogger<MemoryEmployeeCache> logger) : IEmployeeCache
{
    // اطلاعات هر کارمند حداکثر پنج دقیقه در قفسه می‌ماند.
    private static readonly TimeSpan CacheLifetime = TimeSpan.FromMinutes(5);

    // فروشنده می‌پرسد: «اطلاعات این کارمند در قفسه هست؟»
    public Task<Employee?> GetAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        // اگر درخواست لغو شده باشد، ادامه‌ی کار را متوقف می‌کنیم.
        cancellationToken.ThrowIfCancellationRequested();

        // با شماره‌ی قفسه‌ی کارمند دنبال اطلاعاتش می‌گردیم.
        if (memoryCache.TryGetValue(GetKey(employeeId), out Employee? employee))
        {
            // به دفتر اتفاق‌ها می‌گوییم که اطلاعات در قفسه پیدا شد.
            logger.LogInformation(
                "Memory cache HIT for employee {EmployeeId}.",
                employeeId);

            // یک کپی تحویل می‌دهیم تا نسخه‌ی داخل قفسه ناخواسته تغییر نکند.
            return Task.FromResult(employee?.Clone());
        }

        // به دفتر اتفاق‌ها می‌گوییم که اطلاعات در قفسه نبود.
        logger.LogInformation(
            "Memory cache MISS for employee {EmployeeId}.",
            employeeId);

        // با برگرداندن مقدار خالی، به سرویس اصلی می‌گوییم از پایگاه داده بخواند.
        return Task.FromResult<Employee?>(null);
    }

    // وقتی اطلاعات از پایگاه داده پیدا شد، یک کپی از آن را در قفسه می‌گذاریم.
    public Task SetAsync(Employee employee, CancellationToken cancellationToken)
    {
        // اگر درخواست لغو شده باشد، چیزی در قفسه نمی‌گذاریم.
        cancellationToken.ThrowIfCancellationRequested();

        // شماره‌ی کارمند را از شناسه‌ی متنی او به شناسه‌ی قابل استفاده تبدیل می‌کنیم.
        var employeeId = Guid.Parse(employee.Id);

        // اطلاعات کارمند را با شماره‌ی قفسه‌ی مخصوص خودش نگهداری می‌کنیم.
        memoryCache.Set(
            GetKey(employeeId),
            employee.Clone(),
            new MemoryCacheEntryOptions
            {
                // پس از پنج دقیقه این اطلاعات خودبه‌خود از قفسه منقضی می‌شود.
                AbsoluteExpirationRelativeToNow = CacheLifetime
            });

        // ثبت می‌کنیم که اطلاعات کارمند در انبار موقت قرار گرفت.
        logger.LogInformation(
            "Employee {EmployeeId} stored in memory cache for {CacheLifetime}.",
            employeeId,
            CacheLifetime);

        // می‌گوییم این کار پایان یافته و نتیجه‌ی دیگری برای انتظار ندارد.
        return Task.CompletedTask;
    }

    // اگر کارمند تغییر کرد یا حذف شد، نسخه‌ی قبلی را از قفسه برمی‌داریم.
    public Task RemoveAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        // اگر درخواست لغو شده باشد، حذف را ادامه نمی‌دهیم.
        cancellationToken.ThrowIfCancellationRequested();

        // اطلاعات مربوط به این کارمند را از انبار موقت پاک می‌کنیم.
        memoryCache.Remove(GetKey(employeeId));

        // ثبت می‌کنیم که اطلاعات قبلی از قفسه برداشته شد.
        logger.LogInformation(
            "Memory cache invalidated for employee {EmployeeId}.",
            employeeId);

        // می‌گوییم کار حذف پایان یافته است.
        return Task.CompletedTask;
    }

    // برای هر کارمند شماره‌ی قفسه‌ی یکتا می‌سازیم تا اطلاعات افراد قاطی نشود.
    private static string GetKey(Guid employeeId) => $"employee:{employeeId:N}";
}
