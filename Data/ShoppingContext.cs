using Microsoft.EntityFrameworkCore;
using Shopping.Models;

namespace Shopping.Data;

public sealed class ShoppingContext(DbContextOptions<ShoppingContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Supermarket> Supermarkets => Set<Supermarket>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetails> OrderDetails => Set<OrderDetails>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var products = modelBuilder.Entity<Product>();
        products.Property(product => product.Price).HasPrecision(9, 2);

        var customers = modelBuilder.Entity<Customer>();
        customers.Property(customer => customer.FirstName).HasColumnName("fname");
        customers.Property(customer => customer.LastName).HasColumnName("lname");

        var orders = modelBuilder.Entity<Order>();
        orders.Property(order => order.CustomerId).HasColumnName("customer_id");
        orders.Property(order => order.SupermarketId).HasColumnName("supermarket_id");
        orders.Property(order => order.OrderDate).HasColumnName("order_date");
        orders.Property(order => order.Version).IsRowVersion();
        orders.HasOne(order => order.Customer).WithMany(customer => customer.Orders)
            .OnDelete(DeleteBehavior.Restrict);
        orders.HasOne(order => order.Supermarket).WithMany(store => store.Orders)
            .OnDelete(DeleteBehavior.Restrict);

        var details = modelBuilder.Entity<OrderDetails>();
        details.Property(line => line.OrderId).HasColumnName("order_id");
        details.Property(line => line.ProductId).HasColumnName("product_id");
        details.Property(line => line.Quantity).HasPrecision(9, 3);
        details.Property(line => line.UnitPrice).HasColumnName("unit_price").HasPrecision(9, 2);
        details.HasOne(line => line.Order).WithMany(order => order.Details)
            .OnDelete(DeleteBehavior.Cascade);
        details.HasOne(line => line.Product).WithMany(product => product.OrderDetails)
            .OnDelete(DeleteBehavior.Restrict);
        details.HasIndex(line => new { line.OrderId, line.ProductId }).IsUnique();

        SampleData.Configure(modelBuilder);
    }
}
