using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Tyuiu.GorbatenkoKR.Sprint6.Task7.V14.Lib;

namespace Tyuiu.GorbatenkoKR.Sprint6.Task7.V14
{
    public partial class FormMain : Form
    {
        private readonly DataService ds = new DataService();
        private string openFilePath = string.Empty;
        private int rows;
        private int columns;

        public FormMain()
        {
            InitializeComponent();
            openFileDialogTask.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            saveFileDialogTask.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
            buttonDone.Enabled = false;
            buttonSaveFile.Enabled = false;
        }

        private void buttonOpenFile_Click(object sender, EventArgs e)
        {
            if (openFileDialogTask.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            openFilePath = openFileDialogTask.FileName;
            int[,] sourceMatrix = ReadMatrixForView(openFilePath);

            ConfigureGrid(dataGridViewIn, rows, columns);
            ConfigureGrid(dataGridViewOut, rows, columns);
            FillGrid(dataGridViewIn, sourceMatrix);

            buttonDone.Enabled = true;
            buttonSaveFile.Enabled = false;
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(openFilePath))
            {
                return;
            }

            int[,] resultMatrix = ds.GetMatrix(openFilePath);
            FillGrid(dataGridViewOut, resultMatrix);
            buttonSaveFile.Enabled = true;
        }

        private void buttonSaveFile_Click(object sender, EventArgs e)
        {
            saveFileDialogTask.FileName = "OutPutFileTask7.csv";
            if (saveFileDialogTask.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            var sb = new StringBuilder();
            for (int r = 0; r < dataGridViewOut.RowCount; r++)
            {
                for (int c = 0; c < dataGridViewOut.ColumnCount; c++)
                {
                    if (c > 0)
                    {
                        sb.Append(';');
                    }
                    sb.Append(dataGridViewOut.Rows[r].Cells[c].Value);
                }
                sb.AppendLine();
            }

            File.WriteAllText(saveFileDialogTask.FileName, sb.ToString(), Encoding.UTF8);
        }

        private void buttonHelp_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Спринт 6 | Таск 7 | Вариант 14\nВыполнила: Горбатенко К. Р.",
                "Справка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private int[,] ReadMatrixForView(string path)
        {
            string fileData = File.ReadAllText(path).Replace('\n', '\r');
            string[] lines = fileData.Split(new[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            rows = lines.Length;
            columns = lines[0].Split(';').Length;
            int[,] matrix = new int[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                string[] parts = lines[r].Split(';');
                for (int c = 0; c < columns; c++)
                {
                    matrix[r, c] = Convert.ToInt32(parts[c].Trim());
                }
            }

            return matrix;
        }

        private static void ConfigureGrid(DataGridView grid, int rowCount, int colCount)
        {
            grid.ColumnCount = colCount;
            grid.RowCount = rowCount;
            grid.AllowUserToAddRows = false;
            for (int c = 0; c < colCount; c++)
            {
                grid.Columns[c].Width = 40;
            }
        }

        private static void FillGrid(DataGridView grid, int[,] matrix)
        {
            for (int r = 0; r < matrix.GetLength(0); r++)
            {
                for (int c = 0; c < matrix.GetLength(1); c++)
                {
                    grid.Rows[r].Cells[c].Value = matrix[r, c];
                }
            }
        }
        private void labelCondition_Click(object sender, EventArgs e)
        {
        }

    }
}
