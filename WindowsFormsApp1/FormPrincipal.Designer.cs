namespace WindowsFormsApp1
{
    partial class FormPrincipal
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuReclamo = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHacerReclamo = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHistorialReclamos = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPuntuaciones = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPuntuacionesRecibidas = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAlmacenProductos = new System.Windows.Forms.ToolStripMenuItem();
            this.menuProductos = new System.Windows.Forms.ToolStripMenuItem();
            this.userControlProductosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAdmin = new System.Windows.Forms.ToolStripMenuItem();
            this.menuListaUsuarios = new System.Windows.Forms.ToolStripMenuItem();
            this.menuListaVendedores = new System.Windows.Forms.ToolStripMenuItem();
            this.logToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.chartToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.Panel = new System.Windows.Forms.Panel();
            this.menuUnlogin = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuReclamo,
            this.menuPuntuaciones,
            this.menuAlmacenProductos,
            this.menuAdmin,
            this.logToolStripMenuItem,
            this.chartToolStripMenuItem,
            this.menuUnlogin});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuReclamo
            // 
            this.menuReclamo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuHacerReclamo,
            this.menuHistorialReclamos});
            this.menuReclamo.Name = "menuReclamo";
            this.menuReclamo.Size = new System.Drawing.Size(70, 20);
            this.menuReclamo.Tag = "menuReclamos";
            this.menuReclamo.Text = "Reclamos";
            this.menuReclamo.Click += new System.EventHandler(this.reclamosToolStripMenuItem_Click_1);
            // 
            // menuHacerReclamo
            // 
            this.menuHacerReclamo.Name = "menuHacerReclamo";
            this.menuHacerReclamo.Size = new System.Drawing.Size(185, 22);
            this.menuHacerReclamo.Tag = "menuHacerReclamo";
            this.menuHacerReclamo.Text = "Hacer reclamo";
            this.menuHacerReclamo.Click += new System.EventHandler(this.menuHacerReclamo_Click);
            // 
            // menuHistorialReclamos
            // 
            this.menuHistorialReclamos.Name = "menuHistorialReclamos";
            this.menuHistorialReclamos.Size = new System.Drawing.Size(185, 22);
            this.menuHistorialReclamos.Tag = "menuHistorialReclamos";
            this.menuHistorialReclamos.Text = "Historial de reclamos";
            this.menuHistorialReclamos.Click += new System.EventHandler(this.menuHistorialReclamos_Click);
            // 
            // menuPuntuaciones
            // 
            this.menuPuntuaciones.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuPuntuacionesRecibidas});
            this.menuPuntuaciones.Name = "menuPuntuaciones";
            this.menuPuntuaciones.Size = new System.Drawing.Size(91, 20);
            this.menuPuntuaciones.Tag = "menuPuntuaciones";
            this.menuPuntuaciones.Text = "Puntuaciones";
            this.menuPuntuaciones.Click += new System.EventHandler(this.usuarioToolStripMenuItem_Click);
            // 
            // menuPuntuacionesRecibidas
            // 
            this.menuPuntuacionesRecibidas.Name = "menuPuntuacionesRecibidas";
            this.menuPuntuacionesRecibidas.Size = new System.Drawing.Size(196, 22);
            this.menuPuntuacionesRecibidas.Tag = "menuPuntuacionesRecibidas";
            this.menuPuntuacionesRecibidas.Text = "Puntuaciones recibidas";
            this.menuPuntuacionesRecibidas.Click += new System.EventHandler(this.menuPuntuacionesRecibidas_Click);
            // 
            // menuAlmacenProductos
            // 
            this.menuAlmacenProductos.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuProductos,
            this.userControlProductosToolStripMenuItem});
            this.menuAlmacenProductos.Name = "menuAlmacenProductos";
            this.menuAlmacenProductos.Size = new System.Drawing.Size(139, 20);
            this.menuAlmacenProductos.Tag = "menuAlmacendeProductos";
            this.menuAlmacenProductos.Text = "Almacen de productos";
            this.menuAlmacenProductos.Click += new System.EventHandler(this.almacenDeProductosToolStripMenuItem_Click);
            // 
            // menuProductos
            // 
            this.menuProductos.Name = "menuProductos";
            this.menuProductos.Size = new System.Drawing.Size(191, 22);
            this.menuProductos.Tag = "menuProductos";
            this.menuProductos.Text = "Productos";
            this.menuProductos.Click += new System.EventHandler(this.aToolStripMenuItem_Click);
            // 
            // userControlProductosToolStripMenuItem
            // 
            this.userControlProductosToolStripMenuItem.Name = "userControlProductosToolStripMenuItem";
            this.userControlProductosToolStripMenuItem.Size = new System.Drawing.Size(191, 22);
            this.userControlProductosToolStripMenuItem.Tag = "menuUCProductos";
            this.userControlProductosToolStripMenuItem.Text = "UserControlProductos";
            this.userControlProductosToolStripMenuItem.Click += new System.EventHandler(this.userControlProductosToolStripMenuItem_Click);
            // 
            // menuAdmin
            // 
            this.menuAdmin.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuListaUsuarios,
            this.menuListaVendedores});
            this.menuAdmin.Name = "menuAdmin";
            this.menuAdmin.Size = new System.Drawing.Size(95, 20);
            this.menuAdmin.Tag = "menuAdmin";
            this.menuAdmin.Text = "Administrador";
            // 
            // menuListaUsuarios
            // 
            this.menuListaUsuarios.Name = "menuListaUsuarios";
            this.menuListaUsuarios.Size = new System.Drawing.Size(162, 22);
            this.menuListaUsuarios.Tag = "menuListaUsuarios";
            this.menuListaUsuarios.Text = "Lista usuarios";
            this.menuListaUsuarios.Click += new System.EventHandler(this.menuListaUsuarios_Click);
            // 
            // menuListaVendedores
            // 
            this.menuListaVendedores.Name = "menuListaVendedores";
            this.menuListaVendedores.Size = new System.Drawing.Size(162, 22);
            this.menuListaVendedores.Tag = "menuListaVendedores";
            this.menuListaVendedores.Text = "Lista vendedores";
            this.menuListaVendedores.Click += new System.EventHandler(this.menuListaVendedores_Click);
            // 
            // logToolStripMenuItem
            // 
            this.logToolStripMenuItem.Name = "logToolStripMenuItem";
            this.logToolStripMenuItem.Size = new System.Drawing.Size(62, 20);
            this.logToolStripMenuItem.Tag = "menuLog";
            this.logToolStripMenuItem.Text = "Bitácora";
            this.logToolStripMenuItem.Click += new System.EventHandler(this.logToolStripMenuItem_Click);
            // 
            // chartToolStripMenuItem
            // 
            this.chartToolStripMenuItem.Name = "chartToolStripMenuItem";
            this.chartToolStripMenuItem.Size = new System.Drawing.Size(48, 20);
            this.chartToolStripMenuItem.Text = "Chart";
            this.chartToolStripMenuItem.Click += new System.EventHandler(this.chartToolStripMenuItem_Click);
            // 
            // Panel
            // 
            this.Panel.Location = new System.Drawing.Point(27, 41);
            this.Panel.Name = "Panel";
            this.Panel.Size = new System.Drawing.Size(743, 384);
            this.Panel.TabIndex = 3;
            // 
            // menuUnlogin
            // 
            this.menuUnlogin.Name = "menuUnlogin";
            this.menuUnlogin.Size = new System.Drawing.Size(61, 20);
            this.menuUnlogin.Tag = "menuUnlogin";
            this.menuUnlogin.Text = "Unlogin";
            this.menuUnlogin.Click += new System.EventHandler(this.menuUnlogin_Click);
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Panel);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FormPrincipal";
            this.Text = "Sistema de Reclamos";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuReclamo;
        private System.Windows.Forms.ToolStripMenuItem menuHacerReclamo;
        private System.Windows.Forms.ToolStripMenuItem menuHistorialReclamos;
        private System.Windows.Forms.ToolStripMenuItem menuPuntuaciones;
        private System.Windows.Forms.ToolStripMenuItem menuAdmin;
        private System.Windows.Forms.ToolStripMenuItem menuListaUsuarios;
        private System.Windows.Forms.ToolStripMenuItem menuListaVendedores;
        private System.Windows.Forms.ToolStripMenuItem menuPuntuacionesRecibidas;
        private System.Windows.Forms.ToolStripMenuItem menuAlmacenProductos;
        private System.Windows.Forms.ToolStripMenuItem menuProductos;
        private System.Windows.Forms.ToolStripMenuItem logToolStripMenuItem;
        private System.Windows.Forms.Panel Panel;
        private System.Windows.Forms.ToolStripMenuItem userControlProductosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem chartToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuUnlogin;
    }
}