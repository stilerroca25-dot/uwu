
using System;
using System.Windows.Forms;

namespace uwu
{
    public partial class DatosdelEstudiante : Form
    {
        public DatosdelEstudiante()
        {
            InitializeComponent();

            this.Load += DatosdelEstudiante_Load;
            buttonsiguiente.Click += Buttonsiguiente_Click;
        }

        private void DatosdelEstudiante_Load(object? sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            textBoxnombre.Text = MatriculaContext.Nombre;
            textBoxcodigo.Text = MatriculaContext.Codigo;
            textBoxcarrera.Text = MatriculaContext.Carrera;
            textBoxciclo.Text = MatriculaContext.Ciclo;
        }

        private void Buttonsiguiente_Click(object? sender, EventArgs e)
        {
            ValidarDatos();
        }

        private void ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(textBoxnombre.Text) ||
                string.IsNullOrWhiteSpace(textBoxcodigo.Text) ||
                string.IsNullOrWhiteSpace(textBoxcarrera.Text) ||
                string.IsNullOrWhiteSpace(textBoxciclo.Text))
            {
                MatriculaContext.DatosValidos = false;
                MostrarAdvertencia();
            }
            else
            {
                GuardarDatos();
                MatriculaContext.DatosValidos = true;
                AbrirSeleccionCursos();
            }
        }

        private void MostrarAdvertencia()
        {
            MessageBox.Show(
                "Por favor, complete todos los campos correctamente.",
                "Advertencia",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
        }

        private void GuardarDatos()
        {
            MatriculaContext.Nombre = textBoxnombre.Text.Trim();
            MatriculaContext.Codigo = textBoxcodigo.Text.Trim();
            MatriculaContext.Carrera = textBoxcarrera.Text.Trim();
            MatriculaContext.Ciclo = textBoxciclo.Text.Trim();
        }

        private void AbrirSeleccionCursos()
        {
            var padre = this.MdiParent;

            this.Close();

            if (padre is inicio formInicio)
            {
                Seleccióndecurasos frmCursos = new Seleccióndecurasos();

                frmCursos.MdiParent = formInicio;
                frmCursos.StartPosition = FormStartPosition.CenterScreen;
                frmCursos.Show();
            }
        }
    }
}
