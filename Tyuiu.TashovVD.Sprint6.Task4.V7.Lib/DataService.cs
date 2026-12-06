using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.TashovVD.Sprint6.Task4.V7.Lib
{
    public class DataService : ISprint6Task4V7
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] res = new double[Math.Abs(startValue) + Math.Abs(stopValue) + 1];
            int cnt = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                if (x == -2)
                {
                    res[cnt] = 0.0;
                }
                else
                {
                    double y = Math.Cos(x) + ((Math.Cos(x)) / (x + 2)) - 3 * x;
                    res[cnt] = Math.Round(y, 2);
                }
                cnt++; 
            }

            return res;
        }
    }
}
