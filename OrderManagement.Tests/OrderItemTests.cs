using OrderManagement;

namespace OrderManagement.Tests
{
    public class OrderItemTests
    {
        [Fact]
        public void LineTotal_IsPriceTimesQuantity()
        {
            var item = new OrderItem { Price = 250m, Quantity = 3 };

            Assert.Equal(750m, item.LineTotal);
        }

        [Theory]
        [InlineData(10, 100, true)]   // valid
        [InlineData(0, 100, false)]   // zero quantity
        [InlineData(5, 0, false)]     // zero price
        [InlineData(-1, 100, false)]  // negative quantity
        public void HasValidDetails_DependsOnQuantityAndPrice(int quantity, decimal price, bool expected)
        {
            var item = new OrderItem { Quantity = quantity, Price = price };

            Assert.Equal(expected, item.HasValidDetails);
        }

        [Theory]
        [InlineData(2, 5, true)]   // enough stock
        [InlineData(5, 5, true)]   // exactly enough
        [InlineData(6, 5, false)]  // not enough
        public void HasSufficientStock_ComparesQuantityToStock(int quantity, int stock, bool expected)
        {
            var item = new OrderItem { Quantity = quantity, AvailableStock = stock };

            Assert.Equal(expected, item.HasSufficientStock);
        }

        [Fact]
        public void ReduceStock_DecreasesAvailableStockByQuantity()
        {
            var item = new OrderItem { Quantity = 3, AvailableStock = 10 };

            item.ReduceStock();

            Assert.Equal(7, item.AvailableStock);
        }
    }
}
