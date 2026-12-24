using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GorbatenkoKR.Sprint6.Task3.V27.Lib
{
    public class DataService : ISprint6Task3V27
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0); // Получаем количество строк (5)
            int col = 3; // Индекс 4-го столбца (0, 1, 2, 3)

            // Простая сортировка пузырьком только для 4-го столбца
            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = 0; j < rows - i - 1; j++)
                {
                    if (matrix[j, col] > matrix[j + 1, col])
                    {
                        // Меняем местами элементы в 4-м столбце
                        int temp = matrix[j, col];
                        matrix[j, col] = matrix[j + 1, col];
                        matrix[j + 1, col] = temp;
                    }
                }
            }

            return matrix;
        }
    }
}
