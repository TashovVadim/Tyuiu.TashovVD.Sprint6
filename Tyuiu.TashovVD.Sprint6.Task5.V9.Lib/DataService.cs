using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TashovVD.Sprint6.Task5.V9.Lib
{
    public class DataService : ISprint6Task5V9
    {
        public double[] LoadFromDataFile(string path)
        {
            // Читаем все строки из файла
            string[] lines = File.ReadAllLines(path);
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

            return numbers.ToArray();
        }
    }
}
