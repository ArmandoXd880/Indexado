using System;
using System.IO;
using System.Windows.Forms;

namespace Indexado
{
    public partial class Form1 : Form
    {
        string archivoMaestro = "alumnos.txt";
        string archivoIndice = "indices.txt";

        public Form1()
        {
            InitializeComponent();
            ConfigurarGrid();
            CargarDatos();
        }

        private void ConfigurarGrid()
        {
            dgvDatos.ColumnCount = 3;
            dgvDatos.Columns[0].Name = "Matrícula";
            dgvDatos.Columns[1].Name = "Nombre";
            dgvDatos.Columns[2].Name = "Carrera";
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void CargarDatos()
        {
            dgvDatos.Rows.Clear();

            if (File.Exists(archivoMaestro))
            {
                string[] lineas = File.ReadAllLines(archivoMaestro);

                foreach (string linea in lineas)
                {
                    string[] datos = linea.Split(',');

                    if (datos.Length == 3)
                    {
                        dgvDatos.Rows.Add(datos[0], datos[1], datos[2]);
                    }
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMatricula.Text) || string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Faltan datos.");
                return;
            }

            if (File.Exists(archivoIndice))
            {
                string[] claves = File.ReadAllLines(archivoIndice);
                foreach (string clave in claves)
                {
                    if (clave == txtMatricula.Text)
                    {
                        MessageBox.Show("Error: Esa matrícula ya existe.");
                        return;
                    }
                }
            }


            string nuevaLineaMaestro = $"{txtMatricula.Text},{txtNombre.Text},{txtCarrera.Text}" + Environment.NewLine;
            File.AppendAllText(archivoMaestro, nuevaLineaMaestro);

            string nuevaLineaIndice = txtMatricula.Text + Environment.NewLine;
            File.AppendAllText(archivoIndice, nuevaLineaIndice);

            MessageBox.Show("Alumno registrado correctamente.");

            txtMatricula.Clear();
            txtNombre.Clear();
            txtCarrera.Clear();
            CargarDatos();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMatricula.Text))
            {
                MessageBox.Show("Escribe una matrícula para buscar.");
                return;
            }

            if (!File.Exists(archivoIndice))
            {
                MessageBox.Show("No hay datos registrados.");
                return;
            }

            string[] claves = File.ReadAllLines(archivoIndice);
            int posicion = -1;

            for (int i = 0; i < claves.Length; i++)
            {
                if (claves[i] == txtMatricula.Text)
                {
                    posicion = i;
                    break;
                }
            }

            if (posicion != -1)
            {

                string[] lineasMaestro = File.ReadAllLines(archivoMaestro);
                string lineaEncontrada = lineasMaestro[posicion];

                string[] datos = lineaEncontrada.Split(',');

                txtMatricula.Text = datos[0];
                txtNombre.Text = datos[1];
                txtCarrera.Text = datos[2];

                MessageBox.Show("Alumno encontrado.");
            }
            else
            {
                MessageBox.Show("Matrícula no encontrada.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (File.Exists(archivoMaestro))
            {
                DialogResult respuesta = MessageBox.Show("¿Borrar toda la base de datos?", "Confirmar", MessageBoxButtons.YesNo);

                if (respuesta == DialogResult.Yes)
                {
                    File.Delete(archivoMaestro);
                    File.Delete(archivoIndice);
                    CargarDatos();
                    MessageBox.Show("Archivos eliminados.");
                }
            }
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            if (!File.Exists(archivoMaestro)) return;

            FolderBrowserDialog fbd = new FolderBrowserDialog();
            fbd.Description = "Elige carpeta para guardar respaldo";

            if (fbd.ShowDialog() == DialogResult.OK)
            {
                string rutaDestino = fbd.SelectedPath;
                try
                {
                    File.Copy(archivoMaestro, Path.Combine(rutaDestino, "copia_alumnos.txt"), true);
                    File.Copy(archivoIndice, Path.Combine(rutaDestino, "copia_indices.txt"), true);
                    MessageBox.Show("Respaldo creado exitosamente.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnMover_Click(object sender, EventArgs e)
        {

            if (!File.Exists(archivoMaestro)) return;

            FolderBrowserDialog fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string rutaM = Path.Combine(fbd.SelectedPath, "alumnos.txt");
                    string rutaI = Path.Combine(fbd.SelectedPath, "indices.txt");

                    if (File.Exists(rutaM)) File.Delete(rutaM);
                    if (File.Exists(rutaI)) File.Delete(rutaI);

                    File.Move(archivoMaestro, rutaM);
                    File.Move(archivoIndice, rutaI);

                    MessageBox.Show("Archivos movidos.");
                    CargarDatos();
                }
                catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
            }
        }
    }
}