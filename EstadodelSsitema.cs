using System;
using System.Windows.Forms;

namespace uwu
{
    public partial class EstadodelSsitema : Form
    {
        public EstadodelSsitema()
        {
            InitializeComponent();
            this.Load += EstadodelSsitema_Load;
            buttonsalir.Click += Buttonsalir_Click;
        }

        private void EstadodelSsitema_Load(object? sender, EventArgs e)
        {
            if (!MatriculaContext.DatosValidos || MatriculaContext.CursosSeleccionados == 0 || string.IsNullOrEmpty(MatriculaContext.Nombre))
            {
                lblmatricularesgistadacorrectam3ente.Text = "Por favor poner los datos pedidos, verifiquelo bien, y vuelva intentarlo.";
                lblmatricularesgistadacorrectam3ente.ForeColor = System.Drawing.Color.Red;
                lblcodigodeseguimiento.Text = "Código de seguimiento : N/A";
            }
            else
            {
                lblmatricularesgistadacorrectam3ente.Text = "Matricula registrada correctamente";
                lblmatricularesgistadacorrectam3ente.ForeColor = System.Drawing.Color.Green;
                lblcodigodeseguimiento.Text = $"Código de seguimiento : {MatriculaContext.CodigoSeguimiento}";
            }
        }

        private void Buttonsalir_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}