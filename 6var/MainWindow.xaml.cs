using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _6var
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DailyTextBox.TextChanged += OnInputChanged;
            DaysTextBox.TextChanged += OnInputChanged;
            NdflTextBox.TextChanged += OnInputChanged;

            Calculate();
        }

        private void OnInputChanged(object sender, RoutedEventArgs e) => Calculate();

        private void Calculate()


        {
            ErrorTextBlock.Text = "";

            if (!decimal.TryParse(DailyTextBox.Text, out var d) || d < 0)
            { ErrorTextBlock.Text = "Заработок >= 0"; return; }
            if (!int.TryParse(DaysTextBox.Text, out var days) || days <= 0)
            { ErrorTextBlock.Text = "Дней > 0"; return; }
            if (!decimal.TryParse(NdflTextBox.Text, out var n) || n < 0 || n > 100)
            { ErrorTextBlock.Text = "НДФЛ 0..100"; return; }

            var gross = d * days;
            var tax = gross * n / 100m;
            GrossTextBlock.Text = $"Начислено: {gross:N2}";
            NetTextBlock.Text = $"На руки: {gross - tax:N2}";
        }
    }
}