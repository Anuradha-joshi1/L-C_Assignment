using System;
using System.Collections.Generic;

namespace OrderManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var processor = new OrderProcessor();
            decimal total = processor.ProcessOrder(CreateSampleOrder());

            Console.WriteLine($"Returned Total: {total}");
            processor.ShowOrderHistory();
            Console.ReadLine();
        }

        private static OrderRequest CreateSampleOrder()
        {
            return new OrderRequest
            {
                Items = CreateSampleItems(),
                CustomerName = "Rahul",
                Email = "rahul@example.com",
                Address = "Patna, Bihar",
                PaymentMethod = "UPI",
                DiscountCode = "SAVE10",
                ShouldSendEmail = true,
                ShouldUpdateInventory = true
            };
        }

        private static List<OrderItem> CreateSampleItems()
        {
            return new List<OrderItem>
            {
                new OrderItem { ProductName = "Laptop", Price = 50000, Quantity = 1, AvailableStock = 5 },
                new OrderItem { ProductName = "Mouse", Price = 1000, Quantity = 2, AvailableStock = 10 }
            };
        }
    }
}
