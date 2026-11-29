namespace Tyuiu.TashovVD.Sprint6.Task3.V16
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
            textBoxCondition = new TextBox();
            buttonDone = new Button();
            labelCondition = new Label();
            dataGridViewFunction = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction).BeginInit();
            SuspendLayout();
            // 
            // textBoxCondition
            // 
            textBoxCondition.Location = new Point(24, 64);
            textBoxCondition.Multiline = true;
            textBoxCondition.Name = "textBoxCondition";
            textBoxCondition.Size = new Size(362, 279);
            textBoxCondition.TabIndex = 1;
            textBoxCondition.Text = "Дан массив 5 на 5 элементов. Заменить четные значения в третьей строке на 0.\r\n\r\nРезультат вывести в DataGridView.";
            // 
            // buttonDone
            // 
            buttonDone.BackColor = SystemColors.ControlLight;
            buttonDone.Location = new Point(713, 366);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(111, 43);
            buttonDone.TabIndex = 10;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = false;
            buttonDone.Click += buttonDone_Click;
            // 
            // labelCondition
            // 
            labelCondition.AutoSize = true;
            labelCondition.Location = new Point(25, 41);
            labelCondition.Name = "labelCondition";
            labelCondition.Size = new Size(67, 20);
            labelCondition.TabIndex = 17;
            labelCondition.Text = "Условие";
            // 
            // dataGridViewFunction
            // 
            dataGridViewFunction.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction.Location = new Point(409, 64);
            dataGridViewFunction.Name = "dataGridViewFunction";
            dataGridViewFunction.RowHeadersVisible = false;
            dataGridViewFunction.RowHeadersWidth = 51;
            dataGridViewFunction.Size = new Size(415, 279);
            dataGridViewFunction.TabIndex = 18;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(852, 450);
            Controls.Add(dataGridViewFunction);
            Controls.Add(labelCondition);
            Controls.Add(buttonDone);
            Controls.Add(textBoxCondition);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 2 | Вариант 5 | Ташов В.Д";
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxCondition;
        private Button buttonDone;
        private Label labelCondition;
        private DataGridView dataGridViewFunction;
    }
}
