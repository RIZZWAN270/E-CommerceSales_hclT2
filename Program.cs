
using System;
using System.Collections.Generic;
using System.Linq;
using E_CommerceSale.Models;

namespace E_CommerceSale
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },

                new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },

                new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },

                new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },

                new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },

                new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
            };
            //  delivery
            var deliveredOrders = orders.Where(o => o.IsDelivered);
            Console.WriteLine("1. Delivered Orders:");
            foreach (var order in deliveredOrders)
            {
                Console.WriteLine($"{order.OrderId} - {order.CustomerName}");
            }
            // Electronics 
            var electronicsOrders = orders.Where(o => o.Category == "Electronics");
            Console.WriteLine("\n2. Electronics Orders:");
            foreach (var order in electronicsOrders)
            {
                Console.WriteLine($"{order.OrderId} - {order.CustomerName} - {order.TotalAmount}");
            }
            // highest amount
            var sortedOrders = orders.OrderByDescending(o => o.TotalAmount);
            Console.WriteLine("\n3. Orders Sorted by Amount:");
            foreach (var order in sortedOrders)
            {
                Console.WriteLine($"{order.CustomerName} - {order.TotalAmount}");
            }
            // total 
            decimal totalRevenue = orders.Sum(o => o.TotalAmount);
            Console.WriteLine("\n4. Total Revenue:");
            Console.WriteLine(totalRevenue);
            // Count
            int deliveredCount = orders.Count(o => o.IsDelivered);
            Console.WriteLine("\n5. Total Delivered Orders:");
            Console.WriteLine(deliveredCount);
            //   highest order amount
            decimal highestAmount = orders.Max(o => o.TotalAmount);
            Console.WriteLine("\n6. Highest Order Amount:");
            Console.WriteLine(highestAmount);
            //  Group orders by category
            var categoryGroups = orders.GroupBy(o => o.Category);
            Console.WriteLine("\n7. Orders Grouped by Category:");
            foreach (var group in categoryGroups)
            {
                Console.WriteLine($"\nCategory: {group.Key}");
                foreach (var order in group)
                {
                    Console.WriteLine($"{order.CustomerName} - {order.TotalAmount}");
                }
            }


            //  Select  customer names
            var customerNames = orders.Select(o => o.CustomerName);
            Console.WriteLine("\n8. Customer Names:");
            foreach (var name in customerNames)
            {
                Console.WriteLine(name);
            }
        }
    }
}
