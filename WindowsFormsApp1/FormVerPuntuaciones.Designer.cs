namespace WindowsFormsApp1
{
    partial class FormVerPuntuaciones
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
            this.dgvPuntuaciones = new System.Windows.Forms.DataGridView();
            this.lblPromedio = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPuntuaciones)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvPuntuaciones
            // 
            this.dgvPuntuaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPuntuaciones.Location = new System.Drawing.Point(12, 12);
            this.dgvPuntuaciones.Name = "dgvPuntuaciones";
            this.dgvPuntuaciones.Size = new System.Drawing.Size(308, 150);
            this.dgvPuntuaciones.TabIndex = 0;
            // 
            // lblPromedio
            // 
            this.lblPromedio.AutoSize = true;
            this.lblPromedio.Location = new System.Drawing.Point(12, 174);
            this.lblPromedio.Name = "lblPromedio";
            this.lblPromedio.Size = new System.Drawing.Size(35, 13);
            this.lblPromedio.TabIndex = 1;
            this.lblPromedio.Text = "label1";
            // 
            // FormVerPuntuaciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(335, 205);
            this.Controls.Add(this.lblPromedio);
            this.Controls.Add(this.dgvPuntuaciones);
            this.Name = "FormVerPuntuaciones";
            this.Text = "FormVerPuntuaciones";
            this.Load += new System.EventHandler(this.FormVerPuntuaciones_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPuntuaciones)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPuntuaciones;
        private System.Windows.Forms.Label lblPromedio;
    }
}