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
    public partial class FormMensajes : Form
    {
        private Persona usuarioLogueado;
        private ReclamoEscrito reclamos;
        public FormMensajes(ReclamoEscrito reclamoseleccionado, Persona user)
        {
            InitializeComponent();
            usuarioLogueado = user;
            reclamos = reclamoseleccionado;
            IdiomaHelper.Aplicar(this);
        }

        private string ObtenerArchivoMensajes()
        {
            return $"mensajes_{reclamos.NombreComprador}_{reclamos.Producto}.txt";
        }

        private void CargarMensajes()
        {
            var mensajes = AlmacenMensajes.CargarMensajes(reclamos.IdReclamo);

            txtMensajes.Clear();
            foreach(var item in mensajes)
            {
                txtMensajes.AppendText($"[{item.Fecha}] {item.Emisor}: {item.Contenido}" + Environment.NewLine + Environment.NewLine);
            }
        }

        private void FormMensajes_Load(object sender, EventArgs e)
        {
            //Verifica el usuario y de no ser el cliente o vendedor enlazados al reclamo, cierra el chat
            if(usuarioLogueado.Usuario != reclamos.NombreComprador && usuarioLogueado.Usuario != reclamos.VendedorAsignado)
            {
                MessageBox.Show("No estás autorizado a ver estos mensajes.");
                this.Close();
                return;
            }
            CargarMensajes();
        }

        //Envia un mensaje al archivo de mensajes del reclamo
        private void btnEnviar_Click(object sender, EventArgs e)
        {
            string contenido = txtMensaje.Text.Trim();

            if (string.IsNullOrEmpty(contenido))
            {
                MessageBox.Show("Por favor, ingrese un mensaje.");
                return;
            }

            var mensaje = new Mensaje(reclamos.IdReclamo, usuarioLogueado.IdPersona, contenido);
            AlmacenMensajes.GuardarMensaje(mensaje);

            txtMensaje.Clear();
            CargarMensajes();
        }
    }
}
