using System;
using System.Globalization;
using System.IO;
using Microsoft.VisualStudio.TestTools.UITesting;
using Microsoft.VisualStudio.TestTools.UITesting.WinControls;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using CalculatorUiTestsMorozovDA.UIMapMorozovDAClasses;

namespace CalculatorUiTestsMorozovDA
{
    [CodedUITest]
    public sealed class CalculatorCodedTestsMorozovDA
    {
        public TestContext TestContext { get; set; }

        [TestMethod]
        [DeploymentItem("ClassicCalculatorMorozovDA", "ClassicCalculatorMorozovDA")]
        [DeploymentItem("AdditionCasesMorozovDA.csv")]
        [DataSource("Microsoft.VisualStudio.TestTools.DataSource.CSV",
            @"|DataDirectory|\AdditionCasesMorozovDA.csv", "AdditionCasesMorozovDA#csv", DataAccessMethod.Sequential)]
        public void AddFromCsvMorozovDA()
        {
            string path = Path.Combine(TestContext.DeploymentDirectory, "ClassicCalculatorMorozovDA", "win32calc.exe");
            using (var app = ApplicationUnderTest.Launch(path))
            {
                var map = new UIMapMorozovDA();
                int a = Convert.ToInt32(TestContext.DataRow["FirstMorozovDA"], CultureInfo.InvariantCulture);
                int b = Convert.ToInt32(TestContext.DataRow["SecondMorozovDA"], CultureInfo.InvariantCulture);
                string expected = Convert.ToString(TestContext.DataRow["ExpectedMorozovDA"], CultureInfo.InvariantCulture);
                var firstHost = map.CalculatorWindowMorozovDA.FirstHostMorozovDA;
                var secondHost = map.CalculatorWindowMorozovDA.SecondHostMorozovDA;
                firstHost.SearchProperties[WinWindow.PropertyNames.ControlId] = (130 + a).ToString();
                secondHost.SearchProperties[WinWindow.PropertyNames.ControlId] = (130 + b).ToString();
                firstHost.FirstDigitMorozovDA.SearchProperties[WinButton.PropertyNames.Name] = a.ToString();
                secondHost.SecondDigitMorozovDA.SearchProperties[WinButton.PropertyNames.Name] = b.ToString();
                map.ValidateSumMorozovExpectedValues.ExpectedSumMorozovDA = expected;
                map.AddNumbersMorozov();
                map.ValidateSumMorozov();
                TestContext.WriteLine("{0} + {1} = {2}", a, b, map.CalculatorWindowMorozovDA.DisplayHostMorozovDA.DisplayTextMorozovDA.DisplayText);
            }
        }
    }
}
