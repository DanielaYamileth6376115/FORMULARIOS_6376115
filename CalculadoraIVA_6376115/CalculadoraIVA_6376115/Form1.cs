using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CalculadoraIVA_6376115
{
    public partial class Form1 : Form
    {
        private const decimal PORCENTAJE_IVA = 0.13m;

        private readonly CultureInfo culturaSV = new CultureInfo("es-SV");
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            decimal montoIngresado = nudMonto.Value;
            decimal subtotal = 0;
            decimal iva = 0;
            decimal total = 0;

            if (montoIngresado <= 0)
            {
                MessageBox.Show("Por favor, ingrese un monto mayor a cero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (chkExonerado.Checked)
            {
                subtotal = montoIngresado;
                iva = 0;
                total = montoIngresado;
            }
            else
            {
                if (rbSinIVA.Checked)
                {
                    subtotal = montoIngresado;
                    iva = subtotal * PORCENTAJE_IVA;
                    total = subtotal + iva;
                }
                else if (rbConIVA.Checked)
                {
                    total = montoIngresado;
                    subtotal = total / (1 + PORCENTAJE_IVA); 
                    iva = total - subtotal;
                }
            }

            lblSubtotal.Text = $"Subtotal: {subtotal.ToString("C", culturaSV)}";
            lblIVA.Text = $"IVA (13%): {iva.ToString("C", culturaSV)}";
            lblTotal.Text = $"Total: {total.ToString("C", culturaSV)}";
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
