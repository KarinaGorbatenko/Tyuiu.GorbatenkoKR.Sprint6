namespace Tyuiu.GorbatenkoKR.Sprint6.Task7.V14
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonOpenFile = new Button();
            buttonDone = new Button();
            buttonSaveFile = new Button();
            buttonHelp = new Button();
            labelConditionTitle = new Label();
            labelCondition = new Label();
            labelInputTitle = new Label();
            labelOutputTitle = new Label();
            dataGridViewIn = new DataGridView();
            dataGridViewOut = new DataGridView();
            openFileDialogTask = new OpenFileDialog();
            saveFileDialogTask = new OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut).BeginInit();
            SuspendLayout();
            // 
            // buttonOpenFile
            // 
            buttonOpenFile.Location = new Point(597, 22);
            buttonOpenFile.Name = "buttonOpenFile";
            buttonOpenFile.Size = new Size(173, 53);
            buttonOpenFile.TabIndex = 0;
            buttonOpenFile.Text = "Открыть файл";
            buttonOpenFile.UseVisualStyleBackColor = true;
            buttonOpenFile.Click += buttonOpenFile_Click;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(631, 379);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(166, 69);
            buttonDone.TabIndex = 1;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // buttonSaveFile
            // 
            buttonSaveFile.Location = new Point(445, 409);
            buttonSaveFile.Name = "buttonSaveFile";
            buttonSaveFile.Size = new Size(94, 29);
            buttonSaveFile.TabIndex = 2;
            buttonSaveFile.Text = "Сохранить файл";
            buttonSaveFile.UseVisualStyleBackColor = true;
            buttonSaveFile.Click += buttonSaveFile_Click;
            // 
            // buttonHelp
            // 
            buttonHelp.Location = new Point(545, 384);
            buttonHelp.Name = "buttonHelp";
            buttonHelp.Size = new Size(80, 59);
            buttonHelp.TabIndex = 3;
            buttonHelp.Text = "?";
            buttonHelp.UseVisualStyleBackColor = true;
            buttonHelp.Click += buttonHelp_Click;
            // 
            // labelConditionTitle
            // 
            labelConditionTitle.AutoSize = true;
            labelConditionTitle.Location = new Point(32, 9);
            labelConditionTitle.Name = "labelConditionTitle";
            labelConditionTitle.Size = new Size(67, 20);
            labelConditionTitle.TabIndex = 4;
            labelConditionTitle.Text = "Условие";
            // 
            // labelCondition
            // 
            labelCondition.Location = new Point(123, 9);
            labelCondition.Name = "labelCondition";
            labelCondition.Size = new Size(318, 86);
            labelCondition.TabIndex = 5;
            labelCondition.Text = "Загрузить матрицу из InPutFileTask7V14.csv, заменить чётные элементы второй строки на 44, вывести результат и сохранить в OutPutFileTask7.csv.";
            labelCondition.Click += labelCondition_Click;
            // 
            // labelInputTitle
            // 
            labelInputTitle.AutoSize = true;
            labelInputTitle.Location = new Point(0, 167);
            labelInputTitle.Name = "labelInputTitle";
            labelInputTitle.Size = new Size(99, 20);
            labelInputTitle.TabIndex = 6;
            labelInputTitle.Text = "Ввод данных";
            // 
            // labelOutputTitle
            // 
            labelOutputTitle.AutoSize = true;
            labelOutputTitle.Location = new Point(0, 304);
            labelOutputTitle.Name = "labelOutputTitle";
            labelOutputTitle.Size = new Size(110, 20);
            labelOutputTitle.TabIndex = 7;
            labelOutputTitle.Text = "Вывод данных";
            // 
            // dataGridViewIn
            // 
            dataGridViewIn.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn.Location = new Point(123, 114);
            dataGridViewIn.Name = "dataGridViewIn";
            dataGridViewIn.RowHeadersWidth = 51;
            dataGridViewIn.Size = new Size(287, 117);
            dataGridViewIn.TabIndex = 8;
            // 
            // dataGridViewOut
            // 
            dataGridViewOut.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut.Location = new Point(123, 270);
            dataGridViewOut.Name = "dataGridViewOut";
            dataGridViewOut.RowHeadersWidth = 51;
            dataGridViewOut.Size = new Size(287, 104);
            dataGridViewOut.TabIndex = 9;
            // 
            // openFileDialogTask
            // 
            openFileDialogTask.FileName = "openFileDialogTask";
            // 
            // saveFileDialogTask
            // 
            saveFileDialogTask.FileName = "saveFileDialogTask";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridViewOut);
            Controls.Add(dataGridViewIn);
            Controls.Add(labelOutputTitle);
            Controls.Add(labelInputTitle);
            Controls.Add(labelCondition);
            Controls.Add(labelConditionTitle);
            Controls.Add(buttonHelp);
            Controls.Add(buttonSaveFile);
            Controls.Add(buttonDone);
            Controls.Add(buttonOpenFile);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 7 | Вариант 14 | Горбатенко К. Р.";
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonOpenFile;
        private Button buttonDone;
        private Button buttonSaveFile;
        private Button buttonHelp;
        private Label labelConditionTitle;
        private Label labelCondition;
        private Label labelInputTitle;
        private Label labelOutputTitle;
        private DataGridView dataGridViewIn;
        private DataGridView dataGridViewOut;
        private OpenFileDialog openFileDialogTask;
        private OpenFileDialog saveFileDialogTask;
    }
}
