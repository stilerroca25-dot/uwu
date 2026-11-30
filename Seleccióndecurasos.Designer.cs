namespace uwu
{
    partial class Seleccióndecurasos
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
            label1 = new Label();
            checkBoxmatematicabasicva = new CheckBox();
            lbllunes = new Label();
            lblmiercoles = new Label();
            checkBoxintroduccionalaporgreamacion = new CheckBox();
            lblmartes = new Label();
            lblochoydoce = new Label();
            checkBoxcomprensionyproduccion = new CheckBox();
            lblseguntudisponibilidad = new Label();
            buttonsiguiente = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(31, 9);
            label1.Name = "label1";
            label1.Size = new Size(224, 31);
            label1.TabIndex = 0;
            label1.Text = "Selección de Cursos";
            // 
            // checkBoxmatematicabasicva
            // 
            checkBoxmatematicabasicva.AutoSize = true;
            checkBoxmatematicabasicva.Location = new Point(31, 61);
            checkBoxmatematicabasicva.Name = "checkBoxmatematicabasicva";
            checkBoxmatematicabasicva.Size = new Size(156, 24);
            checkBoxmatematicabasicva.TabIndex = 1;
            checkBoxmatematicabasicva.Text = "Matemática Básica";
            checkBoxmatematicabasicva.UseVisualStyleBackColor = true;
            // 
            // lbllunes
            // 
            lbllunes.AutoSize = true;
            lbllunes.Location = new Point(31, 88);
            lbllunes.Name = "lbllunes";
            lbllunes.Size = new Size(160, 20);
            lbllunes.TabIndex = 2;
            lbllunes.Text = "Lunes 7:30am-10:10am";
            // 
            // lblmiercoles
            // 
            lblmiercoles.AutoSize = true;
            lblmiercoles.Location = new Point(31, 108);
            lblmiercoles.Name = "lblmiercoles";
            lblmiercoles.Size = new Size(187, 20);
            lblmiercoles.TabIndex = 3;
            lblmiercoles.Text = "Miercoles 11:00am-2:00am";
            // 
            // checkBoxintroduccionalaporgreamacion
            // 
            checkBoxintroduccionalaporgreamacion.AutoSize = true;
            checkBoxintroduccionalaporgreamacion.Location = new Point(31, 142);
            checkBoxintroduccionalaporgreamacion.Name = "checkBoxintroduccionalaporgreamacion";
            checkBoxintroduccionalaporgreamacion.Size = new Size(243, 24);
            checkBoxintroduccionalaporgreamacion.TabIndex = 4;
            checkBoxintroduccionalaporgreamacion.Text = "Introducción a la Programación ";
            checkBoxintroduccionalaporgreamacion.UseVisualStyleBackColor = true;
            // 
            // lblmartes
            // 
            lblmartes.AutoSize = true;
            lblmartes.Location = new Point(31, 169);
            lblmartes.Name = "lblmartes";
            lblmartes.Size = new Size(170, 20);
            lblmartes.TabIndex = 5;
            lblmartes.Text = "Martes 5:50pm-10:30pm";
            // 
            // lblochoydoce
            // 
            lblochoydoce.AutoSize = true;
            lblochoydoce.Location = new Point(31, 189);
            lblochoydoce.Name = "lblochoydoce";
            lblochoydoce.Size = new Size(120, 20);
            lblochoydoce.TabIndex = 6;
            lblochoydoce.Text = "8:00am-12:00pm";
            // 
            // checkBoxcomprensionyproduccion
            // 
            checkBoxcomprensionyproduccion.AutoSize = true;
            checkBoxcomprensionyproduccion.Location = new Point(31, 224);
            checkBoxcomprensionyproduccion.Name = "checkBoxcomprensionyproduccion";
            checkBoxcomprensionyproduccion.Size = new Size(212, 24);
            checkBoxcomprensionyproduccion.TabIndex = 7;
            checkBoxcomprensionyproduccion.Text = "Comprensión y Producción ";
            checkBoxcomprensionyproduccion.UseVisualStyleBackColor = true;
            // 
            // lblseguntudisponibilidad
            // 
            lblseguntudisponibilidad.AutoSize = true;
            lblseguntudisponibilidad.Location = new Point(31, 251);
            lblseguntudisponibilidad.Name = "lblseguntudisponibilidad";
            lblseguntudisponibilidad.Size = new Size(167, 20);
            lblseguntudisponibilidad.TabIndex = 8;
            lblseguntudisponibilidad.Text = "Segun tu disponibilidad";
            // 
            // buttonsiguiente
            // 
            buttonsiguiente.Location = new Point(107, 339);
            buttonsiguiente.Name = "buttonsiguiente";
            buttonsiguiente.Size = new Size(94, 29);
            buttonsiguiente.TabIndex = 9;
            buttonsiguiente.Text = "Siguiente";
            buttonsiguiente.UseVisualStyleBackColor = true;
            // 
            // Seleccióndecurasos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(310, 450);
            Controls.Add(buttonsiguiente);
            Controls.Add(lblseguntudisponibilidad);
            Controls.Add(checkBoxcomprensionyproduccion);
            Controls.Add(lblochoydoce);
            Controls.Add(lblmartes);
            Controls.Add(checkBoxintroduccionalaporgreamacion);
            Controls.Add(lblmiercoles);
            Controls.Add(lbllunes);
            Controls.Add(checkBoxmatematicabasicva);
            Controls.Add(label1);
            Name = "Seleccióndecurasos";
            Text = "Seleccióndecurasos";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private CheckBox checkBoxmatematicabasicva;
        private Label lbllunes;
        private Label lblmiercoles;
        private CheckBox checkBoxintroduccionalaporgreamacion;
        private Label lblmartes;
        private Label lblochoydoce;
        private CheckBox checkBoxcomprensionyproduccion;
        private Label lblseguntudisponibilidad;
        private Button buttonsiguiente;
    }
}