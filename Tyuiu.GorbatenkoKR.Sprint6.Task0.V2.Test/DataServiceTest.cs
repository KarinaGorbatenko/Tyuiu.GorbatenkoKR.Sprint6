using Tyuiu.GorbatenkoKR.Sprint6.Task0.V2.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint6.Task0.V2.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        private readonly DataService ds = new DataService();

        [TestMethod]
        public void CalculateShouldReturnCorrectValue()
        {
            int x = 3;

            double expected = 6.425;

            double result = ds.Calculate(x);

            Assert.AreEqual(expected, result, 0.001);
        }
    }
}
