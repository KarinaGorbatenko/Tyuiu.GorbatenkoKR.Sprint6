using Tyuiu.GorbatenkoKR.Sprint6.Task1.V16.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint6.Task1.V16.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();

            double[] res = ds.GetMassFunction(-5, 5);

            double[] wait = { -12.18, 16.03, 18.87, 4.96, -9.99,
                  -2.00, 2.16, -7.54, -22.76, -20.45, 7.77 };

            CollectionAssert.AreEqual(wait, res);
        }
    }
}
