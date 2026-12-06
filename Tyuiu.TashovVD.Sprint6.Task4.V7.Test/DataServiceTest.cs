using Tyuiu.TashovVD.Sprint6.Task4.V7.Lib;

namespace Tyuiu.TashovVD.Sprint6.Task4.V7.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            double[] wait = {15.19, 11.67, 9.00, 0.00, 4.08, 1.50, -2.28, -6.52, -10.19, -12.76, 0.00};
            DataService ds = new DataService();
            double[] res = ds.GetMassFunction(-5, 5);
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
