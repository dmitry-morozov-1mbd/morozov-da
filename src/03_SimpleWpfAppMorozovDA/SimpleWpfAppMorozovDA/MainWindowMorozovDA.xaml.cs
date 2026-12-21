using System;
using System.Windows;
using System.Windows.Threading;

namespace SimpleWpfAppMorozovDA
{
    public partial class MainWindowMorozovDA : Window
    {
        private readonly DispatcherTimer progressTimerMorozovDA = new DispatcherTimer();

        public MainWindowMorozovDA()
        {
            InitializeComponent();
            progressTimerMorozovDA.Interval = TimeSpan.FromMilliseconds(120);
            progressTimerMorozovDA.Tick += AdvanceCheckMorozovDA;
            Closed += (sender, args) => progressTimerMorozovDA.Stop();
        }

        private void StartCheckMorozovDA(object sender, RoutedEventArgs args)
        {
            progressBarMorozovDA.Value = 0;
            buttonAMorozovDA.IsEnabled = false;
            readyMorozovDA.IsChecked = false;
            readyMorozovDA.IsEnabled = false;
            statusMorozovDA.Text = "Проверка заказ-наряда…";
            progressTimerMorozovDA.Start();
        }

        private void AdvanceCheckMorozovDA(object sender, EventArgs args)
        {
            progressBarMorozovDA.Value += 200;
            if (progressBarMorozovDA.Value < progressBarMorozovDA.Maximum) return;
            progressTimerMorozovDA.Stop();
            statusMorozovDA.Text = "Проверка завершена";
            readyMorozovDA.IsEnabled = true;
            buttonAMorozovDA.IsEnabled = true;
        }
    }
}
