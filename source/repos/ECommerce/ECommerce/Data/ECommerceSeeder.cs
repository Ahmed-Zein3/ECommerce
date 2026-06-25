using ECommerce.Data;
using ECommerce.Entities;

public class ECommerceSeeder
{
    private readonly ECommerceDbContext _context;

    public ECommerceSeeder(ECommerceDbContext context)
    {
        _context = context;
    }

    public void Seed()
    {
        SeedCategoriesAndProducts();
        SeedCustomersAndAddresses();
        SeedOrders();
    }

    private void SeedCategoriesAndProducts()
    {
        if (_context.Categories.Any())
            return;

        var electronics = new Category { Name = "Electronics" };
        var books = new Category { Name = "Books" };
        var clothes = new Category { Name = "Clothes" };

        _context.Categories.AddRange(electronics, books, clothes);
        _context.SaveChanges();

        var products = new List<Product>
        {
            new Product
            {
                Name = "Laptop",
                Price = 1500,
                CategoryId = electronics.Id
            },
            new Product
            {
                Name = "Phone",
                Price = 800,
                CategoryId = electronics.Id
            },
            new Product
            {
                Name = "Keyboard",
                Price = 100,
                CategoryId = electronics.Id
            },
            new Product
            {
                Name = "C# Book",
                Price = 50,
                CategoryId = books.Id
            },
            new Product
            {
                Name = "T-Shirt",
                Price = 30,
                CategoryId = clothes.Id
            }
        };

        _context.Products.AddRange(products);
        _context.SaveChanges();
    }

    private void SeedCustomersAndAddresses()
    {
        if (_context.Customers.Any())
            return;

        var customer1 = new Customer
        {
            FirstName = "Ahmed",
            LastName = "Zein",
            Email = "ahmed@email.com"
        };

        var customer2 = new Customer
        {
            FirstName = "Sara",
            LastName = "Ali",
            Email = "sara@email.com"
        };

        _context.Customers.AddRange(customer1, customer2);
        _context.SaveChanges();

        var address1 = new ShippingAddress
        {
            Street = "Street 1",
            City = "Cairo",
            Country = "Egypt",
            PostalCode = "12345",
            CustomerId = customer1.Id
        };

        var address2 = new ShippingAddress
        {
            Street = "Street 2",
            City = "Dubai",
            Country = "UAE",
            PostalCode = "54321",
            CustomerId = customer2.Id
        };

        _context.ShippingAddresses.AddRange(address1, address2);
        _context.SaveChanges();
    }

    private void SeedOrders()
    {
        if (_context.Orders.Any())
            return;

        var customer1 = _context.Customers
            .First(c => c.Email == "ahmed@email.com");

        var customer2 = _context.Customers
            .First(c => c.Email == "sara@email.com");

        var laptop = _context.Products
            .First(p => p.Name == "Laptop");

        var phone = _context.Products
            .First(p => p.Name == "Phone");

        var keyboard = _context.Products
            .First(p => p.Name == "Keyboard");

        var book = _context.Products
            .First(p => p.Name == "C# Book");

        var order1 = new Order
        {
            CustomerId = customer1.Id,
            OrderDate = DateTime.Now,
            OrderItems = new List<OrderItem>
            {
                new OrderItem
                {
                    ProductId = laptop.Id,
                    Quantity = 1,
                    UnitPrice = laptop.Price
                },
                new OrderItem
                {
                    ProductId = phone.Id,
                    Quantity = 2,
                    UnitPrice = phone.Price
                }
            }
        };

        var order2 = new Order
        {
            CustomerId = customer2.Id,
            OrderDate = DateTime.Now,
            OrderItems = new List<OrderItem>
            {
                new OrderItem
                {
                    ProductId = keyboard.Id,
                    Quantity = 1,
                    UnitPrice = keyboard.Price
                },
                new OrderItem
                {
                    ProductId = book.Id,
                    Quantity = 3,
                    UnitPrice = book.Price
                }
            }
        };

        _context.Orders.AddRange(order1, order2);
        _context.SaveChanges();
    }
}