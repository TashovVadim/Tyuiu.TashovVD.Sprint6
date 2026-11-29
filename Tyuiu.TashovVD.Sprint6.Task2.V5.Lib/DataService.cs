using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TashovVD.Sprint6.Task2.V5.Lib
{
    public class DataService : ISprint6Task2V5
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] res = new double[(stopValue - startValue) + 1];
            int count = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                if ((2 * x - 1) == 0)
                {
                    res[count] = 0;
                }
                else
                {
                    double y = ((2*x - 3) / (Math.Cos(x) - 2*x)) + 5*x - 6;
                    res[count] = Math.Round(y, 2);
                }
                count++;
            }

            return res;
        }
    }
}
