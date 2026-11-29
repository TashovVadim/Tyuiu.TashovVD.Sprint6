using Tyuiu.TashovVD.Sprint6.Task3.V16.Lib;

namespace Tyuiu.TashovVD.Sprint6.Task3.V16.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            int[,] matrix = { { 14, 1, -3, 1, 10 },
                            { 7, -3, 5, -4, 0 },
                            { -10, -19, -18,  -9, 19},
                            { -2, -2, -16, 2, -17},
                            { -16, 9, 5, -10, 16 }};

            int[,] wait = { { 14, 1, -3, 1, 10 },
                            { 7, -3, 5, -4, 0 },
                            { 0, -19, 0,  -9, 19},
                            { -2, -2, -16, 2, -17},
                            { -16, 9, 5, -10, 16 }};
            DataService ds = new DataService();
            int[,] res = ds.Calculate(matrix);
            CollectionAssert.AreEqual(res, wait);
        }
    }
}
