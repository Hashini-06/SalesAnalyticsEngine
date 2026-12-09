using System;
using System.Collections.Generic;
using System.Linq;

namespace SalesAnalyticsEngine
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Order> orders = new List<Order>
            {
                new Order
                {
                    OrderId = 101,
                    CustomerName = "Anbu",
                    Category = "Electronics",
                    TotalAmount = 1200.00m,
                    IsDelivered = true
                },

                new Order
                {
                    OrderId = 102,
                    CustomerName = "Babu",
                    Category = "Books",
                    TotalAmount = 45.50m,
                    IsDelivered = true
                },

                new Order
                {
                    OrderId = 103,
                    CustomerName = "Chitra",
                    Category = "Clothing",
                    TotalAmount = 150.00m,
                    IsDelivered = false
                },

                new Order
                {
                    OrderId = 104,
                    CustomerName = "Riyaz",
                    Category = "Electronics",
                    TotalAmount = 350.00m,
                    IsDelivered = true
                },

                new Order
                {
                    OrderId = 105,
                    CustomerName = "David",
                    Category = "Electronics",
                    TotalAmount = 800.00m,
                    IsDelivered = false
                },

                new Order
                {
                    OrderId = 106,
                    CustomerName = "Bavani",
                    Category = "Clothing",
                    TotalAmount = 90.00m,
                    IsDelivered = true
                }
            };
            // 1. Get all delivered orders
            var deliveredOrders = orders
                .Where(o => o.IsDelivered)
                .ToList();

            Console.WriteLine("Delivered Orders:");
            deliveredOrders.ForEach(o =>
                Console.WriteLine($"{o.OrderId} - {o.CustomerName} - ₹{o.TotalAmount}")
            );


            // 2. Get all Electronics orders
            var electronicsOrders = orders
                .Where(o => o.Category == "Electronics")
                .ToList();

            Console.WriteLine("\nElectronics Orders:");
            electronicsOrders.ForEach(o =>
                Console.WriteLine($"{o.OrderId} - {o.CustomerName} - ₹{o.TotalAmount}")
            );


            // 3. Calculate total sales amount
            var totalSales = orders.Sum(o => o.TotalAmount);

            Console.WriteLine($"\nTotal Sales: ₹{totalSales}");


            // 4. Find the highest-value order
            var highestOrder = orders
                .OrderByDescending(o => o.TotalAmount)
                .First();

            Console.WriteLine(
                $"\nHighest Order: {highestOrder.CustomerName} - ₹{highestOrder.TotalAmount}"
            );


            // 5. Find the average order value
            var averageOrder = orders.Average(o => o.TotalAmount);

            Console.WriteLine($"\nAverage Order Value: ₹{averageOrder}");


            // 6. Count orders by category
            var categoryCount = orders
                .GroupBy(o => o.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Count = g.Count()
                })
                .ToList();

            Console.WriteLine("\nOrders by Category:");

            categoryCount.ForEach(c =>
                Console.WriteLine($"{c.Category}: {c.Count}")
            );
        }
    }
}