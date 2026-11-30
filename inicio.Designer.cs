namespace uwu
{
    partial class inicio
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            asistenteVirtualDeMatrículaUPNToolStripMenuItem = new ToolStripMenuItem();
            datosDelEstudianteToolStripMenuItem = new ToolStripMenuItem();
            selecciónDeCursosToolStripMenuItem = new ToolStripMenuItem();
            resumenDeMatrículaToolStripMenuItem = new ToolStripMenuItem();
            estadoDelSistemaToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            informaciónToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { asistenteVirtualDeMatrículaUPNToolStripMenuItem, salirToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // asistenteVirtualDeMatrículaUPNToolStripMenuItem
            // 
            asistenteVirtualDeMatrículaUPNToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { datosDelEstudianteToolStripMenuItem, selecciónDeCursosToolStripMenuItem, resumenDeMatrículaToolStripMenuItem, estadoDelSistemaToolStripMenuItem, informaciónToolStripMenuItem });
            asistenteVirtualDeMatrículaUPNToolStripMenuItem.Name = "asistenteVirtualDeMatrículaUPNToolStripMenuItem";
            asistenteVirtualDeMatrículaUPNToolStripMenuItem.Size = new Size(260, 24);
            asistenteVirtualDeMatrículaUPNToolStripMenuItem.Text = "Asistente Virtual de Matrícula - UPN";
            // 
            // datosDelEstudianteToolStripMenuItem
            // 
            datosDelEstudianteToolStripMenuItem.Name = "datosDelEstudianteToolStripMenuItem";
            datosDelEstudianteToolStripMenuItem.Size = new Size(239, 26);
            datosDelEstudianteToolStripMenuItem.Text = "Datos del Estudiante";
            // 
            // selecciónDeCursosToolStripMenuItem
            // 
            selecciónDeCursosToolStripMenuItem.Name = "selecciónDeCursosToolStripMenuItem";
            selecciónDeCursosToolStripMenuItem.Size = new Size(239, 26);
            selecciónDeCursosToolStripMenuItem.Text = "Selección de cursos";
            // 
            // resumenDeMatrículaToolStripMenuItem
            // 
            resumenDeMatrículaToolStripMenuItem.Name = "resumenDeMatrículaToolStripMenuItem";
            resumenDeMatrículaToolStripMenuItem.Size = new Size(239, 26);
            resumenDeMatrículaToolStripMenuItem.Text = "Resumen de Matrícula";
            // 
            // estadoDelSistemaToolStripMenuItem
            // 
            estadoDelSistemaToolStripMenuItem.Name = "estadoDelSistemaToolStripMenuItem";
            estadoDelSistemaToolStripMenuItem.Size = new Size(239, 26);
            estadoDelSistemaToolStripMenuItem.Text = "Estado del Sistema";
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(52, 24);
            salirToolStripMenuItem.Text = "Salir";
            // 
            // informaciónToolStripMenuItem
            // 
            informaciónToolStripMenuItem.Name = "informaciónToolStripMenuItem";
            informaciónToolStripMenuItem.Size = new Size(239, 26);
            informaciónToolStripMenuItem.Text = "Información";
            // 
            // inicio
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "inicio";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem asistenteVirtualDeMatrículaUPNToolStripMenuItem;
        private ToolStripMenuItem datosDelEstudianteToolStripMenuItem;
        private ToolStripMenuItem selecciónDeCursosToolStripMenuItem;
        private ToolStripMenuItem resumenDeMatrículaToolStripMenuItem;
        private ToolStripMenuItem estadoDelSistemaToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private ToolStripMenuItem informaciónToolStripMenuItem;
    }
}
