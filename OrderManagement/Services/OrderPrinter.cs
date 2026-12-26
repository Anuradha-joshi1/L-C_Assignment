using System;

namespace OrderManagement
{
    public static class OrderPrinter
    {
        private const string SectionBorder = "================================";
        private const string Divider = "--------------------------------";

        public static void PrintHeader()
        {
            Console.WriteLine(SectionBorder);
            Console.WriteLine("       ORDER PROCESSING");
            Console.WriteLine(SectionBorder);
        }

        public static void PrintPaymentSelection(string paymentMethod)
        {
            Console.WriteLine($"{paymentMethod} payment selected.");
        }

        public static void PrintReceipt(OrderRequest order, OrderSummary summary)
        {
            PrintCustomerDetails(order);
            PrintItems(order);
            PrintTotals(summary);
        }

        public static void PrintFooter()
        {
            Console.WriteLine("Order processed successfully.");
            Console.WriteLine(SectionBorder);
        }

        private static void PrintCustomerDetails(OrderRequest order)
        {
            Console.WriteLine(Divider);
            Console.WriteLine($"Customer: {order.CustomerName}");
            Console.WriteLine($"Email: {order.Email}");
            Console.WriteLine($"Address: {order.Address}");
            Console.WriteLine($"Payment: {order.PaymentMethod}");
            Console.WriteLine(Divider);
        }

        private static void PrintItems(OrderRequest order)
        {
            foreach (var item in order.Items)
            {
                Console.WriteLine($"{item.ProductName} | {item.Quantity} | {item.Price} | {item.LineTotal}");
            }
        }

        private static void PrintTotals(OrderSummary summary)
        {
            Console.WriteLine(Divider);
            Console.WriteLine($"Subtotal: {summary.Subtotal}");
            Console.WriteLine($"Discount: {summary.Discount}");
            Console.WriteLine($"Final Amount: {summary.FinalAmount}");
            Console.WriteLine($"Order ID: {summary.OrderId}");
        }
    }
}
