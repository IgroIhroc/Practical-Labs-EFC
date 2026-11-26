using Microsoft.EntityFrameworkCore;
using Shopping.Models;

namespace Shopping.Data;

public static class SampleData
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Банани", Price = 62.50m },
            new Product { Id = 2, Name = "Вершкове масло", Price = 114.90m },
            new Product { Id = 3, Name = "Молоко", Price = 49.50m },
            new Product { Id = 4, Name = "Хліб житній", Price = 34.00m },
            new Product { Id = 5, Name = "Яблука", Price = 39.90m });

        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, FirstName = "Олена", LastName = "Коваль", Address = "Київ", Discount = 5 },
            new Customer { Id = 2, FirstName = "Іван", LastName = "Бойко", Address = "Львів", Discount = 10 },
            new Customer { Id = 3, FirstName = "Марія", LastName = "Мельник", Address = "Одеса" },
            new Customer { Id = 4, FirstName = "Андрій", LastName = "Олійник", Address = "Чернівці" });

        modelBuilder.Entity<Supermarket>().HasData(
            new Supermarket { Id = 1, Name = "Сільпо", Address = "Київ, вул. Хрещатик, 15" },
            new Supermarket { Id = 2, Name = "АТБ", Address = "Львів, вул. Шевченка, 28" },
            new Supermarket { Id = 3, Name = "NOVUS", Address = "Київ, просп. Берестейський, 24" },
            new Supermarket { Id = 4, Name = "Таврія В", Address = "Одеса, вул. Дерибасівська, 21" },
            new Supermarket { Id = 5, Name = "Велмарт", Address = "Чернівці, вул. Руська, 248" });

        modelBuilder.Entity<Order>().HasData(
            new Order { Id = 1, CustomerId = 1, SupermarketId = 1, OrderDate = new DateTime(2026, 1, 15, 12, 30, 0) });
        modelBuilder.Entity<OrderDetails>().HasData(
            new OrderDetails { Id = 1, OrderId = 1, ProductId = 1, Quantity = 1.5m, UnitPrice = 62.50m },
            new OrderDetails { Id = 2, OrderId = 1, ProductId = 2, Quantity = 2, UnitPrice = 114.90m });
    }
}
