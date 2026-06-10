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

namespace CotizadorCAESS_6376115
{
    public partial class MainWindow : Window
    {
        private const double CargoFijo = 0.685764;

        public MainWindow() => InitializeComponent();

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (TxtBloques == null || TxtTotal == null || BarraBloque == null) return;

            int kwh = (int)SliderKwh.Value;

            double b1 = Math.Min(kwh, 99) * 0.1049;
            double b2 = Math.Max(Math.Min(kwh, 199) - 99, 0) * 0.1574;
            double b3 = Math.Max(Math.Min(kwh, 499) - 199, 0) * 0.1998;
            double b4 = Math.Max(kwh - 499, 0) * 0.2313;

            double total = CargoFijo + b1 + b2 + b3 + b4;

            TxtBloques.Text = string.Format(
                "Bloque 1 (0-99):     ${0:F2}\n" +
                "Bloque 2 (100-199):  ${1:F2}\n" +
                "Bloque 3 (200-499):  ${2:F2}\n" +
                "Bloque 4 (500+):     ${3:F2}\n" +
                "Cargo fijo:          ${4:F2}",
                b1, b2, b3, b4, CargoFijo);

            TxtTotal.Text = string.Format("Total: ${0:F2}", total);

            BarraBloque.Background = kwh <= 99 ? Brushes.LightGreen :
                                     kwh <= 199 ? Brushes.Yellow :
                                     kwh <= 499 ? Brushes.Orange :
                                                  Brushes.OrangeRed;
        }
    }
}