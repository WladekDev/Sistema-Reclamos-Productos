namespace WindowsFormsApp1
{
    partial class UC_ReclamosProductos
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvReclamosProductos = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReclamosProductos)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvReclamosProductos
            // 
            this.dgvReclamosProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReclamosProductos.Location = new System.Drawing.Point(27, 26);
            this.dgvReclamosProductos.Name = "dgvReclamosProductos";
            this.dgvReclamosProductos.Size = new System.Drawing.Size(698, 302);
            this.dgvReclamosProductos.TabIndex = 0;
            // 
            // UC_ReclamosProductos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgvReclamosProductos);
            this.Name = "UC_ReclamosProductos";
            this.Size = new System.Drawing.Size(749, 450);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReclamosProductos)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvReclamosProductos;
    }
}
