using System;

namespace OrderManagement
{
    public class OrderSummary
    {
        public OrderSummary(decimal subtotal, decimal discount)
        {
            OrderId = Guid.NewGuid().ToString();
            Subtotal = subtotal;
            Discount = discount;
        }

        public string OrderId { get; }
        public decimal Subtotal { get; }
        public decimal Discount { get; }
        public decimal FinalAmount => Subtotal - Discount;
    }
}
