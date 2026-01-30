namespace WindowsFormsApp1
{
    partial class Reclamo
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
            this.label3 = new System.Windows.Forms.Label();
            this.rbDefectuoso = new System.Windows.Forms.RadioButton();
            this.rbTerminos = new System.Windows.Forms.RadioButton();
            this.rbTarde = new System.Windows.Forms.RadioButton();
            this.rbNoRecibido = new System.Windows.Forms.RadioButton();
            this.rbOtro = new System.Windows.Forms.RadioButton();
            this.txtOtro = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtReclamo = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.DTPFechaRecibo = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.CBProducto = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblOtroProd = new System.Windows.Forms.Label();
            this.txtOtroProd = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtImporte = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.CBMedioDePago = new System.Windows.Forms.ComboBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(394, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(102, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Detalles del reclamo";
            // 
            // rbDefectuoso
            // 
            this.rbDefectuoso.AutoSize = true;
            this.rbDefectuoso.Checked = true;
            this.rbDefectuoso.Location = new System.Drawing.Point(6, 19);
            this.rbDefectuoso.Name = "rbDefectuoso";
            this.rbDefectuoso.Size = new System.Drawing.Size(124, 17);
            this.rbDefectuoso.TabIndex = 6;
            this.rbDefectuoso.TabStop = true;
            this.rbDefectuoso.Text = "Producto defectuoso";
            this.rbDefectuoso.UseVisualStyleBackColor = true;
            // 
            // rbTerminos
            // 
            this.rbTerminos.AutoSize = true;
            this.rbTerminos.Location = new System.Drawing.Point(6, 52);
            this.rbTerminos.Name = "rbTerminos";
            this.rbTerminos.Size = new System.Drawing.Size(152, 17);
            this.rbTerminos.TabIndex = 7;
            this.rbTerminos.Text = "Producto fuera de terminos";
            this.rbTerminos.UseVisualStyleBackColor = true;
            // 
            // rbTarde
            // 
            this.rbTarde.AutoSize = true;
            this.rbTarde.Location = new System.Drawing.Point(206, 19);
            this.rbTarde.Name = "rbTarde";
            this.rbTarde.Size = new System.Drawing.Size(93, 17);
            this.rbTarde.TabIndex = 8;
            this.rbTarde.Text = "Entrega tardía";
            this.rbTarde.UseVisualStyleBackColor = true;
            // 
            // rbNoRecibido
            // 
            this.rbNoRecibido.AutoSize = true;
            this.rbNoRecibido.Location = new System.Drawing.Point(206, 52);
            this.rbNoRecibido.Name = "rbNoRecibido";
            this.rbNoRecibido.Size = new System.Drawing.Size(123, 17);
            this.rbNoRecibido.TabIndex = 9;
            this.rbNoRecibido.Text = "Producto no recibido";
            this.rbNoRecibido.UseVisualStyleBackColor = true;
            // 
            // rbOtro
            // 
            this.rbOtro.AutoSize = true;
            this.rbOtro.Location = new System.Drawing.Point(6, 86);
            this.rbOtro.Name = "rbOtro";
            this.rbOtro.Size = new System.Drawing.Size(105, 17);
            this.rbOtro.TabIndex = 10;
            this.rbOtro.Text = "Otro(especificar):";
            this.rbOtro.UseVisualStyleBackColor = true;
            // 
            // txtOtro
            // 
            this.txtOtro.Location = new System.Drawing.Point(106, 86);
            this.txtOtro.Name = "txtOtro";
            this.txtOtro.Size = new System.Drawing.Size(232, 20);
            this.txtOtro.TabIndex = 12;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbDefectuoso);
            this.groupBox1.Controls.Add(this.txtOtro);
            this.groupBox1.Controls.Add(this.rbTerminos);
            this.groupBox1.Controls.Add(this.rbTarde);
            this.groupBox1.Controls.Add(this.rbOtro);
            this.groupBox1.Controls.Add(this.rbNoRecibido);
            this.groupBox1.Location = new System.Drawing.Point(15, 166);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(344, 112);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Tipo de reclamo";
            // 
            // txtReclamo
            // 
            this.txtReclamo.Location = new System.Drawing.Point(397, 28);
            this.txtReclamo.Multiline = true;
            this.txtReclamo.Name = "txtReclamo";
            this.txtReclamo.Size = new System.Drawing.Size(344, 250);
            this.txtReclamo.TabIndex = 13;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(15, 284);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(152, 44);
            this.button1.TabIndex = 14;
            this.button1.Text = "Enviar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(589, 284);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(152, 44);
            this.button2.TabIndex = 15;
            this.button2.Text = "Salir";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // DTPFechaRecibo
            // 
            this.DTPFechaRecibo.Location = new System.Drawing.Point(148, 12);
            this.DTPFechaRecibo.Name = "DTPFechaRecibo";
            this.DTPFechaRecibo.Size = new System.Drawing.Size(217, 20);
            this.DTPFechaRecibo.TabIndex = 16;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 13);
            this.label1.TabIndex = 17;
            this.label1.Text = "Fecha de recibo";
            // 
            // CBProducto
            // 
            this.CBProducto.FormattingEnabled = true;
            this.CBProducto.Location = new System.Drawing.Point(148, 38);
            this.CBProducto.Name = "CBProducto";
            this.CBProducto.Size = new System.Drawing.Size(217, 21);
            this.CBProducto.TabIndex = 18;
            this.CBProducto.SelectedIndexChanged += new System.EventHandler(this.CBProducto_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 13);
            this.label2.TabIndex = 19;
            this.label2.Text = "Seleccione el producto";
            // 
            // lblOtroProd
            // 
            this.lblOtroProd.AutoSize = true;
            this.lblOtroProd.Location = new System.Drawing.Point(12, 68);
            this.lblOtroProd.Name = "lblOtroProd";
            this.lblOtroProd.Size = new System.Drawing.Size(72, 13);
            this.lblOtroProd.TabIndex = 20;
            this.lblOtroProd.Text = "Otro producto";
            // 
            // txtOtroProd
            // 
            this.txtOtroProd.Location = new System.Drawing.Point(148, 65);
            this.txtOtroProd.Name = "txtOtroProd";
            this.txtOtroProd.Size = new System.Drawing.Size(217, 20);
            this.txtOtroProd.TabIndex = 21;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 94);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(130, 13);
            this.label4.TabIndex = 22;
            this.label4.Text = "Ingrese el monto abonado";
            // 
            // txtImporte
            // 
            this.txtImporte.Location = new System.Drawing.Point(148, 91);
            this.txtImporte.Name = "txtImporte";
            this.txtImporte.Size = new System.Drawing.Size(217, 20);
            this.txtImporte.TabIndex = 23;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 120);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(79, 13);
            this.label5.TabIndex = 24;
            this.label5.Text = "Medio de Pago";
            // 
            // CBMedioDePago
            // 
            this.CBMedioDePago.FormattingEnabled = true;
            this.CBMedioDePago.Location = new System.Drawing.Point(148, 117);
            this.CBMedioDePago.Name = "CBMedioDePago";
            this.CBMedioDePago.Size = new System.Drawing.Size(217, 21);
            this.CBMedioDePago.TabIndex = 25;
            // 
            // Reclamo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(762, 342);
            this.Controls.Add(this.CBMedioDePago);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtImporte);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtOtroProd);
            this.Controls.Add(this.lblOtroProd);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.CBProducto);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.DTPFechaRecibo);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtReclamo);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label3);
            this.Name = "Reclamo";
            this.Text = "Reclamo";
            this.Load += new System.EventHandler(this.Reclamo_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton rbDefectuoso;
        private System.Windows.Forms.RadioButton rbTerminos;
        private System.Windows.Forms.RadioButton rbTarde;
        private System.Windows.Forms.RadioButton rbNoRecibido;
        private System.Windows.Forms.RadioButton rbOtro;
        private System.Windows.Forms.TextBox txtOtro;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtReclamo;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DateTimePicker DTPFechaRecibo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox CBProducto;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblOtroProd;
        private System.Windows.Forms.TextBox txtOtroProd;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtImporte;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox CBMedioDePago;
    }
}