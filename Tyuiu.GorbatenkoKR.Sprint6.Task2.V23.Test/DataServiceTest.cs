using Tyuiu.GorbatenkoKR.Sprint6.Task2.V23.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint6.Task2.V23.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            int startValue = -5;
            int stopValue = 5;

            double[] res = ds.GetMassFunction(startValue, stopValue);

            // Проверка длины массива (11 элементов)
            Assert.AreEqual(11, res.Length);

            // Проверка конкретных значений (округление до 2 знаков)
            Assert.AreEqual(13.81, res[0], 0.01);  // x = -5
            Assert.AreEqual(0, res[6], 0.01);      // x = 1 (деление на ноль)
            Assert.AreEqual(-5.71, res[10], 0.01); // x = 5
        }
    }
}
