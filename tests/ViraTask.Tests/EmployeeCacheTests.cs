using System.Diagnostics.CodeAnalysis;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;
using ViraTask.Contracts.Employee.V1;
using ViraTask.Server.Grpc;
using ViraTask.Server.Infrastructure;
using Xunit;
using EmployeeContract = ViraTask.Contracts.Employee.V1.Employee;
using EmployeeEntity = ViraTask.Server.Domain.Employee;

namespace ViraTask.Tests;

public sealed class EmployeeCacheTests
{
    private static readonly ServerCallContext CallContext = new TestServerCallContext();

    [Fact]
    public async Task GetEmployee_ShouldReturnCachedEmployee_WhenCacheHit()
    {
        await using var dbContext = CreateDbContext();
        var employeeId = Guid.NewGuid();
        var cache = new FakeEmployeeCache();
        cache.Seed(new EmployeeContract
        {
            Id = employeeId.ToString(),
            FirstName = "Cached",
            LastName = "Employee",
            NationalCode = "CACHE-001",
            BirthDate = "1995-05-20"
        });

        var service = new EmployeeGrpcService(dbContext, cache);

        var result = await service.GetEmployee(
            new GetEmployeeRequest { Id = employeeId.ToString() },
            CallContext);

        Assert.Equal("Cached", result.FirstName);
        Assert.Equal(0, cache.SetCount);
        Assert.Empty(await dbContext.Employees.ToListAsync());
    }

    [Fact]
    public async Task GetEmployee_ShouldReadFromDatabaseAndPopulateCache_WhenCacheMiss()
    {
        await using var dbContext = CreateDbContext();
        var employee = CreateEmployee();
        dbContext.Employees.Add(employee);
        await dbContext.SaveChangesAsync();

        var cache = new FakeEmployeeCache();
        var service = new EmployeeGrpcService(dbContext, cache);

        var result = await service.GetEmployee(
            new GetEmployeeRequest { Id = employee.Id.ToString() },
            CallContext);

        Assert.Equal(employee.FirstName, result.FirstName);
        Assert.Equal(1, cache.SetCount);
        Assert.Equal(employee.Id, Guid.Parse(cache.LastSetEmployee!.Id));
    }

    [Fact]
    public async Task UpdateEmployee_ShouldInvalidateCachedEmployee_AfterDatabaseUpdate()
    {
        await using var dbContext = CreateDbContext();
        var employee = CreateEmployee();
        dbContext.Employees.Add(employee);
        await dbContext.SaveChangesAsync();

        var cache = new FakeEmployeeCache();
        cache.Seed(new EmployeeContract { Id = employee.Id.ToString(), FirstName = "Old" });
        var service = new EmployeeGrpcService(dbContext, cache);

        await service.UpdateEmployee(
            new UpdateEmployeeRequest
            {
                Id = employee.Id.ToString(),
                FirstName = "Updated",
                LastName = employee.LastName,
                NationalCode = employee.NationalCode,
                BirthDate = "1995-05-20"
            },
            CallContext);

        Assert.Equal(1, cache.RemoveCount);
        Assert.DoesNotContain(employee.Id, cache.Entries.Keys);
    }

    [Fact]
    public async Task DeleteEmployee_ShouldInvalidateCachedEmployee_AfterDatabaseDelete()
    {
        await using var dbContext = CreateDbContext();
        var employee = CreateEmployee();
        dbContext.Employees.Add(employee);
        await dbContext.SaveChangesAsync();

        var cache = new FakeEmployeeCache();
        cache.Seed(new EmployeeContract { Id = employee.Id.ToString(), FirstName = "Cached" });
        var service = new EmployeeGrpcService(dbContext, cache);

        await service.DeleteEmployee(
            new DeleteEmployeeRequest { Id = employee.Id.ToString() },
            CallContext);

        Assert.Equal(1, cache.RemoveCount);
        Assert.DoesNotContain(employee.Id, cache.Entries.Keys);
    }

    private static AppDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static EmployeeEntity CreateEmployee() =>
        new()
        {
            Id = Guid.NewGuid(),
            FirstName = "Ali",
            LastName = "Ahmadi",
            NationalCode = $"CACHE-{Guid.NewGuid():N}"[..14],
            BirthDate = new DateOnly(1995, 5, 20)
        };

    private sealed class FakeEmployeeCache : IEmployeeCache
    {
        public Dictionary<Guid, EmployeeContract> Entries { get; } = [];
        public int SetCount { get; private set; }
        public int RemoveCount { get; private set; }
        public EmployeeContract? LastSetEmployee { get; private set; }

        public Task<EmployeeContract?> GetAsync(Guid employeeId, CancellationToken cancellationToken) =>
            Task.FromResult(Entries.GetValueOrDefault(employeeId));

        public Task SetAsync(EmployeeContract employee, CancellationToken cancellationToken)
        {
            SetCount++;
            LastSetEmployee = employee;
            Entries[Guid.Parse(employee.Id)] = employee;
            return Task.CompletedTask;
        }

        public Task RemoveAsync(Guid employeeId, CancellationToken cancellationToken)
        {
            RemoveCount++;
            Entries.Remove(employeeId);
            return Task.CompletedTask;
        }

        public void Seed(EmployeeContract employee) =>
            Entries[Guid.Parse(employee.Id)] = employee;
    }

    private sealed class TestServerCallContext : ServerCallContext
    {
        protected override string MethodCore => "test-method";
        protected override string HostCore => "localhost";
        protected override string PeerCore => "ipv4:127.0.0.1:5000";
        protected override DateTime DeadlineCore => DateTime.MaxValue;
        protected override Metadata RequestHeadersCore => new();
        protected override CancellationToken CancellationTokenCore => CancellationToken.None;
        protected override Metadata ResponseTrailersCore => new();
        [AllowNull]
        protected override Status StatusCore { get; set; }
        [AllowNull]
        protected override WriteOptions WriteOptionsCore { get; set; } = new();
        protected override AuthContext AuthContextCore => null!;
        protected override ContextPropagationToken CreatePropagationTokenCore([AllowNull] ContextPropagationOptions options) => null!;
        protected override Task WriteResponseHeadersAsyncCore(Metadata responseHeaders) => Task.CompletedTask;
    }
}
