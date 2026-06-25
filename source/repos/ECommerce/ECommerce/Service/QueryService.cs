using ECommerce.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace ECommerce.Services
{
    public class QueryService
    {
        private readonly ECommerceDbContext _context;

        public QueryService(ECommerceDbContext context)
        {
            _context = context;
        }

        public void DisplayCategoriesAndProducts()
        {
            Console.WriteLine("\n===== Categories & Products =====\n");

            var categories = _context.Categories
                .Include(c => c.Products)
                .ToList();

            foreach (var category in categories)
            {
                Console.WriteLine($"Category: {category.Name}");

                foreach (var product in category.Products)
                {
                    Console.WriteLine($"   Product: {product.Name} - Price: {product.Price}");
                }

                Console.WriteLine();
            }
        }

        public void DisplayCustomersAndAddresses()
        {
            Console.WriteLine("\n===== Customers & Addresses =====\n");

            var customers = _context.Customers
                .Include(c => c.ShippingAddress)
                .ToList();

            foreach (var customer in customers)
            {
                Console.WriteLine($"{customer.FirstName} {customer.LastName}");
                Console.WriteLine($"Email: {customer.Email}");
                Console.WriteLine(
                    $"Address: {customer.ShippingAddress.Street}, " +
                    $"{customer.ShippingAddress.City}, " +
                    $"{customer.ShippingAddress.Country}");

                Console.WriteLine();
            }
        }

        public void DisplayOrders()
        {
            Console.WriteLine("\n===== Orders =====\n");

            var orders = _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .ToList();

            foreach (var order in orders)
            {
                Console.WriteLine(
                    $"Order #{order.Id} | Customer: {order.Customer.FirstName} {order.Customer.LastName}");

                foreach (var item in order.OrderItems)
                {
                    Console.WriteLine(
                        $"   Product: {item.Product.Name} | Qty: {item.Quantity} | Unit Price: {item.UnitPrice}");
                }

                Console.WriteLine();
            }
        }

        public void DisplayOrderTotals()
        {
            Console.WriteLine("\n===== Order Totals =====\n");

            var orders = _context.Orders
                .Include(o => o.OrderItems)
                .ToList();

            foreach (var order in orders)
            {
                decimal total = order.OrderItems
                    .Sum(i => i.Quantity * i.UnitPrice);

                Console.WriteLine($"Order #{order.Id} Total = {total}");
            }
        }
    }
}