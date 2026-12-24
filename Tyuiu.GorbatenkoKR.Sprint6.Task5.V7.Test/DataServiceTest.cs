using Tyuiu.GorbatenkoKR.Sprint6.Task5.V7.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint6.Task5.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(path,
                    "-13\n-19\n-9,82\n13\n11,49");

                double[] result = ds.LoadFromDataFile(path);

                Assert.AreEqual(2, result.Length);
                Assert.AreEqual(13, result[0]);
                Assert.AreEqual(11.49, result[1]);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
