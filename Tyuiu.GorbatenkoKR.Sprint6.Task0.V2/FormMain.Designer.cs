namespace Tyuiu.GorbatenkoKR.Sprint6.Task0.V2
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
            labelTask = new Label();
            textBoxX = new TextBox();
            labelX = new Label();
            labelResult = new Label();
            textBoxResult = new TextBox();
            buttonDone = new Button();
            SuspendLayout();
            // 
            // labelTask
            // 
            labelTask.AutoSize = true;
            labelTask.Location = new Point(12, 18);
            labelTask.Name = "labelTask";
            labelTask.Size = new Size(159, 20);
            labelTask.TabIndex = 0;
            labelTask.Text = "Вычисление функции";
            // 
            // textBoxX
            // 
            textBoxX.Location = new Point(83, 53);
            textBoxX.Name = "textBoxX";
            textBoxX.Size = new Size(197, 27);
            textBoxX.TabIndex = 1;
            textBoxX.Text = "3";
            // 
            // labelX
            // 
            labelX.AutoSize = true;
            labelX.Location = new Point(49, 56);
            labelX.Name = "labelX";
            labelX.Size = new Size(28, 20);
            labelX.TabIndex = 2;
            labelX.Text = "X=";
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(49, 156);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(75, 20);
            labelResult.TabIndex = 3;
            labelResult.Text = "Результат";
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(172, 149);
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ReadOnly = true;
            textBoxResult.Size = new Size(125, 27);
            textBoxResult.TabIndex = 4;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(70, 208);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(178, 29);
            buttonDone.TabIndex = 5;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += this.buttonDone_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 403);
            Controls.Add(buttonDone);
            Controls.Add(textBoxResult);
            Controls.Add(labelResult);
            Controls.Add(labelX);
            Controls.Add(textBoxX);
            Controls.Add(labelTask);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sprint 6 Task 0 ";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTask;
        private TextBox textBoxX;
        private Label labelX;
        private Label labelResult;
        private TextBox textBoxResult;
        private Button buttonDone;
    }
}
