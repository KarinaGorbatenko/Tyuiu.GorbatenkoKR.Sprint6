using Tyuiu.GorbatenkoKR.Sprint6.Task2.V23.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint6.Task2.V23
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Считываем начало и конец диапазона из текстовых полей
                int startValue = Convert.ToInt32(textBox1.Text);
                int stopValue = Convert.ToInt32(textBox2.Text);

                // Создаем сервис и получаем массив значений
                DataService ds = new DataService();
                double[] values = ds.GetMassFunction(startValue, stopValue);

                // Очищаем таблицу перед новым выводом
                dataGridView1.Rows.Clear();

                // Если колонок нет — создаем их программно
                if (dataGridView1.Columns.Count == 0)
                {
                    dataGridView1.Columns.Add("X", "X");
                    dataGridView1.Columns.Add("F", "F(x)");
                }

                // Заполняем таблицу парами (X, F(x))
                int x = startValue;
                foreach (double val in values)
                {
                    dataGridView1.Rows.Add(x, val);
                    x++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка ввода: " + ex.Message);
            }
        }
    }
}
