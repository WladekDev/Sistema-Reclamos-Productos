namespace WindowsFormsApp1
{
    partial class FormPuntuaciones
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
            this.PuntuacionNUD = new System.Windows.Forms.NumericUpDown();
            this.btnEnviar = new System.Windows.Forms.Button();
            this.lblVendedor = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.PuntuacionNUD)).BeginInit();
            this.SuspendLayout();
            // 
            // PuntuacionNUD
            // 
            this.PuntuacionNUD.Location = new System.Drawing.Point(34, 35);
            this.PuntuacionNUD.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.PuntuacionNUD.Name = "PuntuacionNUD";
            this.PuntuacionNUD.Size = new System.Drawing.Size(120, 20);
            this.PuntuacionNUD.TabIndex = 0;
            // 
            // btnEnviar
            // 
            this.btnEnviar.Location = new System.Drawing.Point(174, 32);
            this.btnEnviar.Name = "btnEnviar";
            this.btnEnviar.Size = new System.Drawing.Size(75, 23);
            this.btnEnviar.TabIndex = 1;
            this.btnEnviar.Text = "Enviar";
            this.btnEnviar.UseVisualStyleBackColor = true;
            this.btnEnviar.Click += new System.EventHandler(this.btnEnviar_Click);
            // 
            // lblVendedor
            // 
            this.lblVendedor.AutoSize = true;
            this.lblVendedor.Location = new System.Drawing.Point(31, 9);
            this.lblVendedor.Name = "lblVendedor";
            this.lblVendedor.Size = new System.Drawing.Size(35, 13);
            this.lblVendedor.TabIndex = 3;
            this.lblVendedor.Text = "label1";
            // 
            // FormPuntuaciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(300, 77);
            this.Controls.Add(this.lblVendedor);
            this.Controls.Add(this.btnEnviar);
            this.Controls.Add(this.PuntuacionNUD);
            this.Name = "FormPuntuaciones";
            this.Text = "Puntuaciones";
            ((System.ComponentModel.ISupportInitialize)(this.PuntuacionNUD)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.NumericUpDown PuntuacionNUD;
        private System.Windows.Forms.Button btnEnviar;
        private System.Windows.Forms.Label lblVendedor;
    }
}