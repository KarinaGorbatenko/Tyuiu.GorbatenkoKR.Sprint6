using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GorbatenkoKR.Sprint6.Task1.V16.Lib
{
    public class DataService : ISprint6Task1V16
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] result = new double[stopValue - startValue + 1];

            for (int i = 0; i < result.Length; i++)
            {
                double x = startValue + i;
                double denominator = x + 1.2;

                if (denominator == 0)
                {
                    result[i] = 0;
                }
                else
                {
                    result[i] = Math.Round(
                        Math.Sin(x) / denominator + Math.Cos(x) * 7 * x - 2,
                        2
                    );
                }
            }

            return result;
        }
    }
}
