using Tyuiu.TashovVD.Sprint6.Task1.V26.Lib;

namespace Tyuiu.TashovVD.Sprint6.Task1.V26.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            double[] wait = { 28.05, 22.27, 17.01, 12.35, 7.51, 0.00, 1.62, -7.03, -12.99, -17.55, -21.43};
            DataService ds = new DataService();
            double[] res = ds.GetMassFunction(-5, 5);
            CollectionAssert.AreEqual(res, wait);
        }
    }
}
