
using System;
using System.IO;
using System.Windows.Forms;

namespace uwu
{
    public partial class informacion : Form
    {
        public informacion()
        {
            InitializeComponent();
            this.Load += informacion_Load;
        }

        private void informacion_Load(object? sender, EventArgs e)
        {
            CargarInformacion();
        }

        private void CargarInformacion()
        {
            string ruta = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "informaciontexto.txt"
            );

            if (!File.Exists(ruta))
            {
                MessageBox.Show(
                    "No se encontró el archivo de información.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            dataGridViewinformacion.Columns.Clear();
            dataGridViewinformacion.Rows.Clear();

            dataGridViewinformacion.Columns.Add("Campo", "Campo");
            dataGridViewinformacion.Columns.Add("Informacion", "Información");

            string[] lineas = File.ReadAllLines(ruta);

            foreach (string linea in lineas)
            {
                if (string.IsNullOrWhiteSpace(linea))
                    continue;

                string[] partes = linea.Split(new char[] { '=' }, 2);

                if (partes.Length == 2)
                {
                    dataGridViewinformacion.Rows.Add(
                        partes[0].Trim(),
                        partes[1].Trim()
                    );
                }
                else
                {
                    dataGridViewinformacion.Rows.Add(
                        "Información",
                        linea.Trim()
                    );
                }
            }

            dataGridViewinformacion.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridViewinformacion.ReadOnly = true;
            dataGridViewinformacion.AllowUserToAddRows = false;
        }
    }
}
