using SITRAMSS_6376115.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace SITRAMSS_6376115
{
    public partial class MainWindow : Window
    {
        private readonly ObservableCollection<Boleto> _boletos = new();
        private int _next = 1;

        public MainWindow()
        {
            InitializeComponent();
            ListaBoletos.ItemsSource = _boletos;

            _boletos.Add(new Boleto { Ruta = "29B", Origen = "Soyapango", Destino = "Centro", Hora = "07:15 AM", Precio = 0.25, Estado = "Disponible", QR = GenerarQR(_next++) });
            _boletos.Add(new Boleto { Ruta = "44", Origen = "Mejicanos", Destino = "Centro", Hora = "06:50 AM", Precio = 0.25, Estado = "Usado", QR = GenerarQR(_next++) });
        }

        private void BtnAgregar_Click(object sender, RoutedEventArgs e)
        {
            if (!double.TryParse(TxtPrecio.Text, out double precio)) precio = 0.25;
            var estado = (CmbEstado.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Disponible";

            _boletos.Insert(0, new Boleto
            {
                Ruta = string.IsNullOrWhiteSpace(TxtRuta.Text) ? "S/N" : TxtRuta.Text,
                Origen = string.IsNullOrWhiteSpace(TxtOrigen.Text) ? "Origen" : TxtOrigen.Text,
                Destino = string.IsNullOrWhiteSpace(TxtDestino.Text) ? "Destino" : TxtDestino.Text,
                Hora = string.IsNullOrWhiteSpace(TxtHora.Text) ? "00:00 AM" : TxtHora.Text,
                Precio = precio,
                Estado = estado,
                QR = GenerarQR(_next++)
            });

            TxtRuta.Clear(); TxtOrigen.Clear();
            TxtDestino.Clear(); TxtHora.Clear();
            TxtPrecio.Text = "0.25";
        }

        private void BtnUsar_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as Button)?.Tag is Boleto b)
                b.Estado = "Usado";
        }

        private static string GenerarQR(int id)
        {
            return (id * 7919).ToString("X8").ToUpper();
        }
    }
}