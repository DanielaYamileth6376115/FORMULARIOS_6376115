using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RemesasConversor_6376115
{
    public partial class Form1 : Form
    {
        private const decimal TASA_BTC = 0.000016m; 
        private const decimal TASA_EUR = 0.86m;   
        private const decimal TASA_GTQ = 7.61m;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbDestino.Items.Add("BTC");
            cmbDestino.Items.Add("EUR");
            cmbDestino.Items.Add("GTQ");

            cmbDestino.SelectedIndex = 0;
        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtMonto.Text, out decimal montoUsd) || montoUsd <= 0)
            {
                MessageBox.Show("Por favor, ingrese un monto en USD válido y mayor a cero.",
                                "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMonto.Focus();
                return;
            }

            string monedaDestino = cmbDestino.SelectedItem.ToString();
            decimal resultado = 0;

            switch (monedaDestino)
            {
                case "BTC":
                    resultado = montoUsd * TASA_BTC;
                    lblResultado.Text = $"Resultado: {resultado.ToString("F6")} BTC";
                    break;

                case "EUR":
                    resultado = montoUsd * TASA_EUR;
                    lblResultado.Text = $"Resultado: €{resultado.ToString("N2")} EUR";
                    break;

                case "GTQ":
                    resultado = montoUsd * TASA_GTQ;
                    lblResultado.Text = $"Resultado: Q{resultado.ToString("N2")} GTQ";
                    break;
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtMonto.Clear();
            cmbDestino.SelectedIndex = 0;
            lblResultado.Text = "Resultado: $0.00";
            txtMonto.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
    
}
