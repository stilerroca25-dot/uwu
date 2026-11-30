namespace uwu
{
    partial class Resumendematricula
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
            lbltitulo = new Label();
            lblcursosselecionados = new Label();
            lbltotaldecreditops = new Label();
            buttonconfirmarmatriucla = new Button();
            SuspendLayout();
            // 
            // lbltitulo
            // 
            lbltitulo.AutoSize = true;
            lbltitulo.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltitulo.Location = new Point(35, 9);
            lbltitulo.Name = "lbltitulo";
            lbltitulo.Size = new Size(252, 31);
            lbltitulo.TabIndex = 0;
            lbltitulo.Text = "Resumen de Matrícula";
            // 
            // lblcursosselecionados
            // 
            lblcursosselecionados.AutoSize = true;
            lblcursosselecionados.Location = new Point(35, 77);
            lblcursosselecionados.Name = "lblcursosselecionados";
            lblcursosselecionados.Size = new Size(170, 20);
            lblcursosselecionados.TabIndex = 1;
            lblcursosselecionados.Text = "Cursos Seleccionados : 0";
            // 
            // lbltotaldecreditops
            // 
            lbltotaldecreditops.AutoSize = true;
            lbltotaldecreditops.Location = new Point(35, 114);
            lbltotaldecreditops.Name = "lbltotaldecreditops";
            lbltotaldecreditops.Size = new Size(141, 20);
            lbltotaldecreditops.TabIndex = 2;
            lbltotaldecreditops.Text = "Total de Créditos : 0";
            // 
            // buttonconfirmarmatriucla
            // 
            buttonconfirmarmatriucla.Location = new Point(67, 183);
            buttonconfirmarmatriucla.Name = "buttonconfirmarmatriucla";
            buttonconfirmarmatriucla.Size = new Size(158, 29);
            buttonconfirmarmatriucla.TabIndex = 3;
            buttonconfirmarmatriucla.Text = "Confirmar Matrícula";
            buttonconfirmarmatriucla.UseVisualStyleBackColor = true;
            // 
            // Resumendematricula
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(301, 279);
            Controls.Add(buttonconfirmarmatriucla);
            Controls.Add(lbltotaldecreditops);
            Controls.Add(lblcursosselecionados);
            Controls.Add(lbltitulo);
            Name = "Resumendematricula";
            Text = "Resumendematricula";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbltitulo;
        private Label lblcursosselecionados;
        private Label lbltotaldecreditops;
        private Button buttonconfirmarmatriucla;
    }
}