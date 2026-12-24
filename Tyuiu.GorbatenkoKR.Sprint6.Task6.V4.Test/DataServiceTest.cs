using Tyuiu.GorbatenkoKR.Sprint6.Task6.V4.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint6.Task6.V4.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        private readonly DataService ds = new DataService();

        [TestMethod]
        public void CollectTextFromFile_ValidData()
        {
            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(path,
                    "SnBC dYG uaykejdLj iC HlidZPHKeLLU");

                string result = ds.CollectTextFromFile(path);

                Assert.AreEqual("SnBC", result);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void CollectTextFromFile_UpperCaseN()
        {
            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(path, "MNRjtbh cuJ MGeh");

                string result = ds.CollectTextFromFile(path);

                Assert.AreEqual("MNRjtbh", result);
            }
            finally
            {
                File.Delete(path);
            }
        }

        [TestMethod]
        public void CollectTextFromFile_NoN()
        {
            string path = Path.GetTempFileName();

            try
            {
                File.WriteAllText(path, "cat dog house");

                string result = ds.CollectTextFromFile(path);

                Assert.AreEqual("", result);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
