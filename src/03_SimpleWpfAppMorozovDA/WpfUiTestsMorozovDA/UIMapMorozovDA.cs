using System.Drawing;
using System.Windows.Input;
using Microsoft.VisualStudio.TestTools.UITesting;
using Microsoft.VisualStudio.TestTools.UITesting.WpfControls;
using Microsoft.VisualStudio.TestTools.UITesting.WinControls;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Mouse = Microsoft.VisualStudio.TestTools.UITesting.Mouse;
using Keyboard = Microsoft.VisualStudio.TestTools.UITesting.Keyboard;
using MouseButtons = System.Windows.Forms.MouseButtons;

namespace WpfUiTestsMorozovDA.UIMapMorozovDAClasses
{
    public partial class UIMapMorozovDA
    {
        public UIMapMorozovDA()
        {
            var runCheckMorozovDA = this.OrderWindowMorozovDA.RunCheckMorozovDA;
            runCheckMorozovDA.SearchProperties[WpfButton.PropertyNames.AutomationId] = "buttonAMorozovDA";
        }

        public void ReplayReadyMorozovDA()
        {
            #region Variable Declarations
            WpfButton runCheckMorozovDA = this.OrderWindowMorozovDA.RunCheckMorozovDA;
            WpfCheckBox acceptStatusMorozovDA = this.OrderWindowMorozovDA.AcceptStatusMorozovDA;
            WinButton closeFrameMorozovDA = this.FrameWindowMorozovDA.CloseFrameMorozovDA;
            #endregion

            // Щелкните "Начать проверку" кнопка
            Mouse.Click(runCheckMorozovDA, new Point(118, 27));

            // Выбор "Подтвердить результат" флажок
            Assert.IsTrue(acceptStatusMorozovDA.WaitForControlEnabled(30000),
                "Флажок готовности не включился за 30 секунд.");
            acceptStatusMorozovDA.Checked = this.SimpleAppTestMorozovParams.AcceptStatusMorozovDAChecked;
            Assert.IsTrue(acceptStatusMorozovDA.Checked, "Готовность не подтверждена.");

            // Щелкните "Закрыть" кнопка
            Mouse.Click(closeFrameMorozovDA, new Point(34, 21));
        }
    }
}
