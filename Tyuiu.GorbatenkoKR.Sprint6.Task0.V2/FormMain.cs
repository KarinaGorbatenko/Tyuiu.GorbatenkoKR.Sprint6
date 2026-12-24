using Tyuiu.GorbatenkoKR.Sprint6.Task0.V2.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint6.Task0.V2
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

        private void buttonDone_Click(object sender, EventArgs e)
        {
            int x = Convert.ToInt32(textBoxX.Text);

            DataService ds = new DataService();

            double result = ds.Calculate(x);

            textBoxResult.Text = result.ToString("F3");
        }
    }
}
