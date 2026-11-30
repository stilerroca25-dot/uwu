using System;
using System.Windows.Forms;

namespace uwu
{
    public partial class Seleccióndecurasos : Form
    {
        public Seleccióndecurasos()
        {
            InitializeComponent();
            buttonsiguiente.Click += Buttonsiguiente_Click;
        }

        private void Buttonsiguiente_Click(object? sender, EventArgs e)
        {
            int cantidadCursos = 0;
            int totalCreditos = 0;

            if (checkBoxmatematicabasicva.Checked) { cantidadCursos++; totalCreditos += 4; }
            if (checkBoxintroduccionalaporgreamacion.Checked) { cantidadCursos++; totalCreditos += 4; }
            if (checkBoxcomprensionyproduccion.Checked) { cantidadCursos++; totalCreditos += 3; }

            if (cantidadCursos == 0)
            {
                MatriculaContext.DatosValidos = false;
                MessageBox.Show("Debe seleccionar al menos un curso.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MatriculaContext.CursosSeleccionados = cantidadCursos;
            MatriculaContext.TotalCreditos = totalCreditos;

            var padre = this.MdiParent;
            this.Close();

            if (padre is inicio formInicio)
            {
                Resumendematricula frmResumen = new Resumendematricula();
                frmResumen.MdiParent = formInicio;
                frmResumen.StartPosition = FormStartPosition.CenterScreen;
                frmResumen.Show();
            }
        }
    }
}