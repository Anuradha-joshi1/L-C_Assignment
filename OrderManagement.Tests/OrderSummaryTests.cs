using OrderManagement;

namespace OrderManagement.Tests
{
    public class OrderSummaryTests
    {
        [Fact]
        public void FinalAmount_IsSubtotalMinusDiscount()
        {
            var summary = new OrderSummary(subtotal: 1000m, discount: 150m);

            Assert.Equal(850m, summary.FinalAmount);
        }

        [Fact]
        public void Constructor_StoresSubtotalAndDiscount()
        {
            var summary = new OrderSummary(subtotal: 1000m, discount: 150m);

            Assert.Equal(1000m, summary.Subtotal);
            Assert.Equal(150m, summary.Discount);
        }

        [Fact]
        public void OrderId_IsGenerated()
        {
            var summary = new OrderSummary(1000m, 0m);

            Assert.False(string.IsNullOrEmpty(summary.OrderId));
        }

        [Fact]
        public void OrderId_IsUniquePerSummary()
        {
            var first = new OrderSummary(1000m, 0m);
            var second = new OrderSummary(1000m, 0m);

            Assert.NotEqual(first.OrderId, second.OrderId);
        }
    }
}
