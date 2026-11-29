using Tyuiu.TashovVD.Sprint6.Task2.V5.Lib;

namespace Tyuiu.TashovVD.Sprint6.Task2.V5.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            double[] wait = {-32.26, -27.5, -22.8, -17.95, -12.97, -9, -0.31, 3.77, 8.57, 13.42, 18.28};
            DataService ds = new DataService();
            double[] res = ds.GetMassFunction(-5, 5);
            CollectionAssert.AreEqual(res, wait);
        }
    }
}
