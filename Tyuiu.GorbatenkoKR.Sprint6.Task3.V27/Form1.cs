using Tyuiu.GorbatenkoKR.Sprint6.Task3.V27.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint6.Task3.V27
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int[,] matrix = new int[5, 5]
{
{ 9, 13, -14, 23, 1 },
{ 15, -17, 21, 25, 23 },
{ -4, 29, -20, -10, 14 },
{ 27, 33, 12, 33, -12 },
{ 18, -9, -5, 6, 3 }
};

            DataService ds = new DataService();
            int[,] res = ds.Calculate(matrix);

            dataGridView1.Rows.Clear();
            dataGridView1.Columns.Clear();

            for (int c = 0; c < 5; c++)
                dataGridView1.Columns.Add("col" + c, "Столбец " + (c + 1));

            for (int r = 0; r < 5; r++)
            {
                dataGridView1.Rows.Add();
                for (int c = 0; c < 5; c++)
                    dataGridView1.Rows[r].Cells[c].Value = res[r, c];
            }
        }
    }
}
