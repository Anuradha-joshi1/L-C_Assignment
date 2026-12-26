using OrderManagement;

namespace OrderManagement.Tests
{
    public class DiscountCalculatorTests
    {
        [Fact]
        public void Calculate_Save10Code_ReturnsTenPercent()
        {
            var discount = DiscountCalculator.Calculate(1000m, "SAVE10");

            Assert.Equal(100m, discount);
        }

        [Fact]
        public void Calculate_Save20Code_ReturnsTwentyPercent()
        {
            var discount = DiscountCalculator.Calculate(1000m, "SAVE20");

            Assert.Equal(200m, discount);
        }

        [Fact]
        public void Calculate_WelcomeCode_ReturnsFivePercent()
        {
            var discount = DiscountCalculator.Calculate(1000m, "WELCOME");

            Assert.Equal(50m, discount);
        }

        [Theory]
        [InlineData("INVALID")]
        [InlineData("")]
        [InlineData("save10")] // case-sensitive: lowercase is not a valid code
        public void Calculate_UnknownOrInvalidCode_ReturnsZero(string code)
        {
            var discount = DiscountCalculator.Calculate(1000m, code);

            Assert.Equal(0m, discount);
        }

        [Fact]
        public void Calculate_ZeroSubtotal_ReturnsZero()
        {
            var discount = DiscountCalculator.Calculate(0m, "SAVE10");

            Assert.Equal(0m, discount);
        }
    }
}
