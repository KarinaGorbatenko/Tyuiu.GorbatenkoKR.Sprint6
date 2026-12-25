using Tyuiu.GorbatenkoKR.Sprint6.Task7.V14.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint6.Task7.V14.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        private readonly DataService ds = new DataService();

        [TestMethod]
        public void ValidGetMatrix()
        {
            string path = Path.Combine(
                Path.GetTempPath(), "test.csv");

            File.WriteAllText(path,
                "1;2;3\n4;5;6\n7;8;9");

            int[,] expected =
            {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
        };

            int[,] actual = ds.GetMatrix(path);

            CollectionAssert.AreEqual(
                expected.Cast<int>().ToArray(),
                actual.Cast<int>().ToArray());

            File.Delete(path);
        }
    }
}

