using OrderManagement.Domain.ValueObjects;

namespace OrderManagement.Domain.Entities;

public class Customer
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public Address? Address { get; private set; }
    public DateTime CreatedAt { get; private set; }

    // Required for EF Core
    private Customer() { }

    public Customer(Guid id, string name, string email, Address? address)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty.", nameof(name));
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.", nameof(email));

        Id = id;
        Name = name;
        Email = email;
        Address = address;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(string name, string email, Address? address)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty.", nameof(name));
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email cannot be empty.", nameof(email));

        Name = name;
        Email = email;
        Address = address;
    }
}
