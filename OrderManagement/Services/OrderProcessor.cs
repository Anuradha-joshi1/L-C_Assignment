using System;
using System.Linq;

namespace OrderManagement
{
    public class OrderProcessor
    {
        private readonly OrderHistory _history = new();

        public decimal ProcessOrder(OrderRequest order)
        {
            OrderPrinter.PrintHeader();

            try
            {
                OrderValidator.Validate(order);
            }
            catch (OrderValidationException exception)
            {
                Console.WriteLine(exception.Message);
                return 0;
            }

            return CompleteOrder(order);
        }

        public void ShowOrderHistory() => _history.Show();

        private decimal CompleteOrder(OrderRequest order)
        {
            var summary = CreateSummary(order);

            OrderPrinter.PrintPaymentSelection(order.PaymentMethod);
            OrderPrinter.PrintReceipt(order, summary);
            UpdateInventoryIfRequested(order);
            _history.Record(order, summary);
            SendEmailIfRequested(order);
            OrderPrinter.PrintFooter();

            return summary.FinalAmount;
        }

        private static OrderSummary CreateSummary(OrderRequest order)
        {
            var subtotal = order.Items.Sum(item => item.LineTotal);
            var discount = DiscountCalculator.Calculate(subtotal, order.DiscountCode);
            return new OrderSummary(subtotal, discount);
        }

        private static void UpdateInventoryIfRequested(OrderRequest order)
        {
            if (order.ShouldUpdateInventory)
            {
                order.Items.ForEach(item => item.ReduceStock());
            }
        }

        private static void SendEmailIfRequested(OrderRequest order)
        {
            if (order.ShouldSendEmail)
            {
                EmailService.SendConfirmation(order.Email);
            }
        }
    }
}
