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

namespace PromediadorNotas
{
    public partial class Form1 : Form
    {
        private const decimal NOTA_MINIMA_APROBACION = 6.0m;

        private BindingList<PromedioMateria> historialPromedios = new BindingList<PromedioMateria>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvMaterias.DataSource = historialPromedios;

            cmbMateria.SelectedIndex = 0;

            string ruta = Path.Combine(Application.StartupPath, "NotasHistorico.csv");
            if (!File.Exists(ruta)) return; 

            foreach (var linea in File.ReadAllLines(ruta, System.Text.Encoding.UTF8).Skip(1))
            {
                var datos = linea.Split(';');
                if (datos.Length == 3)
                {
                    historialPromedios.Add(new PromedioMateria
                    {
                        Materia = datos[0],
                        Promedio = datos[1],
                        Estado = datos[2]
                    });
                }

            }

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            decimal p1 = nudP1.Value;
            decimal p2 = nudP2.Value;
            decimal p3 = nudP3.Value;
            decimal p4 = nudP4.Value;

            decimal promedio = (p1 + p2 + p3 + p4) / 4.0m;
            string promedioFormateado = promedio.ToString("F1");

            lblPromedio.Text = $"Promedio General: {promedioFormateado}";

            int valorBarra = (int)(promedio * 10);
            if (valorBarra > 100) valorBarra = 100;
            if (valorBarra < 0) valorBarra = 0;
            pbProgreso.Value = valorBarra;

            string estadoFinal = "";
            if (promedio >= NOTA_MINIMA_APROBACION)
            {
                estadoFinal = "APROBADO";
                lblEstado.Text = $"ESTADO: {estadoFinal}";
                lblEstado.ForeColor = Color.LimeGreen;
               
            }
            else
            {
                estadoFinal = "REPROBADO";
                lblEstado.Text = $"ESTADO: {estadoFinal}";
                lblEstado.ForeColor = Color.Crimson;

                decimal puntosFaltantes = NOTA_MINIMA_APROBACION - promedio;
                
            }

            string materiaSeleccionada = cmbMateria.SelectedItem.ToString();

            PromedioMateria nuevoRegistro = new PromedioMateria
            {
                Materia = materiaSeleccionada,
                Promedio = promedioFormateado,
                Estado = estadoFinal
            };

            historialPromedios.Add(nuevoRegistro);

            try
            {
                string ruta = Path.Combine(Application.StartupPath, "NotasHistorico.csv");
                var lineasCSV = new System.Collections.Generic.List<string>();
                
                lineasCSV.Add("Materia;Promedio;Estado"); 

                foreach (var reg in historialPromedios)
                {
                    lineasCSV.Add($"{reg.Materia};{reg.Promedio};{reg.Estado}");
                }

                File.WriteAllLines(ruta, lineasCSV, System.Text.Encoding.UTF8);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo guardar en el archivo: {ex.Message}", "Error de guardado");
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
