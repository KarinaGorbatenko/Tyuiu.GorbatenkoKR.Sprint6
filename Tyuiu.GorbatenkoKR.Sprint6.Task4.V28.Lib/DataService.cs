using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GorbatenkoKR.Sprint6.Task4.V28.Lib
{
    public class DataService : ISprint6Task4V28
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] array = new double[len];

            for (int i = 0; i < len; i++)
            {
                double x = startValue + i;

                if (Math.Abs(x + 2.5) < 0.000001)
                {
                    array[i] = 0;
                }
                else
                {
                    array[i] = Math.Round(
                        Math.Cos(2 * x) +
                        Math.Sin(x) / (x + 2.5) +
                        2 * x, 2);
                }
            }

            return array;
        }
    }
}
