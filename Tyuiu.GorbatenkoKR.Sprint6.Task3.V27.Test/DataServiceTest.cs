using Tyuiu.GorbatenkoKR.Sprint6.Task3.V27.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint6.Task3.V27.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            // Исходная матрица 5x5 из задания
            int[,] matrix = new int[5, 5]
            {
            { 9, 13, -14, 23, 1 },
            { 15, -17, 21, 25, 23 },
            { -4, 29, -20, -10, 14 },
            { 27, 33, 12, 33, -12 },
            { 18, -9, -5, 6, 3 }
            };

            // Ожидаемый результат (4-й столбец отсортирован: -10, 6, 23, 25, 33)
            int[,] wait = new int[5, 5]
            {
            { 9, 13, -14, -10, 1 },
            { 15, -17, 21, 6, 23 },
            { -4, 29, -20, 23, 14 },
            { 27, 33, 12, 25, -12 },
            { 18, -9, -5, 33, 3 }
            };

            int[,] res = ds.Calculate(matrix);

            // Сравниваем поэлементно
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
