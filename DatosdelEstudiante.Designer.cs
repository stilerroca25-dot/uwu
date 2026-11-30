namespace uwu
{
    partial class DatosdelEstudiante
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
            lblnombre = new Label();
            lblcodigo = new Label();
            lblcarrera = new Label();
            lblciclo = new Label();
            textBoxnombre = new TextBox();
            textBoxcodigo = new TextBox();
            textBoxcarrera = new TextBox();
            textBoxciclo = new TextBox();
            buttonsiguiente = new Button();
            SuspendLayout();
            // 
            // lbltitulo
            // 
            lbltitulo.AutoSize = true;
            lbltitulo.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbltitulo.Location = new Point(143, 9);
            lbltitulo.Name = "lbltitulo";
            lbltitulo.Size = new Size(234, 31);
            lbltitulo.TabIndex = 0;
            lbltitulo.Text = "Datos del Estudiante";
            // 
            // lblnombre
            // 
            lblnombre.AutoSize = true;
            lblnombre.Location = new Point(49, 72);
            lblnombre.Name = "lblnombre";
            lblnombre.Size = new Size(71, 20);
            lblnombre.TabIndex = 1;
            lblnombre.Text = "Nombre :";
            // 
            // lblcodigo
            // 
            lblcodigo.AutoSize = true;
            lblcodigo.Location = new Point(49, 112);
            lblcodigo.Name = "lblcodigo";
            lblcodigo.Size = new Size(65, 20);
            lblcodigo.TabIndex = 2;
            lblcodigo.Text = "Código :";
            // 
            // lblcarrera
            // 
            lblcarrera.AutoSize = true;
            lblcarrera.Location = new Point(290, 72);
            lblcarrera.Name = "lblcarrera";
            lblcarrera.Size = new Size(64, 20);
            lblcarrera.TabIndex = 3;
            lblcarrera.Text = "Carrera :";
            // 
            // lblciclo
            // 
            lblciclo.AutoSize = true;
            lblciclo.Location = new Point(290, 112);
            lblciclo.Name = "lblciclo";
            lblciclo.Size = new Size(49, 20);
            lblciclo.TabIndex = 4;
            lblciclo.Text = "Ciclo :";
            // 
            // textBoxnombre
            // 
            textBoxnombre.Location = new Point(126, 65);
            textBoxnombre.Name = "textBoxnombre";
            textBoxnombre.Size = new Size(125, 27);
            textBoxnombre.TabIndex = 5;
            // 
            // textBoxcodigo
            // 
            textBoxcodigo.Location = new Point(126, 109);
            textBoxcodigo.Name = "textBoxcodigo";
            textBoxcodigo.Size = new Size(125, 27);
            textBoxcodigo.TabIndex = 6;
            // 
            // textBoxcarrera
            // 
            textBoxcarrera.Location = new Point(360, 65);
            textBoxcarrera.Name = "textBoxcarrera";
            textBoxcarrera.Size = new Size(125, 27);
            textBoxcarrera.TabIndex = 7;
            // 
            // textBoxciclo
            // 
            textBoxciclo.Location = new Point(360, 109);
            textBoxciclo.Name = "textBoxciclo";
            textBoxciclo.Size = new Size(125, 27);
            textBoxciclo.TabIndex = 8;
            // 
            // buttonsiguiente
            // 
            buttonsiguiente.Location = new Point(211, 183);
            buttonsiguiente.Name = "buttonsiguiente";
            buttonsiguiente.Size = new Size(94, 29);
            buttonsiguiente.TabIndex = 9;
            buttonsiguiente.Text = "Siguiente";
            buttonsiguiente.UseVisualStyleBackColor = true;
            // 
            // DatosdelEstudiante
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(521, 256);
            Controls.Add(buttonsiguiente);
            Controls.Add(textBoxciclo);
            Controls.Add(textBoxcarrera);
            Controls.Add(textBoxcodigo);
            Controls.Add(textBoxnombre);
            Controls.Add(lblciclo);
            Controls.Add(lblcarrera);
            Controls.Add(lblcodigo);
            Controls.Add(lblnombre);
            Controls.Add(lbltitulo);
            Name = "DatosdelEstudiante";
            Text = "DatosdelEstudiante";
            Load += DatosdelEstudiante_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbltitulo;
        private Label lblnombre;
        private Label lblcodigo;
        private Label lblcarrera;
        private Label lblciclo;
        private TextBox textBoxnombre;
        private TextBox textBoxcodigo;
        private TextBox textBoxcarrera;
        private TextBox textBoxciclo;
        private Button buttonsiguiente;
    }
}