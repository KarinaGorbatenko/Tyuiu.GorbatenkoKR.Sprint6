using Tyuiu.GorbatenkoKR.Sprint6.Task4.V28.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint6.Task4.V28.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            int start = -5;
            int stop = 5;

            double[] result = ds.GetMassFunction(start, stop);

            Assert.AreEqual(11, result.Length);
        }
    }
}
