using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ReservasCostaDelSol_6376115
{
    public partial class MainWindow : Window
    {
        public MainWindow() => InitializeComponent();

        private void BtnConfirmar_Click(object sender, RoutedEventArgs e)
        {
            TxtError.Text = "";

            if (DpEntrada.SelectedDate == null || DpSalida.SelectedDate == null)
            {
                TxtError.Text = "Selecciona ambas fechas.";
                return;
            }

            DateTime entrada = DpEntrada.SelectedDate.Value;
            DateTime salida = DpSalida.SelectedDate.Value;

            if (entrada < DateTime.Today)
            {
                TxtError.Text = "La fecha de entrada no puede ser en el pasado.";
                return;
            }

            if (salida <= entrada)
            {
                TxtError.Text = "La salida debe ser después de la entrada.";
                return;
            }

            int noches = (salida - entrada).Days;
            int precio = int.Parse(((CmbHabitacion.SelectedItem as ComboBoxItem)?.Tag ?? "45").ToString());
            string hab = ((CmbHabitacion.SelectedItem as ComboBoxItem)?.Content ?? "").ToString();

            double subtotal = noches * precio;
            bool descuento = noches >= 7;
            double total = descuento ? subtotal * 0.85 : subtotal;

            string nombre = string.IsNullOrWhiteSpace(TxtNombre.Text) ? "Huésped" : TxtNombre.Text;

            TxtResumenNombre.Text = $"Huésped: {nombre}";
            TxtResumenFechas.Text = $"Del {entrada:dd/MM/yyyy} al {salida:dd/MM/yyyy}";
            TxtResumenNoches.Text = $"Noches: {noches}";
            TxtResumenHab.Text = $"Habitación: {hab}";
            TxtDescuento.Visibility = descuento ? Visibility.Visible : Visibility.Collapsed;
            TxtTotal.Text = $"${total:F2}";

            var sb = new Storyboard();

            var grow = new DoubleAnimation(1.0, 1.04, TimeSpan.FromSeconds(0.15));
            Storyboard.SetTarget(grow, TarjetaResumen);
            Storyboard.SetTargetProperty(grow, new PropertyPath("RenderTransform.ScaleX"));

            var growY = new DoubleAnimation(1.0, 1.04, TimeSpan.FromSeconds(0.15));
            Storyboard.SetTarget(growY, TarjetaResumen);
            Storyboard.SetTargetProperty(growY, new PropertyPath("RenderTransform.ScaleY"));

            var shrink = new DoubleAnimation(1.04, 1.0, TimeSpan.FromSeconds(0.15)) { BeginTime = TimeSpan.FromSeconds(0.15) };
            Storyboard.SetTarget(shrink, TarjetaResumen);
            Storyboard.SetTargetProperty(shrink, new PropertyPath("RenderTransform.ScaleX"));

            var shrinkY = new DoubleAnimation(1.04, 1.0, TimeSpan.FromSeconds(0.15)) { BeginTime = TimeSpan.FromSeconds(0.15) };
            Storyboard.SetTarget(shrinkY, TarjetaResumen);
            Storyboard.SetTargetProperty(shrinkY, new PropertyPath("RenderTransform.ScaleY"));

            sb.Children.Add(grow);
            sb.Children.Add(growY);
            sb.Children.Add(shrink);
            sb.Children.Add(shrinkY);
            sb.Begin();
        }
    }
}