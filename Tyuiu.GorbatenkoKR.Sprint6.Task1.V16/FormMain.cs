
using Tyuiu.GorbatenkoKR.Sprint6.Task1.V16.Lib;

namespace Tyuiu.GorbatenkoKR.Sprint6.Task1.V16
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
            DataService ds = new DataService();

            double[] values = ds.GetMassFunction(-5, 5);

            textBox1.Clear();

            for (int i = 0; i < values.Length; i++)
            {
                textBox1.AppendText(
                    $"x = {i - 5}   F(x) = {values[i]:F2}" +
                    Environment.NewLine
                );
            }
        }
    }
}
