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

        // Обработка текста
        private void buttonProcess_Click(object sender, EventArgs e)
        {
            string path = Path.Combine("C:", "DataSprint5", "InPutDataFileTask6V10.txt");
            textBoxOutput.Text = ds.CollectTextFromFile(path);
        }
    }
}
