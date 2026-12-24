using Tyuiu.GorbatenkoKR.Sprint6.Task5.V7.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint6.Task5.V7
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void button1_Click(object sender, EventArgs e)
        {
            string path = System.IO.Path.Combine(
Application.StartupPath,
"InPutFileTask5V7.txt");

            // Создаём файл автоматически, если его нет
            if (!System.IO.File.Exists(path))
            {
                string data =
                    "-13\n-19\n-9.82\n13\n11.49\n-9.71\n3.36\n10\n14.52\n16\n" +
                    "13.66\n0.48\n4.13\n-0.11\n19\n-17.36\n11\n11.28\n-12\n-12.35";

                System.IO.File.WriteAllText(path, data);
            }

            DataService ds = new DataService();

            double[] numbers = ds.LoadFromDataFile(path);

            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add("Value", "Числа больше 5");

            foreach (double number in numbers)
            {
                if (number > 5)
                {
                    dataGridView1.Rows.Add(number.ToString("F3"));
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Задание выполнено!");
        }
    }
}
