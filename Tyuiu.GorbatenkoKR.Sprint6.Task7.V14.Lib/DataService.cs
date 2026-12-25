using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GorbatenkoKR.Sprint6.Task7.V14.Lib
{
    public class DataService : ISprint6Task7V14
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);

            int rows = lines.Length;
            int cols = lines[0].Split(';').Length;

            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] numbers = lines[i].Split(';');
                for (int j = 0; j < cols; j++)
                {
                    int value = int.Parse(numbers[j].Trim());
                    if (i == 1 && value % 2 == 0)
                    {
                        value = 44;
                    }
                    matrix[i, j] = value;
                }
            }

            return matrix;
        }
    }
}
