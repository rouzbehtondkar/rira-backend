using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using ViraTask.Contracts.Employee.V1;

namespace ViraTask.Server.Infrastructure;

public interface IEmployeeCache
{
    Task<Employee?> GetAsync(Guid employeeId, CancellationToken cancellationToken);
    Task SetAsync(Employee employee, CancellationToken cancellationToken);
    Task RemoveAsync(Guid employeeId, CancellationToken cancellationToken);
}

public sealed class RedisEmployeeCache(
    IDistributedCache distributedCache,
    ILogger<RedisEmployeeCache> logger) : IEmployeeCache
{
    private static readonly TimeSpan CacheLifetime = TimeSpan.FromMinutes(5);

    public async Task<Employee?> GetAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        try
        {
            var cachedJson = await distributedCache.GetStringAsync(
                GetKey(employeeId),
                cancellationToken);

            return string.IsNullOrWhiteSpace(cachedJson)
                ? null
                : JsonSerializer.Deserialize<Employee>(cachedJson);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(
                exception,
                "Redis cache read failed for employee {EmployeeId}. Falling back to SQL Server.",
                employeeId);

            return null;
        }
    }

    public async Task SetAsync(Employee employee, CancellationToken cancellationToken)
    {
        try
        {
            var cachedJson = JsonSerializer.Serialize(employee);
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = CacheLifetime
            };

            await distributedCache.SetStringAsync(
                GetKey(Guid.Parse(employee.Id)),
                cachedJson,
                options,
                cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(
                exception,
                "Redis cache write failed for employee {EmployeeId}. The database response will still be returned.",
                employee.Id);
        }
    }

    public async Task RemoveAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        try
        {
            await distributedCache.RemoveAsync(GetKey(employeeId), cancellationToken);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning(
                exception,
                "Redis cache invalidation failed for employee {EmployeeId}.",
                employeeId);
        }
    }

    private static string GetKey(Guid employeeId) => $"employee:{employeeId:N}";
}
