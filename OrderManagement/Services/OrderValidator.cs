using System.Linq;

namespace OrderManagement
{
    public static class OrderValidator
    {
        private static readonly string[] SupportedPaymentMethods = { "Cash", "Card", "UPI" };

        public static void Validate(OrderRequest order)
        {
            EnsureHasItems(order);
            EnsureCustomerDetailsPresent(order);
            EnsurePaymentMethodSupported(order.PaymentMethod);
            EnsureItemsCanBeOrdered(order);
        }

        private static void EnsureHasItems(OrderRequest order)
        {
            if (order.Items == null || order.Items.Count == 0)
            {
                throw new OrderValidationException("Order items cannot be empty.");
            }
        }

        private static void EnsureCustomerDetailsPresent(OrderRequest order)
        {
            EnsureProvided(order.CustomerName, "Customer name");
            EnsureProvided(order.Email, "Email");
            EnsureProvided(order.Address, "Address");
        }

        private static void EnsureProvided(string value, string fieldName)
        {
            if (string.IsNullOrEmpty(value))
            {
                throw new OrderValidationException($"{fieldName} is required.");
            }
        }

        private static void EnsurePaymentMethodSupported(string paymentMethod)
        {
            if (!SupportedPaymentMethods.Contains(paymentMethod))
            {
                throw new OrderValidationException("Invalid payment method.");
            }
        }

        private static void EnsureItemsCanBeOrdered(OrderRequest order)
        {
            foreach (var item in order.Items)
            {
                EnsureItemCanBeOrdered(item);
            }
        }

        private static void EnsureItemCanBeOrdered(OrderItem item)
        {
            if (!item.HasValidDetails)
            {
                throw new OrderValidationException("Invalid product details.");
            }

            if (!item.HasSufficientStock)
            {
                throw new OrderValidationException($"Insufficient stock for {item.ProductName}");
            }
        }
    }
}
