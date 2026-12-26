using System.Collections.Generic;
using OrderManagement;

namespace OrderManagement.Tests
{
    public class OrderProcessorTests
    {
        [Fact]
        public void ProcessOrder_ValidOrder_ReturnsSubtotalMinusDiscount()
        {
            // Laptop 50000x1 + Mouse 1000x2 = 52000 subtotal; SAVE10 => 5200 discount
            var processor = new OrderProcessor();
            var order = CreateValidOrder();

            var total = processor.ProcessOrder(order);

            Assert.Equal(46800m, total);
        }

        [Fact]
        public void ProcessOrder_InvalidOrder_ReturnsZero()
        {
            var processor = new OrderProcessor();
            var order = CreateValidOrder();
            order.Items = new List<OrderItem>(); // no items -> validation fails

            var total = processor.ProcessOrder(order);

            Assert.Equal(0m, total);
        }

        [Fact]
        public void ProcessOrder_WhenUpdateInventoryRequested_ReducesStock()
        {
            var processor = new OrderProcessor();
            var order = CreateValidOrder();
            order.ShouldUpdateInventory = true;

            processor.ProcessOrder(order);

            Assert.Equal(4, order.Items[0].AvailableStock);  // Laptop: 5 - 1
            Assert.Equal(8, order.Items[1].AvailableStock);  // Mouse: 10 - 2
        }

        [Fact]
        public void ProcessOrder_WhenUpdateInventoryNotRequested_KeepsStock()
        {
            var processor = new OrderProcessor();
            var order = CreateValidOrder();
            order.ShouldUpdateInventory = false;

            processor.ProcessOrder(order);

            Assert.Equal(5, order.Items[0].AvailableStock);   // unchanged
            Assert.Equal(10, order.Items[1].AvailableStock);  // unchanged
        }

        private static OrderRequest CreateValidOrder()
        {
            return new OrderRequest
            {
                Items = new List<OrderItem>
                {
                    new OrderItem { ProductName = "Laptop", Price = 50000m, Quantity = 1, AvailableStock = 5 },
                    new OrderItem { ProductName = "Mouse", Price = 1000m, Quantity = 2, AvailableStock = 10 }
                },
                CustomerName = "Rahul",
                Email = "rahul@example.com",
                Address = "Patna, Bihar",
                PaymentMethod = "UPI",
                DiscountCode = "SAVE10",
                ShouldSendEmail = false,
                ShouldUpdateInventory = false
            };
        }
    }
}
