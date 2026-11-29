namespace ViraTask.Server.Domain;

public sealed class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public ICollection<SalesOrder> Orders { get; set; } = new List<SalesOrder>();
}
