using Microsoft.Extensions.Caching.Memory;
using ViraTask.Contracts.Employee.V1;

namespace ViraTask.Server.Infrastructure;

// داستان فروشگاه: این کلاس مثل انباردارِ قفسه‌ی دم‌دست فروشنده است.
// اگر اطلاعات کارمند در قفسه باشد، سریع تحویل می‌دهد؛ اگر نباشد، سرویس اصلی از SQL Server می‌خواند.
public sealed class MemoryEmployeeCache(
    IMemoryCache memoryCache,
    ILogger<MemoryEmployeeCache> logger) : IEmployeeCache
{
    // اطلاعات هر کارمند حداکثر ۵ دقیقه در قفسه می‌ماند.
    private static readonly TimeSpan CacheLifetime = TimeSpan.FromMinutes(5);

    // فروشنده می‌پرسد: «اطلاعات این کارمند در قفسه هست؟»
    public Task<Employee?> GetAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        // اگر پیدا شد (Cache HIT)، یک کپی از اطلاعات را تحویل می‌دهیم؛ نیازی به مراجعه به SQL نیست.
        if (memoryCache.TryGetValue(GetKey(employeeId), out Employee? employee))
        {
            logger.LogInformation(
                "Memory cache HIT for employee {EmployeeId}.",
                employeeId);

            return Task.FromResult(employee?.Clone());
        }

        // اگر پیدا نشد (Cache MISS)، null برمی‌گردانیم تا EmployeeGrpcService سراغ SQL Server برود.
        logger.LogInformation(
            "Memory cache MISS for employee {EmployeeId}.",
            employeeId);

        return Task.FromResult<Employee?>(null);
    }

    // وقتی اطلاعات از SQL Server پیدا شد، یک کپی از آن را در قفسه قرار می‌دهیم.
    public Task SetAsync(Employee employee, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var employeeId = Guid.Parse(employee.Id);
        memoryCache.Set(
            GetKey(employeeId),
            employee.Clone(),
            new MemoryCacheEntryOptions
            {
                // بعد از ۵ دقیقه این نسخه منقضی می‌شود تا برای همیشه در قفسه نماند.
                AbsoluteExpirationRelativeToNow = CacheLifetime
            });

        logger.LogInformation(
            "Employee {EmployeeId} stored in memory cache for {CacheLifetime}.",
            employeeId,
            CacheLifetime);

        return Task.CompletedTask;
    }

    // اگر کارمند Update یا Delete شد، نسخه‌ی قبلی را از قفسه برمی‌داریم.
    // وگرنه ممکن است فروشنده اطلاعات قدیمی را به مشتری نشان بدهد (Stale Cache).
    public Task RemoveAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        memoryCache.Remove(GetKey(employeeId));

        logger.LogInformation(
            "Memory cache invalidated for employee {EmployeeId}.",
            employeeId);

        return Task.CompletedTask;
    }

    // برای هر کارمند یک شماره‌ی قفسه‌ی یکتا می‌سازیم تا اطلاعات افراد با هم قاطی نشود.
    private static string GetKey(Guid employeeId) => $"employee:{employeeId:N}";
}
