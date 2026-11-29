namespace Tyuiu.TashovVD.Sprint6.Task2.V5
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
            textBoxResult = new TextBox();
            textBoxStop = new TextBox();
            textBoxStart = new TextBox();
            labelCondition = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            buttonInfo = new Button();
            buttonDone = new Button();
            dataGridViewFunction = new DataGridView();
            ColumnData = new DataGridViewTextBoxColumn();
            ColumnResult = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction).BeginInit();
            SuspendLayout();
            // 
            // textBoxCondition
            // 
            textBoxCondition.Location = new Point(46, 63);
            textBoxCondition.Multiline = true;
            textBoxCondition.Name = "textBoxCondition";
            textBoxCondition.Size = new Size(524, 280);
            textBoxCondition.TabIndex = 0;
            textBoxCondition.Text = "Написать программу, которая выводит результаты функции F(x) при целых значениях x на промежутке [-5;5]. произвести табуляцию значений F(x) на промежутке [-5;5].\r\n";
            // 
            // textBoxResult
            // 
            textBoxResult.Location = new Point(739, 63);
            textBoxResult.Multiline = true;
            textBoxResult.Name = "textBoxResult";
            textBoxResult.Size = new Size(449, 366);
            textBoxResult.TabIndex = 1;
            // 
            // textBoxStop
            // 
            textBoxStop.Location = new Point(189, 402);
            textBoxStop.Name = "textBoxStop";
            textBoxStop.Size = new Size(125, 27);
            textBoxStop.TabIndex = 2;
            // 
            // textBoxStart
            // 
            textBoxStart.Location = new Point(46, 402);
            textBoxStart.Name = "textBoxStart";
            textBoxStart.Size = new Size(125, 27);
            textBoxStart.TabIndex = 3;
            // 
            // labelCondition
            // 
            labelCondition.AutoSize = true;
            labelCondition.Location = new Point(46, 40);
            labelCondition.Name = "labelCondition";
            labelCondition.Size = new Size(67, 20);
            labelCondition.TabIndex = 4;
            labelCondition.Text = "Условие";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(46, 379);
            label2.Name = "label2";
            label2.Size = new Size(102, 20);
            label2.TabIndex = 5;
            label2.Text = "Начало шага:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(189, 379);
            label3.Name = "label3";
            label3.RightToLeft = RightToLeft.No;
            label3.Size = new Size(94, 20);
            label3.TabIndex = 6;
            label3.Text = "Конец шага:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(739, 40);
            label4.Name = "label4";
            label4.Size = new Size(78, 20);
            label4.TabIndex = 7;
            label4.Text = "Результат:";
            // 
            // buttonInfo
            // 
            buttonInfo.BackColor = Color.FromArgb(128, 128, 255);
            buttonInfo.FlatStyle = FlatStyle.Flat;
            buttonInfo.Location = new Point(330, 365);
            buttonInfo.Name = "buttonInfo";
            buttonInfo.Size = new Size(94, 65);
            buttonInfo.TabIndex = 8;
            buttonInfo.Text = "Справка";
            buttonInfo.UseVisualStyleBackColor = false;
            // 
            // buttonDone
            // 
            buttonDone.BackColor = Color.LimeGreen;
            buttonDone.Location = new Point(430, 365);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(140, 65);
            buttonDone.TabIndex = 9;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = false;
            buttonDone.Click += buttonDone_Click;
            buttonDone.MouseDown += buttonDone_MouseDown;
            buttonDone.MouseEnter += buttonDone_MouseEnter;
            buttonDone.MouseLeave += buttonDone_MouseLeave;
            // 
            // dataGridViewFunction
            // 
            dataGridViewFunction.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFunction.Columns.AddRange(new DataGridViewColumn[] { ColumnData, ColumnResult });
            dataGridViewFunction.Location = new Point(583, 65);
            dataGridViewFunction.Name = "dataGridViewFunction";
            dataGridViewFunction.RowHeadersVisible = false;
            dataGridViewFunction.RowHeadersWidth = 51;
            dataGridViewFunction.Size = new Size(150, 365);
            dataGridViewFunction.TabIndex = 10;
            // 
            // ColumnData
            // 
            ColumnData.HeaderText = "X";
            ColumnData.MinimumWidth = 6;
            ColumnData.Name = "ColumnData";
            ColumnData.Width = 75;
            // 
            // ColumnResult
            // 
            ColumnResult.HeaderText = "F(x)";
            ColumnResult.MinimumWidth = 6;
            ColumnResult.Name = "ColumnResult";
            ColumnResult.Width = 75;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1218, 450);
            Controls.Add(dataGridViewFunction);
            Controls.Add(buttonDone);
            Controls.Add(buttonInfo);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(labelCondition);
            Controls.Add(textBoxStart);
            Controls.Add(textBoxStop);
            Controls.Add(textBoxResult);
            Controls.Add(textBoxCondition);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 2 | Вариант 5 | Ташов В.Д";
            ((System.ComponentModel.ISupportInitialize)dataGridViewFunction).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private TextBox textBoxCondition;
        private TextBox textBoxResult;
        private TextBox textBoxStop;
        private TextBox textBoxStart;
        private Label labelCondition;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button buttonInfo;
        private Button buttonDone;
        private DataGridView dataGridViewFunction;
        private DataGridViewTextBoxColumn ColumnData;
        private DataGridViewTextBoxColumn ColumnResult;
    }
}
