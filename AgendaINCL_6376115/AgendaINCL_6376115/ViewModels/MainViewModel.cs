using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Windows.Input;
using AgendaINCL_6376115.Commands;
using AgendaINCL_6376115.Models;

namespace AgendaINCL_6376115.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Contacto> Contactos { get; } = new();

        private string _nombre = "";
        public string Nombre
        {
            get => _nombre;
            set { _nombre = value; OnPropertyChanged(nameof(Nombre)); }
        }

        private string _telefono = "";
        public string Telefono
        {
            get => _telefono;
            set { _telefono = value; OnPropertyChanged(nameof(Telefono)); }
        }

        private string _categoria = "Docente";
        public string Categoria
        {
            get => _categoria;
            set { _categoria = value; OnPropertyChanged(nameof(Categoria)); }
        }

        private Contacto? _seleccionado;
        public Contacto? Seleccionado
        {
            get => _seleccionado;
            set { _seleccionado = value; OnPropertyChanged(nameof(Seleccionado)); }
        }

        public string[] Categorias { get; } =
            { "Docente", "Administrativo", "Estudiante" };

        public ICommand AgregarCommand { get; }
        public ICommand EliminarCommand { get; }

        private int _nextId = 1;
        private static readonly Regex RegexTel = new(@"^[27]\d{3}-\d{4}$");

        public MainViewModel()
        {
            AgregarCommand = new RelayCommand(
                execute: Agregar,
                canExecute: () => !string.IsNullOrWhiteSpace(Nombre)
                                  && RegexTel.IsMatch(Telefono));

            EliminarCommand = new RelayCommand(
                execute: Eliminar,
                canExecute: () => Seleccionado != null);
        }

        private void Agregar()
        {
            Contactos.Add(new Contacto
            {
                Id = _nextId++,
                Nombre = Nombre,
                Telefono = Telefono,
                Categoria = Categoria
            });
            Nombre = "";
            Telefono = "";
        }

        private void Eliminar()
        {
            if (Seleccionado != null)
                Contactos.Remove(Seleccionado);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string prop) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
    }
}