using Tyuiu.TashovVD.Sprint6.Task4.V7.Lib;

namespace Tyuiu.TashovVD.Sprint6.Task4.V7
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds = new DataService();
        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            textBoxOutput.Clear();

            string filePath = Path.Combine("C:", "DataSprint5", "OutPutFileTask4V7.txt");

            using (StreamWriter writer = new StreamWriter(filePath))
            {
                writer.WriteLine("Табулирование функции F(x) = cos(x) + cos(x)/(x+2) - 3x");
                writer.WriteLine("-------------------------------------------------------");
                writer.WriteLine("|   x   |   F(x)   |");
                writer.WriteLine("-------------------------------------------------------");
                double[] res = ds.GetMassFunction(-5, 5);
                int cnt = 0;
                for (double x = -5; x <= 5; x += 1)
                {
                    double y = res[cnt];

                    // Вывод в TextBox
                    string line = $"x = {x,3} | F(x) = {y,6}";
                    textBoxOutput.AppendText(line + Environment.NewLine);

                    // Запись в файл
                    writer.WriteLine(line);
                    cnt++;
                }
            }

            MessageBox.Show($"Расчет завершен. Данные сохранены в файл:\n{Path.GetFullPath(filePath)}",
            "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

    }
}