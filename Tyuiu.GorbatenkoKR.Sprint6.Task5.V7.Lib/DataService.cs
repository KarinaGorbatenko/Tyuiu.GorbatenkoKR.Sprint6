using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GorbatenkoKR.Sprint6.Task5.V7.Lib
{
    public class DataService : ISprint6Task5V7
    {
        public double[] LoadFromDataFile(string path)
        {
            string[] lines = File.ReadAllLines(path);

            double[] result = new double[lines.Length];

            for (int i = 0; i < lines.Length; i++)
            {
                string value = lines[i].Trim().Replace(',', '.');

                result[i] = Math.Round(
                    double.Parse(value, CultureInfo.InvariantCulture), 3);
            }

            return result;
        }
    }
}
