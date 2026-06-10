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

namespace RegistroINCL_6376115
{
    public partial class Form1 : Form
    {
        private BindingList<Estudiante> listaEstudiantes = new BindingList<Estudiante>();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvEstudiantes.DataSource = listaEstudiantes;

            cmbBachillerato.SelectedIndex = 0;
            cmbAño.SelectedIndex = 0;

            string ruta = Path.Combine(Application.StartupPath, "EstudiantesINCL.csv");

            if (!File.Exists(ruta)) return;

            foreach (var linea in File.ReadAllLines(ruta, Encoding.UTF8).Skip(1))
            {
                var d = linea.Split(';');
                if (d.Length == 5)
                {
                    listaEstudiantes.Add(new Estudiante { Nie = d[0], Nombres = d[1], Apellidos = d[2], Bachillerato = d[3], Año = d[4] });
                }
            }
        }
        

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNie.Text) ||
                string.IsNullOrWhiteSpace(txtNombres.Text) ||
                string.IsNullOrWhiteSpace(txtApellidos.Text))
            {
                MessageBox.Show("Por favor, llena todos los campos de texto.", "Campos Vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool nieExiste = listaEstudiantes.Any(est => est.Nie.Trim() == txtNie.Text.Trim());
            if (nieExiste)
            {
                MessageBox.Show("El NIE ingresado ya pertenece a un estudiante registrado.", "NIE Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Estudiante nuevoEstudiante = new Estudiante
            {
                Nie = txtNie.Text.Trim(),
                Nombres = txtNombres.Text.Trim(),
                Apellidos = txtApellidos.Text.Trim(),
                Bachillerato = cmbBachillerato.SelectedItem.ToString(),
                Año = cmbAño.SelectedItem.ToString()
            };

            
            listaEstudiantes.Add(nuevoEstudiante);
 
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvEstudiantes.CurrentRow != null)
            {
                Estudiante estudianteSeleccionado = (Estudiante)dgvEstudiantes.CurrentRow.DataBoundItem;

                listaEstudiantes.Remove(estudianteSeleccionado);
            }
            else
            {
                MessageBox.Show("Selecciona una fila en la tabla para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (listaEstudiantes.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.", "Tabla Vacía", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string rutaArchivo = Path.Combine(Application.StartupPath, "EstudiantesINCL.csv");

                var lineas = new System.Collections.Generic.List<string>();
                lineas.Add("NIE;Nombres;Apellidos;Bachillerato;Año"); 

                foreach (var est in listaEstudiantes)
                {
                    lineas.Add($"{est.Nie};{est.Nombres};{est.Apellidos};{est.Bachillerato};{est.Año}");
                }

                File.WriteAllLines(rutaArchivo, lineas, System.Text.Encoding.UTF8);

                MessageBox.Show($"¡Datos exportados con éxito!\nGuardado en:\n{rutaArchivo}", "Exportación Exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error al guardar: {ex.Message}", "Error de E/S", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNie.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            cmbBachillerato.SelectedIndex = 0;
            cmbAño.SelectedIndex = 0;
            txtNie.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
    
}
