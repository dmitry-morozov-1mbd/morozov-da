using System;
using BankDbMorozovDA;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BankDbTestsMorozovDA
{
    [TestClass]
    public sealed class MathsTestsMorozovDA
    {
        public TestContext TestContext { get; set; }

        [TestMethod]
        [DeploymentItem("SumCasesMorozovDA.xml")]
        [DataSource("Microsoft.VisualStudio.TestTools.DataSource.XML",
            @"|DataDirectory|\SumCasesMorozovDA.xml",
            "SumCaseMorozovDA", DataAccessMethod.Sequential)]
        public void AdditionFromXmlMorozovDA()
        {
            var row = TestContext.DataRow;
            int first = Convert.ToInt32(row["FirstMorozovDA"]);
            int second = Convert.ToInt32(row["SecondMorozovDA"]);
            int expected = Convert.ToInt32(row["ExpectedMorozovDA"]);

            int actual = MathsMorozovDA.AddIntegersMorozovDA(first, second);

            TestContext.WriteLine("Числа {0} и {1}. Сумма {2}, ожидалось {3}.",
                first, second, actual, expected);
            Assert.AreEqual(expected, actual, "Сложение чисел {0} и {1}.", first, second);
        }
    }
}
