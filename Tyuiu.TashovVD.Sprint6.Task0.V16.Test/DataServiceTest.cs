using Tyuiu.TashovVD.Sprint6.Task0.V16.Lib;

namespace Tyuiu.TashovVD.Sprint6.Task0.V16.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {

            double wait = 3.111;
            DataService ds = new DataService();
            double res = ds.Calculate(3);

            Assert.AreEqual(wait, res);

        }
    }
}
