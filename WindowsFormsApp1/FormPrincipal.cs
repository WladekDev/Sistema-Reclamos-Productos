using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class FormPrincipal : Form
    {
        private DataSet ds = new DataSet();
        private Persona usuarioLogueado;
        private List<Persona> listausuarios;


        public FormPrincipal(Persona usuario, List<Persona> usuarios)
        {
            InitializeComponent();
            usuarioLogueado = usuario;
            listausuarios = usuarios;
            ActualizarMenu();
            CargarDataSet();
            CargarUserControl();
        }

        private void CargarDataSet()
        {
            List<AlmacenDataSet> tablas = new List<AlmacenDataSet>()
            {
                new AlmacenProductos(),
                new AlmacenReclamos()
            };

            foreach (var tabla in tablas)
            {
                tabla.Cargar(ds);
            }

        }

        private void CargarUserControl()
        {
            var uc = new UC_ReclamosProductos();
            uc.CargarDatos(ds);
            uc.Dock = DockStyle.Fill;

            Panel.Controls.Clear();
            Panel.Controls.Add(uc);
        }

        private void ActualizarMenu()
        {
            if (usuarioLogueado is Administrador)
            {
                menuAdmin.Visible = true;
                menuListaUsuarios.Visible = true;
                menuListaVendedores.Visible = true;

                menuReclamo.Visible = true;
                menuHacerReclamo.Visible = true;
                menuHistorialReclamos.Visible = true;

                menuPuntuaciones.Visible = true;
                menuPuntuacionesRecibidas.Visible = true;

                menuAlmacenProductos.Visible = true;
                menuProductos.Visible = true;

                menuUnlogin.Visible = true;
            }
            else if(usuarioLogueado is Vendedor)
            {
                menuAdmin.Visible = false;
                menuListaUsuarios.Visible = false;
                menuListaVendedores.Visible = false;

                menuReclamo.Visible = true;
                menuHacerReclamo.Visible = false;
                menuHistorialReclamos.Visible = true;

                menuPuntuaciones.Visible = true;
                menuPuntuacionesRecibidas.Visible = true;

                menuAlmacenProductos.Visible = true;
                menuProductos.Visible = true;

                menuUnlogin.Visible = true;
            }
            else if (usuarioLogueado is Comprador)
            {
                menuAdmin.Visible = false;
                menuListaUsuarios.Visible = false;
                menuListaVendedores.Visible = false;

                menuReclamo.Visible = true;
                menuHacerReclamo.Visible = true;
                menuHistorialReclamos.Visible = true;

                menuPuntuaciones.Visible = false;
                menuPuntuacionesRecibidas.Visible = false;

                menuUnlogin.Visible = true;
                menuAlmacenProductos.Visible = false;
            }
        }
        private void reclamosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void historialDeMensajesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void puntuacionesDadasToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void usuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void reclamosToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

        }

        private void menuUnlogin_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sesión cerrada correctamente.");
            this.Close();
        }

        private void menuHacerReclamo_Click(object sender, EventArgs e)
        {
            Reclamo re = new Reclamo(usuarioLogueado, listausuarios);
            re.Show();
        }

        private void menuHistorialReclamos_Click(object sender, EventArgs e)
        {
            RevisarReclamos RR = new RevisarReclamos(usuarioLogueado);
            RR.Show();
        }

        private void almacenDeProductosToolStripMenuItem_Click(object sender, EventArgs e)
        {
         
        }

        private void menuListaUsuarios_Click(object sender, EventArgs e)
        {
            ListaClientes ls = new ListaClientes(listausuarios, usuarioLogueado);
            ls.Show();
        }

        private void aToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Almacen al = new Almacen();
            al.Show();
        }

        private void menuHistorialMensajes_Click(object sender, EventArgs e)
        {

        }

        private void menuListaVendedores_Click(object sender, EventArgs e)
        {
            ListaVendedores lv = new ListaVendedores(listausuarios, usuarioLogueado);
            lv.Show();
        }

        private void menuPuntuacionesRecibidas_Click(object sender, EventArgs e)
        {
            FormVerPuntuaciones stats = new FormVerPuntuaciones(usuarioLogueado);
            stats.ShowDialog();
        }

        private void logToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormVerLog fLog = new FormVerLog();
            fLog.ShowDialog();
        }

        private void userControlProductosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CargarProductos CargProd = new CargarProductos();
            CargProd.Show();
        }

        private void idiomaESENToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            string actual = Thread.CurrentThread.CurrentUICulture.Name;

            if (actual == "es-ES")
                IdiomaManager.CambiarIdioma("en-US");
            else
                IdiomaManager.CambiarIdioma("es-ES");

            IdiomaHelper.Aplicar(this);
        }

        private void btnIdioma_Click(object sender, EventArgs e)
        {
            string actual = Thread.CurrentThread.CurrentUICulture.Name;

            if (actual == "es-ES")
                IdiomaManager.CambiarIdioma("en-US");
            else
                IdiomaManager.CambiarIdioma("es-ES");

            IdiomaHelper.Aplicar(this);
        }

        private void chartToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormChart fc = new FormChart(ds);
            fc.Show();
        }
    }
}
