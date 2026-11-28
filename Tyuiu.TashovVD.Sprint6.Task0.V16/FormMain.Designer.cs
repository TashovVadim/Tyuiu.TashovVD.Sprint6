namespace Tyuiu.TashovVD.Sprint6.Task0.V16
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
            buttonDone = new Button();
            textBoxCondition = new TextBox();
            pictureBox1 = new PictureBox();
            textBoxResult = new TextBox();
            Condition = new Label();
            Result = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(541, 397);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(118, 41);
            buttonDone.TabIndex = 0;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // textBoxCondition
            // 
            textBoxCondition.Location = new Point(35, 42);
            textBoxCondition.Multiline = true;
            textBoxCondition.Name = "textBoxCondition";
            textBoxCondition.Size = new Size(422, 243);
            textBoxCondition.TabIndex = 1;
            textBoxCondition.Text = "Дано выражение вычислить его значение при x = 3";
            textBoxCondition.TextChanged += textBoxCondition_TextChanged;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.image0;
            pictureBox1.Location = new Point(520, 147);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(123, 68);
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(518, 343);
            textBoxResult.Name = "textBoxResult";
            textBoxResult.Size = new Size(125, 27);
            textBoxResult.TabIndex = 6;
            // 
            // Condition
            // 
            Condition.AutoSize = true;
            Condition.Location = new Point(35, 19);
            Condition.Name = "Condition";
            Condition.Size = new Size(67, 20);
            Condition.TabIndex = 7;
            Condition.Text = "Условие";
            // 
            // Result
            // 
            Result.AutoSize = true;
            Result.Location = new Point(518, 320);
            Result.Name = "Result";
            Result.Size = new Size(75, 20);
            Result.TabIndex = 8;
            Result.Text = "Результат";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(683, 450);
            Controls.Add(Result);
            Controls.Add(Condition);
            Controls.Add(textBoxResult);
            Controls.Add(pictureBox1);
            Controls.Add(textBoxCondition);
            Controls.Add(buttonDone);
            Name = "FormMain";
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 0 | Вариант 16 | Ташов.В.Д";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void TextBoxInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private Button buttonDone;
        private TextBox textBoxCondition;
        private PictureBox pictureBox1;
        private TextBox textBoxResult;
        private Label Condition;
        private Label Result;
    }
}
