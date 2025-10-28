using CalculatorLib;
namespace xUnitTest
{
    public class CalculatorTest
    {
        [Fact]
        public void Add_ShouldReturnCorrectResult()
        {
            var Calc=new Calculator();
            var result = Calc.Add(10, 20);
            Assert.Equal(30, result);
        }

        [Fact]
        public void Subtract_ShouldReturnCorrectResult()
        {
            var Calc = new Calculator();
            var result = Calc.Subtract(100, 20);
            Assert.Equal(80, result);
        }
    }
}