using System;
using System.Windows.Forms;

namespace uwu
{
    public partial class inicio : Form
    {
        public inicio()
        {
            InitializeComponent();
            this.IsMdiContainer = true;

            datosDelEstudianteToolStripMenuItem.Click += DatosDelEstudianteToolStripMenuItem_Click;
            selecciónDeCursosToolStripMenuItem.Click += SelecciónDeCursosToolStripMenuItem_Click;
            resumenDeMatrículaToolStripMenuItem.Click += ResumenDeMatrículaToolStripMenuItem_Click;
            estadoDelSistemaToolStripMenuItem.Click += EstadoDelSistemaToolStripMenuItem_Click;
            salirToolStripMenuItem.Click += SalirToolStripMenuItem_Click;
            informaciónToolStripMenuItem.Click += InformaciónToolStripMenuItem_Click;
        }

        private void AbrirFormularioHijo(Form formularioHijo)
        {
            foreach (Form hijo in this.MdiChildren)
            {
                hijo.Close();
            }

            formularioHijo.MdiParent = this;
            formularioHijo.StartPosition = FormStartPosition.CenterScreen;
            formularioHijo.Show();
        }

        private void DatosDelEstudianteToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            AbrirFormularioHijo(new DatosdelEstudiante());
        }

        private void SelecciónDeCursosToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            AbrirFormularioHijo(new Seleccióndecurasos());
        }

        private void ResumenDeMatrículaToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            AbrirFormularioHijo(new Resumendematricula());
        }

        private void EstadoDelSistemaToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            AbrirFormularioHijo(new EstadodelSsitema());
        }

        private void SalirToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            Application.Exit();
        }
        private void InformaciónToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            AbrirFormularioHijo(new informacion());
        }
    }
}