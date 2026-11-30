namespace uwu
{
    partial class informacion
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
            dataGridViewinformacion = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewinformacion).BeginInit();
            SuspendLayout();
            // 
            // lbltitulo
            // 
            lbltitulo.AutoSize = true;
            lbltitulo.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lbltitulo.Location = new Point(41, 9);
            lbltitulo.Name = "lbltitulo";
            lbltitulo.Size = new Size(140, 31);
            lbltitulo.TabIndex = 0;
            lbltitulo.Text = "Información";
            // 
            // dataGridViewinformacion
            // 
            dataGridViewinformacion.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewinformacion.Location = new Point(41, 63);
            dataGridViewinformacion.Name = "dataGridViewinformacion";
            dataGridViewinformacion.RowHeadersWidth = 51;
            dataGridViewinformacion.Size = new Size(1671, 479);
            dataGridViewinformacion.TabIndex = 1;
            // 
            // informacion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1724, 613);
            Controls.Add(dataGridViewinformacion);
            Controls.Add(lbltitulo);
            Name = "informacion";
            Text = "informacion";
            ((System.ComponentModel.ISupportInitialize)dataGridViewinformacion).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbltitulo;
        private DataGridView dataGridViewinformacion;
    }
}