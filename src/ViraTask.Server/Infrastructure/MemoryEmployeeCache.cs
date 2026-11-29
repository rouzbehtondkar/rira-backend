using Microsoft.Extensions.Caching.Memory;
using ViraTask.Contracts.Employee.V1;

namespace ViraTask.Server.Infrastructure;

public sealed class MemoryEmployeeCache(
    IMemoryCache memoryCache,
    ILogger<MemoryEmployeeCache> logger) : IEmployeeCache
{
    private static readonly TimeSpan CacheLifetime = TimeSpan.FromMinutes(5);

    public Task<Employee?> GetAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (memoryCache.TryGetValue(GetKey(employeeId), out Employee? employee))
        {
            logger.LogInformation(
                "Memory cache HIT for employee {EmployeeId}.",
                employeeId);

            return Task.FromResult(employee?.Clone());
        }

        logger.LogInformation(
            "Memory cache MISS for employee {EmployeeId}.",
            employeeId);

        return Task.FromResult<Employee?>(null);
    }

    public Task SetAsync(Employee employee, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var employeeId = Guid.Parse(employee.Id);
        memoryCache.Set(
            GetKey(employeeId),
            employee.Clone(),
            new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = CacheLifetime
            });

        logger.LogInformation(
            "Employee {EmployeeId} stored in memory cache for {CacheLifetime}.",
            employeeId,
            CacheLifetime);

        return Task.CompletedTask;
    }

    public Task RemoveAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        memoryCache.Remove(GetKey(employeeId));

        logger.LogInformation(
            "Memory cache invalidated for employee {EmployeeId}.",
            employeeId);

        return Task.CompletedTask;
    }

    private static string GetKey(Guid employeeId) => $"employee:{employeeId:N}";
}
