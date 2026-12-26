using System.Collections.Generic;
using OrderManagement;

namespace OrderManagement.Tests
{
    public class OrderValidatorTests
    {
        [Fact]
        public void Validate_ValidOrder_DoesNotThrow()
        {
            var order = CreateValidOrder();

            var exception = Record.Exception(() => OrderValidator.Validate(order));

            Assert.Null(exception);
        }

        [Fact]
        public void Validate_NoItems_Throws()
        {
            var order = CreateValidOrder();
            order.Items = new List<OrderItem>();

            var exception = Assert.Throws<OrderValidationException>(() => OrderValidator.Validate(order));
            Assert.Equal("Order items cannot be empty.", exception.Message);
        }

        [Fact]
        public void Validate_MissingCustomerName_Throws()
        {
            var order = CreateValidOrder();
            order.CustomerName = "";

            var exception = Assert.Throws<OrderValidationException>(() => OrderValidator.Validate(order));
            Assert.Equal("Customer name is required.", exception.Message);
        }

        [Fact]
        public void Validate_MissingEmail_Throws()
        {
            var order = CreateValidOrder();
            order.Email = "";

            var exception = Assert.Throws<OrderValidationException>(() => OrderValidator.Validate(order));
            Assert.Equal("Email is required.", exception.Message);
        }

        [Fact]
        public void Validate_MissingAddress_Throws()
        {
            var order = CreateValidOrder();
            order.Address = "";

            var exception = Assert.Throws<OrderValidationException>(() => OrderValidator.Validate(order));
            Assert.Equal("Address is required.", exception.Message);
        }

        [Fact]
        public void Validate_UnsupportedPaymentMethod_Throws()
        {
            var order = CreateValidOrder();
            order.PaymentMethod = "Bitcoin";

            var exception = Assert.Throws<OrderValidationException>(() => OrderValidator.Validate(order));
            Assert.Equal("Invalid payment method.", exception.Message);
        }

        [Fact]
        public void Validate_InvalidProductDetails_Throws()
        {
            var order = CreateValidOrder();
            order.Items[0].Quantity = 0;

            var exception = Assert.Throws<OrderValidationException>(() => OrderValidator.Validate(order));
            Assert.Equal("Invalid product details.", exception.Message);
        }

        [Fact]
        public void Validate_InsufficientStock_Throws()
        {
            var order = CreateValidOrder();
            order.Items[0].Quantity = 100;
            order.Items[0].AvailableStock = 5;

            var exception = Assert.Throws<OrderValidationException>(() => OrderValidator.Validate(order));
            Assert.Equal("Insufficient stock for Laptop", exception.Message);
        }

        private static OrderRequest CreateValidOrder()
        {
            return new OrderRequest
            {
                Items = new List<OrderItem>
                {
                    new OrderItem
                    {
                        ProductName = "Laptop",
                        Price = 50000m,
                        Quantity = 1,
                        AvailableStock = 5
                    }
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
