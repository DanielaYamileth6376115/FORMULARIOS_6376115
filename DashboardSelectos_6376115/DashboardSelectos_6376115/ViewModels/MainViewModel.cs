using DashboardSelectos.Models;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DashboardSelectos_6376115.ViewModels
{
    public class MainViewModel
    {
        public List<Sucursal> Sucursales { get; }

        public double TotalVentas { get; }
        public double TicketPromedio { get; }
        public string SucursalTop { get; }

        public ISeries[] Series { get; }
        public Axis[] EjeX { get; }

        public MainViewModel()
        {
            Sucursales = new List<Sucursal>
            {
                new Sucursal { Nombre="Santa Ana",   Ventas=48200, Tickets=1820 },
                new Sucursal { Nombre="Metrocentro", Ventas=72400, Tickets=2640 },
                new Sucursal { Nombre="Multiplaza",  Ventas=65100, Tickets=2210 },
                new Sucursal { Nombre="Soyapango",   Ventas=39800, Tickets=1530 },
                new Sucursal { Nombre="Santa Tecla", Ventas=55600, Tickets=1990 },
            };

            TotalVentas = Sucursales.Sum(s => s.Ventas);
            TicketPromedio = TotalVentas / Sucursales.Count;
            SucursalTop = Sucursales.OrderByDescending(s => s.Ventas).First().Nombre;

            Series = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Values = Sucursales.Select(s => s.Ventas).ToArray(),
                    Fill   = new LiveChartsCore.SkiaSharpView.Painting.SolidColorPaint(
                                 SkiaSharp.SKColor.Parse("#C8102E"))
                }
            };

            EjeX = new Axis[]
            {
                new Axis
                {
                    Labels = Sucursales.Select(s => s.Nombre).ToArray()
                }
            };
        }
    }
}