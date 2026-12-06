using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TashovVD.Sprint6.Task7.V9.Lib
{
    public class DataService : ISprint6Task7V9
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);

            int rows = lines.Length;

            string[][] values = lines
                .Select(line => line.Split(';'))
                .ToArray();

            int columns = values[0].Length;

            int[,] matrix = new int[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                if (values[i].Length != columns)
                {
                    throw new FormatException(
                        "Количество столбцов в строках не совпадает."
                    );
                }

                for (int j = 0; j < columns; j++)
                {
                    matrix[i, j] = int.Parse(values[i][j].Trim());
                }
            }

            if (columns < 3)
            {
                throw new FormatException(
                    "В матрице должно быть не менее трех столбцов."
                );
            }

            for (int i = 0; i < rows; i++)
            {
                if (matrix[i, 2] >= 1 && matrix[i, 2] <= 5)
                {
                    matrix[i, 2] = 7;
                }
            }

            return matrix;
        }
    }
}
