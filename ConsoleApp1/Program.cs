using System;
using System.Collections.Generic;
using System.Linq;
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }
}
public class Order
{
    public int Id { get; set; }
    public string CustomerName { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
public class Program
{
    public static void Main()
    {
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200 },
            new Product { Id = 2, Name = "Mouse", Category = "Electronics", Price = 30 },
            new Product { Id = 3, Name = "Chair", Category = "Furniture", Price = 150 },
            new Product { Id = 4, Name = "Table", Category = "Furniture", Price = 300 },
            new Product { Id = 5, Name = "Keyboard", Category = "Electronics", Price = 80 },
            new Product { Id = 6, Name = "Monitor", Category = "Electronics", Price = 400 }
        };
        var orders = new List<Order>
        {
            new Order { Id = 1, CustomerName = "Alex", ProductId = 1, Quantity = 1 },
            new Order { Id = 2, CustomerName = "Maria", ProductId = 2, Quantity = 3 },
            new Order { Id = 3, CustomerName = "Alex", ProductId = 3, Quantity = 2 },
            new Order { Id = 4, CustomerName = "John", ProductId = 4, Quantity = 1 },
            new Order { Id = 5, CustomerName = "Maria", ProductId = 5, Quantity = 2 },
            new Order { Id = 6, CustomerName = "John", ProductId = 2, Quantity = 5 },
            new Order { Id = 7, CustomerName = "Alex", ProductId = 5, Quantity = 1 }
        };
        var task1 = products.Where(p => p.Price > 100).OrderByDescending(p => p.Price).ToList();
        var task2 = products.Select(p => p.Name).OrderBy(n => n).ToList();
        var task3 = orders.Select(o => o.CustomerName).Distinct().ToList();
        var task4 = products.GroupBy(p => p.Category).Select(g => new
        {
            Category = g.Key,
            Count = g.Count(),
            AveragePrice = g.Average(p => p.Price)
        }).ToList();
        var task5 = orders.Join(products,
            o => o.ProductId,
            p => p.Id,
            (o, p) => new
            {
                o.CustomerName,
                p.Name,
                o.Quantity,
                TotalPrice = p.Price * o.Quantity
            }).ToList();
        Console.WriteLine("1) Товары дороже 100 (по убыванию цены):");
        task1.ForEach(p => Console.WriteLine($"{p.Name} — {p.Price}"));
        Console.WriteLine("2) Названия товаров:");
        task2.ForEach(n => Console.WriteLine(n));
        Console.WriteLine("3) Покупатели:");
        task3.ForEach(n => Console.WriteLine(n));
        Console.WriteLine("4) Категории:");
        task4.ForEach(g => Console.WriteLine($"{g.Category}: {g.Count} шт., средняя цена {g.AveragePrice}"));
        Console.WriteLine("5) Заказы:");
        task5.ForEach(o => Console.WriteLine($"{o.CustomerName}: {o.Name}, количество {o.Quantity}, стоимость {o.TotalPrice}"));
    }
}
