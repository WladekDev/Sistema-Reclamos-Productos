using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BE;
using BLL;

namespace WindowsFormsApp1
{
    public partial class RevisarReclamos : Form
    {
        private Persona usuarioLogueado;
        public RevisarReclamos(Persona usuario)
        {
            InitializeComponent();
            usuarioLogueado = usuario;
            CargarReclamos();
            IdiomaHelper.Aplicar(this);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        public List<ReclamoEscrito> reclamo = new List<ReclamoEscrito>();

        private void CargarReclamos()
        {
            if (usuarioLogueado is Comprador)
            {
                //Filtra los reclamos asignados al comprador logueado sin puntuacion
                var enproceso = AlmacenReclamos.CargarReclamos()
                .Where(r => r.NombreComprador == usuarioLogueado.Usuario && !r.Puntuacion.HasValue)
                .ToList();
                HistReclamoDGV.DataSource = enproceso;

                //Filtra los reclamos asignados al comprador logueado con puntuacion
                var solucionados = AlmacenReclamos.CargarReclamos()
                .Where(r => r.NombreComprador == usuarioLogueado.Usuario && r.Puntuacion.HasValue)
                .ToList();
                ReclamosSolucionadosDGV.DataSource = solucionados;
            }
            else if (usuarioLogueado is Vendedor)
            {
                //Filtra los reclamos asignados al vendedor logueado sin puntuacion
                var enproceso = AlmacenReclamos.CargarReclamos()
                    .Where(r => r.VendedorAsignado.Equals(usuarioLogueado.Usuario, StringComparison.OrdinalIgnoreCase) && !r.Puntuacion.HasValue)
                    .ToList();
                HistReclamoDGV.DataSource = enproceso;

                //Filtra los reclamos asignados al vendedor logueado con puntuacion
                var solucionados = AlmacenReclamos.CargarReclamos()
                    .Where(r => r.VendedorAsignado.Equals(usuarioLogueado.Usuario, StringComparison.OrdinalIgnoreCase) && r.Puntuacion.HasValue)
                    .ToList();
                ReclamosSolucionadosDGV.DataSource = solucionados;

                button1.Visible = false;
                button1.Enabled = false;
            }
        }

        private void btnMensajes_Click(object sender, EventArgs e)
        {
            if (HistReclamoDGV.CurrentRow != null)
            {
                ReclamoEscrito reclamoseleccionado = (ReclamoEscrito)HistReclamoDGV.CurrentRow.DataBoundItem;
                if (reclamoseleccionado != null)
                {
                    FormMensajes fm = new FormMensajes(reclamoseleccionado, usuarioLogueado);
                    fm.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Seleccione un reclamo antes de ver los mensajes.");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var seleccion = (ReclamoEscrito)HistReclamoDGV.CurrentRow.DataBoundItem;

            if(seleccion == null)
            {
                MessageBox.Show("Seleccione un reclamo para poder puntuar al vendedor");
            }

            if(seleccion.Puntuacion.HasValue)
            {
                MessageBox.Show("Este reclamo ya ha sido puntuado.");
                return;
            }

            FormPuntuaciones puntuar = new FormPuntuaciones(seleccion);
            puntuar.ShowDialog();
            
            CargarReclamos();
        }
    }
}
