using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.GorbatenkoKR.Sprint6.Task6.V4.Lib;
namespace Tyuiu.GorbatenkoKR.Sprint6.Task6.V4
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

        private void buttonOpen_Click(object sender, EventArgs e)
        {
            openFileDialogTask.Filter = "Text files (.txt)|.txt";

            if (openFileDialogTask.ShowDialog() == DialogResult.OK)
            {
                textBoxIn.Text = File.ReadAllText(
                    openFileDialogTask.FileName
                );
            }
        }
      
        private void buttonDone_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(openFileDialogTask.FileName) ||
                !File.Exists(openFileDialogTask.FileName))
                {
                    MessageBox.Show("Сначала выберите файл!");
                    return;
                }

                DataService ds = new DataService();

                textBoxOut.Text = ds.CollectTextFromFile(
                    openFileDialogTask.FileName
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
