namespace Tyuiu.TashovVD.Sprint6.Task1.V26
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            textBoxCondition = new TextBox();
            labelCondition = new Label();
            textBoxInputStart = new TextBox();
            textBoxInputEnd = new TextBox();
            buttonInfo = new Button();
            buttonDone = new Button();
            textBoxResult = new TextBox();
            labelResult = new Label();
            labelStart = new Label();
            labelEnd = new Label();
            SuspendLayout();
            // 
            // textBoxCondition
            // 
            textBoxCondition.Location = new Point(12, 46);
            textBoxCondition.Multiline = true;
            textBoxCondition.Name = "textBoxCondition";
            textBoxCondition.Size = new Size(497, 296);
            textBoxCondition.TabIndex = 0;
            textBoxCondition.Text = resources.GetString("textBoxCondition.Text");
            // 
            // labelCondition
            // 
            labelCondition.AutoSize = true;
            labelCondition.Location = new Point(12, 23);
            labelCondition.Name = "labelCondition";
            labelCondition.Size = new Size(67, 20);
            labelCondition.TabIndex = 1;
            labelCondition.Text = "Условие";
            // 
            // textBoxInputStart
            // 
            textBoxInputStart.Location = new Point(28, 389);
            textBoxInputStart.Name = "textBoxInputStart";
            textBoxInputStart.Size = new Size(106, 27);
            textBoxInputStart.TabIndex = 2;
            // 
            // textBoxInputEnd
            // 
            textBoxInputEnd.Location = new Point(140, 389);
            textBoxInputEnd.Name = "textBoxInputEnd";
            textBoxInputEnd.Size = new Size(117, 27);
            textBoxInputEnd.TabIndex = 3;
            // 
            // buttonInfo
            // 
            buttonInfo.BackColor = SystemColors.MenuHighlight;
            buttonInfo.FlatStyle = FlatStyle.Flat;
            buttonInfo.Location = new Point(275, 348);
            buttonInfo.Name = "buttonInfo";
            buttonInfo.Size = new Size(94, 68);
            buttonInfo.TabIndex = 4;
            buttonInfo.Text = "Справка";
            buttonInfo.UseVisualStyleBackColor = false;
            // 
            // buttonDone
            // 
            buttonDone.BackColor = Color.FromArgb(0, 192, 0);
            buttonDone.Location = new Point(375, 348);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(134, 68);
            buttonDone.TabIndex = 5;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = false;
            buttonDone.Click += buttonDone_Click;
            // 
            // textBoxResult
            // 
            textBoxResult.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            textBoxResult.Location = new Point(515, 76);
            textBoxResult.Multiline = true;
            textBoxResult.Name = "textBoxResult";
            textBoxResult.ScrollBars = ScrollBars.Vertical;
            textBoxResult.Size = new Size(273, 350);
            textBoxResult.TabIndex = 6;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(515, 53);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(78, 20);
            labelResult.TabIndex = 7;
            labelResult.Text = "Результат:";
            // 
            // labelStart
            // 
            labelStart.AutoSize = true;
            labelStart.Location = new Point(29, 366);
            labelStart.Name = "labelStart";
            labelStart.Size = new Size(88, 20);
            labelStart.TabIndex = 8;
            labelStart.Text = "Старт шага:";
            // 
            // labelEnd
            // 
            labelEnd.AutoSize = true;
            labelEnd.Location = new Point(140, 366);
            labelEnd.Name = "labelEnd";
            labelEnd.Size = new Size(94, 20);
            labelEnd.TabIndex = 9;
            labelEnd.Text = "Конец шага:";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelEnd);
            Controls.Add(labelStart);
            Controls.Add(labelResult);
            Controls.Add(textBoxResult);
            Controls.Add(buttonDone);
            Controls.Add(buttonInfo);
            Controls.Add(textBoxInputEnd);
            Controls.Add(textBoxInputStart);
            Controls.Add(labelCondition);
            Controls.Add(textBoxCondition);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 1 | Вариант 26 | Ташов.В.Д";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxCondition;
        private Label labelCondition;
        private TextBox textBoxInputStart;
        private TextBox textBoxInputEnd;
        private Button buttonInfo;
        private Button buttonDone;
        private TextBox textBoxResult;
        private Label labelResult;
        private Label labelStart;
        private Label labelEnd;
    }
}
