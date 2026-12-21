using System.IO;
using Microsoft.VisualStudio.TestTools.UITest.Extension;
using Microsoft.VisualStudio.TestTools.UITesting;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using WpfUiTestsMorozovDA.UIMapMorozovDAClasses;

namespace WpfUiTestsMorozovDA
{
    [CodedUITest]
    public sealed class WpfCodedTestsMorozovDA
    {
        public TestContext TestContext { get; set; }

        [TestMethod]
        [DeploymentItem("SimpleWpfAppMorozovDA.exe")]
        [DeploymentItem("SimpleWpfAppMorozovDA.pdb")]
        public void CheckReadyStateMorozovDA()
        {
            var settings = Playback.PlaybackSettings;
            var wait = settings.WaitForReadyLevel;
            var matching = settings.SmartMatchOptions;
            int timeout = settings.SearchTimeout;
            try
            {
                settings.WaitForReadyLevel = WaitForReadyLevel.Disabled;
                settings.SmartMatchOptions = SmartMatchOptions.None;
                settings.SearchTimeout = 8000;
                StartAndReplayMorozovDA();
            }
            finally
            {
                settings.WaitForReadyLevel = wait;
                settings.SmartMatchOptions = matching;
                settings.SearchTimeout = timeout;
            }
        }

        private void StartAndReplayMorozovDA()
        {
            string path = Path.Combine(TestContext.DeploymentDirectory, "SimpleWpfAppMorozovDA.exe");
            using (var app = ApplicationUnderTest.Launch(path))
            {
                new UIMapMorozovDA().ReplayReadyMorozovDA();
            }
        }
    }
}
