namespace uwu
{
    partial class EstadodelSsitema
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblestadodelsistema = new Label();
            lblmatricularesgistadacorrectam3ente = new Label();
            lblcodigodeseguimiento = new Label();
            lblnota = new Label();
            buttonsalir = new Button();
            SuspendLayout();
            // 
            // lblestadodelsistema
            // 
            lblestadodelsistema.AutoSize = true;
            lblestadodelsistema.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblestadodelsistema.Location = new Point(29, 9);
            lblestadodelsistema.Name = "lblestadodelsistema";
            lblestadodelsistema.Size = new Size(214, 31);
            lblestadodelsistema.TabIndex = 0;
            lblestadodelsistema.Text = "Estado del Sistema";
            // 
            // lblmatricularesgistadacorrectam3ente
            // 
            lblmatricularesgistadacorrectam3ente.AutoSize = true;
            lblmatricularesgistadacorrectam3ente.Location = new Point(29, 60);
            lblmatricularesgistadacorrectam3ente.Name = "lblmatricularesgistadacorrectam3ente";
            lblmatricularesgistadacorrectam3ente.Size = new Size(242, 20);
            lblmatricularesgistadacorrectam3ente.TabIndex = 1;
            lblmatricularesgistadacorrectam3ente.Text = "Matricula registrada correctamente";
            // 
            // lblcodigodeseguimiento
            // 
            lblcodigodeseguimiento.AutoSize = true;
            lblcodigodeseguimiento.Location = new Point(29, 92);
            lblcodigodeseguimiento.Name = "lblcodigodeseguimiento";
            lblcodigodeseguimiento.Size = new Size(176, 20);
            lblcodigodeseguimiento.TabIndex = 2;
            lblcodigodeseguimiento.Text = "Código de seguimiento : ";
            // 
            // lblnota
            // 
            lblnota.AutoSize = true;
            lblnota.Location = new Point(29, 121);
            lblnota.Name = "lblnota";
            lblnota.Size = new Size(362, 20);
            lblnota.TabIndex = 3;
            lblnota.Text = "Nota : Veifica tus cursos y horarios antes de confirmar";
            // 
            // buttonsalir
            // 
            buttonsalir.Location = new Point(177, 198);
            buttonsalir.Name = "buttonsalir";
            buttonsalir.Size = new Size(94, 29);
            buttonsalir.TabIndex = 4;
            buttonsalir.Text = "Salir";
            buttonsalir.UseVisualStyleBackColor = true;
            // 
            // EstadodelSsitema
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(450, 268);
            Controls.Add(buttonsalir);
            Controls.Add(lblnota);
            Controls.Add(lblcodigodeseguimiento);
            Controls.Add(lblmatricularesgistadacorrectam3ente);
            Controls.Add(lblestadodelsistema);
            Name = "EstadodelSsitema";
            Text = "EstadodelSsitema";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblestadodelsistema;
        private Label lblmatricularesgistadacorrectam3ente;
        private Label lblcodigodeseguimiento;
        private Label lblnota;
        private Button buttonsalir;
    }
}