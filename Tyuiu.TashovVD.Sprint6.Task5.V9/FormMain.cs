using System.Globalization;
using Tyuiu.TashovVD.Sprint6.Task5.V9.Lib;

namespace Tyuiu.TashovVD.Sprint6.Task5.V9
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        private void buttonDone_Click(object sender, EventArgs e)
        {
            string filePath = Path.Combine("C:", "DataSprint5", "InPutDataFileTask5V9.txt");

            // Проверяем, существует ли файл
            if (!File.Exists(filePath))
            {
                MessageBox.Show($"Файл {filePath} не найден!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                double[] numbers = ds.LoadFromDataFile(filePath);

                // 1. Вывод в DataGridView
                // Настраиваем колонки, если их еще нет
                dataGridViewOutput.Columns.Clear();
                dataGridViewOutput.Columns.Add("Index", "№");
                dataGridViewOutput.Columns.Add("Value", "Значение");
                dataGridViewOutput.Rows.Clear();

                for (int i = 0; i < numbers.Length; i++)
                {
                    dataGridViewOutput.Rows.Add(i + 1, numbers[i]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при чтении файла: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
