namespace Tyuiu.TashovVD.Sprint6.Task6.V10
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
            openFileDialogResult = new OpenFileDialog();
            textBoxIn = new TextBox();
            textBoxOutput = new TextBox();
            buttonProcess = new Button();
            buttonOpen = new Button();
            SuspendLayout();
            // 
            // openFileDialogResult
            // 
            openFileDialogResult.FileName = "openFileDialogTask";
            // 
            // textBoxIn
            // 
            textBoxIn.Location = new Point(13, 47);
            textBoxIn.Multiline = true;
            textBoxIn.Name = "textBoxIn";
            textBoxIn.Size = new Size(228, 222);
            textBoxIn.TabIndex = 0;
            // 
            // textBoxOutput
            // 
            textBoxOutput.Location = new Point(264, 47);
            textBoxOutput.Multiline = true;
            textBoxOutput.Name = "textBoxOutput";
            textBoxOutput.ScrollBars = ScrollBars.Vertical;
            textBoxOutput.Size = new Size(229, 222);
            textBoxOutput.TabIndex = 1;
            // 
            // buttonProcess
            // 
            buttonProcess.Location = new Point(264, 299);
            buttonProcess.Name = "buttonProcess";
            buttonProcess.Size = new Size(229, 80);
            buttonProcess.TabIndex = 2;
            buttonProcess.Text = "Обработать текст";
            buttonProcess.UseVisualStyleBackColor = true;
            buttonProcess.Click += buttonProcess_Click;
            // 
            // buttonOpen
            // 
            buttonOpen.Location = new Point(12, 299);
            buttonOpen.Name = "buttonOpen";
            buttonOpen.Size = new Size(228, 80);
            buttonOpen.TabIndex = 3;
            buttonOpen.Text = "Открыть файл";
            buttonOpen.UseVisualStyleBackColor = true;
            buttonOpen.Click += buttonOpen_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonOpen);
            Controls.Add(buttonProcess);
            Controls.Add(textBoxOutput);
            Controls.Add(textBoxIn);
            Name = "FormMain";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        private void ButtonProcess_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private OpenFileDialog openFileDialogResult;
        private TextBox textBoxIn;
        private TextBox textBoxOutput;
        private Button buttonProcess;
        private Button buttonOpen;
    }
}
