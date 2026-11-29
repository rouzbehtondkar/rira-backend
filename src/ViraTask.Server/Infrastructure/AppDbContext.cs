using Microsoft.EntityFrameworkCore;
using ViraTask.Server.Domain;

namespace ViraTask.Server.Infrastructure;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<SalesOrder> Orders => Set<SalesOrder>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var employee = modelBuilder.Entity<Employee>();

        employee.ToTable("Employees");
        employee.HasKey(x => x.Id);
        employee.Property(x => x.FirstName).HasMaxLength(100).IsRequired();
        employee.Property(x => x.LastName).HasMaxLength(100).IsRequired();
        employee.Property(x => x.NationalCode).HasMaxLength(20).IsRequired();
        employee.HasIndex(x => x.NationalCode).IsUnique();
        employee.HasIndex(x => x.FirstName);
        employee.Property(x => x.BirthDate).HasColumnType("date").IsRequired();

        var category = modelBuilder.Entity<Category>();
        category.ToTable("Categories");
        category.HasKey(x => x.Id);
        category.Property(x => x.Name).HasMaxLength(100).IsRequired();
        category.HasIndex(x => x.Name).IsUnique();

        var product = modelBuilder.Entity<Product>();
        product.ToTable("Products");
        product.HasKey(x => x.Id);
        product.Property(x => x.Name).HasMaxLength(200).IsRequired();
        product.Property(x => x.Price).HasPrecision(18, 2);
        product.HasIndex(x => x.CategoryId);
        product.HasOne(x => x.Category)
            .WithMany(x => x.Products)
            .HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        var customer = modelBuilder.Entity<Customer>();
        customer.ToTable("Customers");
        customer.HasKey(x => x.Id);
        customer.Property(x => x.Name).HasMaxLength(150).IsRequired();
        customer.Property(x => x.Email).HasMaxLength(200).IsRequired();
        customer.HasIndex(x => x.Name);
        customer.HasIndex(x => x.Email).IsUnique();

        var order = modelBuilder.Entity<SalesOrder>();
        order.ToTable("Orders");
        order.HasKey(x => x.Id);
        order.Property(x => x.Status).HasMaxLength(30).IsRequired();
        order.Property(x => x.TotalAmount).HasPrecision(18, 2);
        order.HasIndex(x => x.CustomerId);
        order.HasIndex(x => x.OrderDate);
        order.HasIndex(x => new { x.CustomerId, x.OrderDate }).IsDescending(false, true);
        order.HasOne(x => x.Customer)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        var orderItem = modelBuilder.Entity<OrderItem>();
        orderItem.ToTable("OrderItems");
        orderItem.HasKey(x => x.Id);
        orderItem.Property(x => x.UnitPrice).HasPrecision(18, 2);
        orderItem.HasIndex(x => x.OrderId);
        orderItem.HasIndex(x => x.ProductId);
        orderItem.HasOne(x => x.Order)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        orderItem.HasOne(x => x.Product)
            .WithMany(x => x.OrderItems)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
