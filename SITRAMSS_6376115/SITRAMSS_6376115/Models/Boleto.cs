using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SITRAMSS_6376115.Models
{
    public class Boleto : INotifyPropertyChanged
    {
        public string Ruta { get; set; } = "";
        public string Origen { get; set; } = "";
        public string Destino { get; set; } = "";
        public string Hora { get; set; } = "";
        public double Precio { get; set; } = 0.25;
        public string QR { get; set; } = "";

        private string _estado = "Disponible";
        public string Estado
        {
            get => _estado;
            set { _estado = value; OnPropertyChanged(nameof(Estado)); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string p) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));
    }
}