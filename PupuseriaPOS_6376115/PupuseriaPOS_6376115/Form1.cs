using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PupuseriaPOS_6376115
{
    public partial class Form1 : Form
    {
        private BindingList<ItemPedido> carrito = new BindingList<ItemPedido>();

        private Dictionary<string, decimal> catalogoPupusas = new Dictionary<string, decimal>
        {
            { "Pupusa de Revueltas", 1.00m },
            { "Pupusa de Queso con Loroco", 1.25m },
            { "Pupusa de Frijol con Queso", 1.00m },
            { "Pupusa de Chicharrón", 1.25m },
            { "Pupusa de Ayote", 1.25m }
        };

        private Dictionary<string, decimal> catalogoBebidas = new Dictionary<string, decimal>
        {
            { "Café de Palo", 0.75m },
            { "Chocolate Caliente", 1.00m },
            { "Soda en Lata", 1.00m },
            { "Fresco de Ensalada", 1.25m }
        };
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvPedido.DataSource = carrito;

            foreach (var pupusa in catalogoPupusas.Keys)
            {
                cmbPupusas.Items.Add(pupusa);
            }
            cmbPupusas.SelectedIndex = 0;

            foreach (var bebida in catalogoBebidas.Keys)
            {
                cmbBebidas.Items.Add(bebida);
            }
            cmbBebidas.SelectedIndex = 0;

            ActualizarTotalPantalla();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string productoSeleccionado = "";
            decimal precio = 0;

            if (rbPupusa.Checked)
            {
                productoSeleccionado = cmbPupusas.SelectedItem.ToString();
                precio = catalogoPupusas[productoSeleccionado];
            }
            else
            {
                productoSeleccionado = cmbBebidas.SelectedItem.ToString();
                precio = catalogoBebidas[productoSeleccionado];
            }

            int cantidad = (int)nudCantidad.Value;

            var itemExistente = carrito.FirstOrDefault(item => item.Producto == productoSeleccionado);

            if (itemExistente != null)
            {
                itemExistente.Cantidad += cantidad;
                dgvPedido.Refresh();
            }
            else
            {
                carrito.Add(new ItemPedido
                {
                    Producto = productoSeleccionado,
                    Cantidad = cantidad,
                    PrecioUnitario = precio
                });
            }

            nudCantidad.Value = 1;
            ActualizarTotalPantalla();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            if (carrito.Count == 0)
            {
                MessageBox.Show("No hay productos en la orden actual.", "Carrito Vacío");
                return;
            }

            decimal subtotalNeto = carrito.Sum(item => item.Subtotal);
            decimal iva = subtotalNeto * 0.13m; 
            decimal totalPagar = subtotalNeto + iva;

            StringBuilder ticket = new StringBuilder();
            ticket.AppendLine("=========================================");
            ticket.AppendLine("        PUPUSERIA LA SALVADOREÑA         ");
            ticket.AppendLine($"Fecha: {DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")}");
            ticket.AppendLine("=========================================");
            ticket.AppendLine(string.Format("{0,-35} {1,-5} {2,-6} {3,-6}", "Producto", "Cant", "P.U.", "Subt"));
            ticket.AppendLine("-----------------------------------------");

            foreach (var item in carrito)
            {
                string prodCorto = item.Producto.Length > 35 ? item.Producto.Substring(0, 20) : item.Producto;
                ticket.AppendLine(string.Format("{0,-35} {1,-5} ${2,-5:F2} ${3,-5:F2}", prodCorto, item.Cantidad, item.PrecioUnitario, item.Subtotal));
            }

            ticket.AppendLine("=========================================");
            ticket.AppendLine($"Subtotal:                      ${subtotalNeto.ToString("F2")}");
            ticket.AppendLine($"IVA (13%):                     ${iva.ToString("F2")}");
            ticket.AppendLine($"TOTAL A PAGAR:                 ${totalPagar.ToString("F2")}");
            ticket.AppendLine("=========================================");

            MessageBox.Show(ticket.ToString(), "Cuenta Cerrada", MessageBoxButtons.OK, MessageBoxIcon.Information);

            try
            {
                string nombreArchivo = $"Ticket_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}.txt";
                File.WriteAllText(Path.Combine(Application.StartupPath, nombreArchivo), ticket.ToString(), Encoding.UTF8);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se guardó el archivo de texto: {ex.Message}");
            }

            carrito.Clear();
            ActualizarTotalPantalla();
        }

        private void ActualizarTotalPantalla()
        {
            decimal totalActual = carrito.Sum(item => item.Subtotal);
            lblTotalRapido.Text = $"Total Acumulado: ${totalActual.ToString("F2")}";
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
    
     
    
