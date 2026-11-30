// برای نگهداری اطلاعات کارکنان، سه کار اصلی را یک‌جا تعریف می‌کنیم.
using System.Text.Json;
// ابزار لازم برای نگهداری داده‌ها در انبار مشترک را وارد می‌کنیم.
using Microsoft.Extensions.Caching.Distributed;
// شکل اطلاعات کارمند را از قراردادهای پروژه می‌گیریم.
using ViraTask.Contracts.Employee.V1;

// این بخش مشخص می‌کند کد در کدام فضای پروژه قرار دارد.
namespace ViraTask.Server.Infrastructure;

// این قرارداد می‌گوید هر انبار اطلاعات کارمند باید چه کارهایی بلد باشد.
public interface IEmployeeCache
{
    // کارمند را با شماره‌اش از انبار پیدا می‌کند؛ اگر نبود، پاسخ خالی می‌دهد.
    Task<Employee?> GetAsync(Guid employeeId, CancellationToken cancellationToken);
    // اطلاعات کارمند را در انبار می‌گذارد.
    Task SetAsync(Employee employee, CancellationToken cancellationToken);
    // اطلاعات کارمند را از انبار پاک می‌کند تا نسخه کهنه باقی نماند.
    Task RemoveAsync(Guid employeeId, CancellationToken cancellationToken);
}

// این انباردار، اطلاعات را در انبار مشترک ردیس نگهداری می‌کند.
public sealed class RedisEmployeeCache(
    // این وسیله راه ارتباط با انبار مشترک را در اختیار انباردار می‌گذارد.
    IDistributedCache distributedCache,
    // این وسیله اجازه می‌دهد اتفاق‌های مهم ثبت شوند.
    ILogger<RedisEmployeeCache> logger) : IEmployeeCache
{
    // هر بسته اطلاعاتی حداکثر پنج دقیقه در انبار می‌ماند.
    private static readonly TimeSpan CacheLifetime = TimeSpan.FromMinutes(5);

    // وقتی کسی کارمندی را می‌خواهد، انباردار ابتدا انبار مشترک را می‌گردد.
    public async Task<Employee?> GetAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        // اگر انبار هنگام جست‌وجو دچار مشکل شد، راه برگشت را امتحان می‌کنیم.
        try
        {
            // با شماره کارمند، نوشته‌ای را که قبلاً در انبار گذاشته‌ایم می‌خوانیم.
            var cachedJson = await distributedCache.GetStringAsync(
                // این شماره نشانی قفسه مخصوص همین کارمند است.
                GetKey(employeeId),
                // اگر درخواست لغو شد، جست‌وجو هم باید متوقف شود.
                cancellationToken);

            // اگر قفسه خالی بود، چیزی برای تحویل نداریم.
            return string.IsNullOrWhiteSpace(cachedJson)
                // پاسخ خالی یعنی باید اطلاعات را از پایگاه داده بگیریم.
                ? null
                // اگر نوشته‌ای پیدا شد، آن را دوباره به شکل کارمند درمی‌آوریم.
                : JsonSerializer.Deserialize<Employee>(cachedJson);
        }
        // اگر انبار از دسترس خارج شد و درخواست لغو نشده بود، خطا را مدیریت می‌کنیم.
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            // مشکل را ثبت می‌کنیم تا بعداً بتوانیم علت را بررسی کنیم.
            logger.LogWarning(
                // جزئیات خطا را هم همراه پیام نگه می‌داریم.
                exception,
                // پیام می‌گوید خواندن از انبار ردیس شکست خورده و باید سراغ پایگاه داده برویم.
                "Redis cache read failed for employee {EmployeeId}. Falling back to SQL Server.",
                // شماره کارمندی که هنگام خواندن دنبالش بودیم.
                employeeId);

            // پاسخ خالی به بخش بالاتر می‌گوید اطلاعات را از پایگاه داده بخوان.
            return null;
        }
    }

    // وقتی اطلاعات تازه‌ای داریم، آن را در انبار مشترک نگهداری می‌کنیم.
    public async Task SetAsync(Employee employee, CancellationToken cancellationToken)
    {
        // اگر نوشتن در انبار مشکل داشت، پاسخ اصلی پایگاه داده را از دست نمی‌دهیم.
        try
        {
            // اطلاعات کارمند را به نوشته‌ای تبدیل می‌کنیم تا بتوان آن را در انبار گذاشت.
            var cachedJson = JsonSerializer.Serialize(employee);
            // برای بسته‌ای که می‌گذاریم، زمان ماندن را مشخص می‌کنیم.
            var options = new DistributedCacheEntryOptions
            {
                // بسته پس از پنج دقیقه منقضی می‌شود، حتی اگر کسی سراغش نیاید.
                AbsoluteExpirationRelativeToNow = CacheLifetime
            };

            // نوشته را با نشانی مخصوص کارمند و زمان ماندن در انبار قرار می‌دهیم.
            await distributedCache.SetStringAsync(
                // شماره کارمند را به نشانی قفسه‌اش تبدیل می‌کنیم.
                GetKey(Guid.Parse(employee.Id)),
                // نوشته‌ای که از اطلاعات کارمند ساخته‌ایم.
                cachedJson,
                // قانون پایان ماندن بسته در انبار.
                options,
                // اگر درخواست لغو شد، عملیات نوشتن هم متوقف شود.
                cancellationToken);
        }
        // اگر انبار از دسترس خارج شد و درخواست لغو نشده بود، خطا را مدیریت می‌کنیم.
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            // مشکل نوشتن را ثبت می‌کنیم تا بعداً قابل بررسی باشد.
            logger.LogWarning(
                // جزئیات خطا را همراه پیام ثبت می‌کنیم.
                exception,
                // پیام می‌گوید نگهداری در انبار شکست خورده، اما پاسخ پایگاه داده همچنان تحویل می‌شود.
                "Redis cache write failed for employee {EmployeeId}. The database response will still be returned.",
                // شماره کارمندی که می‌خواستیم اطلاعاتش را نگه داریم.
                employee.Id);
        }
    }

    // پس از تغییر یا پاک کردن کارمند، نسخه قبلی را از انبار بیرون می‌آوریم.
    public async Task RemoveAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        // اگر پاک کردن از انبار مشکل داشت، آن را ثبت می‌کنیم.
        try
        {
            // بسته مربوط به این کارمند را از انبار مشترک حذف می‌کنیم.
            await distributedCache.RemoveAsync(GetKey(employeeId), cancellationToken);
        }
        // اگر انبار از دسترس خارج شد و درخواست لغو نشده بود، خطا را مدیریت می‌کنیم.
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            // مشکل پاک کردن را ثبت می‌کنیم؛ ممکن است نسخه کهنه تا پایان زمانش بماند.
            logger.LogWarning(
                // جزئیات خطا را همراه پیام ثبت می‌کنیم.
                exception,
                // پیام نشان می‌دهد پاک‌سازی اطلاعات کارمند انجام نشده است.
                "Redis cache invalidation failed for employee {EmployeeId}.",
                // شماره کارمندی که باید از انبار پاک می‌شد.
                employeeId);
        }
    }

    // برای هر کارمند یک نشانی یکتا می‌سازیم تا اطلاعات افراد با هم قاطی نشود.
    private static string GetKey(Guid employeeId) => $"employee:{employeeId:N}";
}
