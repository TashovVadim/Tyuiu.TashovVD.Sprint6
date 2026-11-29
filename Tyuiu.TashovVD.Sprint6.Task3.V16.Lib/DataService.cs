using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TashovVD.Sprint6.Task3.V16.Lib
{
    public class DataService : ISprint6Task3V16
    {
        public int[,] Calculate(int[,] matrix)
        {
            int[,] res = new int[matrix.GetLength(0), matrix.GetLength(1)];
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (i == 2)
                    {
                        if (Math.Abs(matrix[i, j]) % 2 == 0) 
                        {
                            res[i, j] = 0;
                        }
                        else
                        {
                            res[i, j] = matrix[i, j];
                        }
                    }
                    else
                    {
                        res[i, j] = matrix[i, j];
                    }
                }
            }

            return res;
        }
    }
}
