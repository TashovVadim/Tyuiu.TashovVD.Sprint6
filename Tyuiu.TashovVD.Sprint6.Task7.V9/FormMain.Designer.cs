namespace Tyuiu.TashovVD.Sprint6.Task7.V9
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
            dataGridViewOut = new DataGridView();
            buttonProcess = new Button();
            dataGridViewIn = new DataGridView();
            openFileDialogTask = new OpenFileDialog();
            saveFileDialogTask = new SaveFileDialog();
            buttonOpen = new Button();
            buttonSave = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewOut
            // 
            dataGridViewOut.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOut.Location = new Point(420, 66);
            dataGridViewOut.Name = "dataGridViewOut";
            dataGridViewOut.RowHeadersWidth = 51;
            dataGridViewOut.Size = new Size(300, 188);
            dataGridViewOut.TabIndex = 1;
            // 
            // buttonProcess
            // 
            buttonProcess.Location = new Point(236, 265);
            buttonProcess.Name = "buttonProcess";
            buttonProcess.Size = new Size(137, 74);
            buttonProcess.TabIndex = 2;
            buttonProcess.Text = "Обработать";
            buttonProcess.UseVisualStyleBackColor = true;
            buttonProcess.Click += buttonProcess_Click;
            // 
            // dataGridViewIn
            // 
            dataGridViewIn.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewIn.Location = new Point(73, 66);
            dataGridViewIn.Name = "dataGridViewIn";
            dataGridViewIn.RowHeadersWidth = 51;
            dataGridViewIn.Size = new Size(300, 188);
            dataGridViewIn.TabIndex = 3;
            // 
            // openFileDialogTask
            // 
            openFileDialogTask.FileName = "openFileDialogTask";
            // 
            // buttonOpen
            // 
            buttonOpen.Location = new Point(73, 265);
            buttonOpen.Name = "buttonOpen";
            buttonOpen.Size = new Size(157, 74);
            buttonOpen.TabIndex = 4;
            buttonOpen.Text = "Загрузить";
            buttonOpen.UseVisualStyleBackColor = true;
            buttonOpen.Click += buttonOpen_Click;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(420, 281);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(300, 63);
            buttonSave.TabIndex = 5;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonSave);
            Controls.Add(buttonOpen);
            Controls.Add(dataGridViewIn);
            Controls.Add(buttonProcess);
            Controls.Add(dataGridViewOut);
            Name = "FormMain";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridViewOut).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewIn).EndInit();
            ResumeLayout(false);
        }

        private void ButtonProcess_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private DataGridView dataGridViewOut;
        private Button buttonProcess;
        private DataGridView dataGridViewIn;
        private OpenFileDialog openFileDialogTask;
        private SaveFileDialog saveFileDialogTask;
        private Button buttonOpen;
        private Button buttonSave;
    }
}
