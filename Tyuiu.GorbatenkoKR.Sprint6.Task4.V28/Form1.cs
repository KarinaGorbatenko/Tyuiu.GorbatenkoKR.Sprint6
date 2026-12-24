using Tyuiu.GorbatenkoKR.Sprint6.Task4.V28.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint6.Task4.V28
{
    public partial class Form1 : Form
    {
        DataService ds = new DataService();

        public Form1()
        {
            InitializeComponent();

            button1.Click += button1_Click;
            button2.Click += button2_Click;

            textBox1.Multiline = true;
            textBox1.ScrollBars = ScrollBars.Vertical;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int start = -5;
            int stop = 5;

            double[] result = ds.GetMassFunction(start, stop);

            textBox1.Clear();
            textBox1.AppendText("X\tF(X)\r\n");
            textBox1.AppendText("----------------\r\n");

            for (int i = 0; i < result.Length; i++)
            {
                int x = start + i;

                textBox1.AppendText(
                    x + "\t" + result[i].ToString("F2") + "\r\n");
            }

            Invalidate();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            File.WriteAllText(
                "OutPutFileTask4V28.txt",
                textBox1.Text);

            MessageBox.Show("Файл успешно сохранён!");
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
        }
    }
}
