namespace WindowsFormsApp1
{
    partial class RevisarReclamos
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
            this.HistReclamoDGV = new System.Windows.Forms.DataGridView();
            this.btnMensajes = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.ReclamosSolucionadosDGV = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.HistReclamoDGV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReclamosSolucionadosDGV)).BeginInit();
            this.SuspendLayout();
            // 
            // HistReclamoDGV
            // 
            this.HistReclamoDGV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.HistReclamoDGV.Location = new System.Drawing.Point(12, 43);
            this.HistReclamoDGV.Name = "HistReclamoDGV";
            this.HistReclamoDGV.Size = new System.Drawing.Size(450, 171);
            this.HistReclamoDGV.TabIndex = 0;
            // 
            // btnMensajes
            // 
            this.btnMensajes.Location = new System.Drawing.Point(468, 43);
            this.btnMensajes.Name = "btnMensajes";
            this.btnMensajes.Size = new System.Drawing.Size(113, 47);
            this.btnMensajes.TabIndex = 2;
            this.btnMensajes.Text = "Ver Mensajes";
            this.btnMensajes.UseVisualStyleBackColor = true;
            this.btnMensajes.Click += new System.EventHandler(this.btnMensajes_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 217);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(568, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "---------------------------------------------------------------------------------" +
    "--------------------------------------------------------------------------------" +
    "--------------------------";
            // 
            // ReclamosSolucionadosDGV
            // 
            this.ReclamosSolucionadosDGV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ReclamosSolucionadosDGV.Location = new System.Drawing.Point(12, 258);
            this.ReclamosSolucionadosDGV.Name = "ReclamosSolucionadosDGV";
            this.ReclamosSolucionadosDGV.Size = new System.Drawing.Size(450, 171);
            this.ReclamosSolucionadosDGV.TabIndex = 4;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(468, 96);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(113, 47);
            this.button1.TabIndex = 5;
            this.button1.Text = "Puntuar Vendedor";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 242);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Reclamos Solucionados";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 27);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(112, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Reclamos En Proceso";
            // 
            // RevisarReclamos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(590, 441);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.ReclamosSolucionadosDGV);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnMensajes);
            this.Controls.Add(this.HistReclamoDGV);
            this.Name = "RevisarReclamos";
            this.Text = "RevisarReclamos";
            ((System.ComponentModel.ISupportInitialize)(this.HistReclamoDGV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReclamosSolucionadosDGV)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView HistReclamoDGV;
        private System.Windows.Forms.Button btnMensajes;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView ReclamosSolucionadosDGV;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}