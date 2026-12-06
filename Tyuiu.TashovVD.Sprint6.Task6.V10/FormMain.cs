using Tyuiu.TashovVD.Sprint6.Task6.V10.Lib;

namespace Tyuiu.TashovVD.Sprint6.Task6.V10
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        private void buttonOpen_Click(object sender, EventArgs e)
        {
            openFileDialogResult.Filter =
                "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            if (openFileDialogResult.ShowDialog() == DialogResult.OK)
            {
                textBoxIn.Text = File.ReadAllText(
                    openFileDialogResult.FileName
                );
            }
        }

        // Обработка текста
        private void buttonProcess_Click(object sender, EventArgs e)
        {
            textBoxOutput.Text = ds.CollectTextFromFile(textBoxIn.Text);
        }
    }
}
