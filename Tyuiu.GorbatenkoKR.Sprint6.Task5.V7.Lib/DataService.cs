using System;
using System.IO;
using System.Linq;
using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GorbatenkoKR.Sprint6.Task5.V7.Lib
{
    public class DataService : ISprint6Task5V7
    {
        public double[] LoadFromDataFile(string path)
        {
            return File.ReadAllLines(path)
         .Select(x => double.Parse(
             x.Replace(',', '.'),
             CultureInfo.InvariantCulture))
         .Where(x => x > 5)
         .ToArray();
        }
    }
}
