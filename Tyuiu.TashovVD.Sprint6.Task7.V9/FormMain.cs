using System.Text;
using Tyuiu.TashovVD.Sprint6.Task7.V9.Lib;

namespace Tyuiu.TashovVD.Sprint6.Task7.V9
{
    public partial class FormMain : Form
    {
        public string selectedFilePath;

        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        // Отображение матрицы в DataGridView
        private void ShowMatrix(DataGridView grid, int[,] matrix)
        {
            grid.Rows.Clear();
            grid.Columns.Clear();

            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);

            for (int j = 0; j < columns; j++)
            {
                grid.Columns.Add("Column" + j, (j + 1).ToString());
            }

            for (int i = 0; i < rows; i++)
            {
                object[] row = new object[columns];

                for (int j = 0; j < columns; j++)
                {
                    row[j] = matrix[i, j];
                }

                grid.Rows.Add(row);
            }
        }

        // Загрузка исходного файла
        private void buttonOpen_Click(object sender, EventArgs e)
        {
            openFileDialogTask.Filter =
                "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";

            if (openFileDialogTask.ShowDialog() == DialogResult.OK)
            {
                selectedFilePath = openFileDialogTask.FileName;

                string[] lines = File.ReadAllLines(selectedFilePath);

                int rows = lines.Length;
                int columns = lines[0].Split(';').Length;

                int[,] matrix = new int[rows, columns];

                for (int i = 0; i < rows; i++)
                {
                    string[] values = lines[i].Split(';');

                    for (int j = 0; j < columns; j++)
                    {
                        matrix[i, j] = int.Parse(values[j].Trim());
                    }
                }

                ShowMatrix(dataGridViewIn, matrix);
                dataGridViewOut.Rows.Clear();
                dataGridViewOut.Columns.Clear();
            }
        }

        // Обработка матрицы
        private void buttonProcess_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFilePath))
            {
                MessageBox.Show("Сначала загрузите файл!");
                return;
            }

            int[,] result = ds.GetMatrix(selectedFilePath);

            ShowMatrix(dataGridViewOut, result);
        }

        // Сохранение результата
        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (dataGridViewOut.Rows.Count == 0 ||
                dataGridViewOut.Columns.Count == 0)
            {
                MessageBox.Show("Сначала обработайте матрицу!");
                return;
            }

            saveFileDialogTask.Filter =
                "CSV файлы (*.csv)|*.csv";

            saveFileDialogTask.FileName = "OutPutFileTask7.csv";

            if (saveFileDialogTask.ShowDialog() == DialogResult.OK)
            {
                StringBuilder result = new StringBuilder();

                for (int i = 0; i < dataGridViewOut.Rows.Count; i++)
                {
                    string[] values = new string[dataGridViewOut.Columns.Count];

                    for (int j = 0; j < dataGridViewOut.Columns.Count; j++)
                    {
                        values[j] = dataGridViewOut.Rows[i]
                            .Cells[j].Value.ToString();
                    }

                    result.AppendLine(string.Join(";", values));
                }

                File.WriteAllText(
                    saveFileDialogTask.FileName,
                    result.ToString()
                );

                MessageBox.Show("Файл успешно сохранен!");
            }
        }


    }
}
