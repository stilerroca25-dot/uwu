using System;
using System.Windows.Forms;

namespace uwu
{
    public partial class Resumendematricula : Form
    {
        public Resumendematricula()
        {
            InitializeComponent();
            this.Load += Resumendematricula_Load;
            buttonconfirmarmatriucla.Click += Buttonconfirmarmatriucla_Click;
        }

        private void Resumendematricula_Load(object? sender, EventArgs e)
        {
            lblcursosselecionados.Text = $"Cursos Seleccionados : {MatriculaContext.CursosSeleccionados}";
            lbltotaldecreditops.Text = $"Total de Créditos : {MatriculaContext.TotalCreditos}";
        }

        private void Buttonconfirmarmatriucla_Click(object? sender, EventArgs e)
        {
            if (MatriculaContext.DatosValidos && MatriculaContext.CursosSeleccionados > 0)
            {
                Random rand = new Random();
                MatriculaContext.CodigoSeguimiento = "UPN-" + rand.Next(100000, 999999).ToString();
            }

            var padre = this.MdiParent;
            this.Close();

            if (padre is inicio formInicio)
            {
                EstadodelSsitema frmEstado = new EstadodelSsitema();
                frmEstado.MdiParent = formInicio;
                frmEstado.StartPosition = FormStartPosition.CenterScreen;
                frmEstado.Show();
            }
        }
    }
}