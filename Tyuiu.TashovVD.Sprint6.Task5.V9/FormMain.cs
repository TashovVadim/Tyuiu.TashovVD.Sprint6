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
                // Читаем все строки из файла
                string[] lines = File.ReadAllLines(filePath);
                List<double> numbers = new List<double>();

                // Культура для корректного парсинга чисел с запятой (например, -9,82)
                var culture = CultureInfo.GetCultureInfo("ru-RU");

                // Парсим строки в числа, игнорируя пустые строки
                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    if (double.TryParse(line.Trim(), NumberStyles.Any, culture, out double num))
                    {
                        numbers.Add(num);
                    }
                }

                // 1. Вывод в DataGridView
                // Настраиваем колонки, если их еще нет
                dataGridViewOutput.Columns.Clear();
                dataGridViewOutput.Columns.Add("Index", "№");
                dataGridViewOutput.Columns.Add("Value", "Значение");
                dataGridViewOutput.Rows.Clear();

                for (int i = 0; i < numbers.Count; i++)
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
