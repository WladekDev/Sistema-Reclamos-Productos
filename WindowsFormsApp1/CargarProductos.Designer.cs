namespace WindowsFormsApp1
{
    partial class CargarProductos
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
            this.PanelProductos = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // PanelProductos
            // 
            this.PanelProductos.Location = new System.Drawing.Point(110, 59);
            this.PanelProductos.Name = "PanelProductos";
            this.PanelProductos.Size = new System.Drawing.Size(512, 265);
            this.PanelProductos.TabIndex = 0;
            // 
            // CargarProductos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.PanelProductos);
            this.Name = "CargarProductos";
            this.Text = "UCProductos";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PanelProductos;
    }
}