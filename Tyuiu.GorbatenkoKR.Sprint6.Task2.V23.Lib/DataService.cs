using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GorbatenkoKR.Sprint6.Task2.V23.Lib
{
    public class DataService : ISprint6Task2V23
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] results = new double[count];

            int index = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 2 * x - 2;

                // Проверка деления на ноль
                if (denominator == 0)
                {
                    results[index] = 0;
                }
                else
                {
                    // Вычисление значения функции
                    double value = 4 - 2 * x + (2 + Math.Cos(x)) / denominator;

                    // Округление до 2 знаков после запятой
                    results[index] = Math.Round(value, 2);
                }

                index++;
            }

            return results;
        }
    }
}
