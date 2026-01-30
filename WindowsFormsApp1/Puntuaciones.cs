using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using BE;
using BLL;

namespace WindowsFormsApp1
{
    public partial class FormPuntuaciones: Form
    {
        private ReclamoEscrito reclamo;
        public FormPuntuaciones(ReclamoEscrito r)
        {
            InitializeComponent();
            reclamo = r;
            lblVendedor.Text = $"Vendedor: {reclamo.VendedorAsignado}";
            IdiomaHelper.Aplicar(this);
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            int puntaje = (int)PuntuacionNUD.Value;
            reclamo.Puntuacion = puntaje;
            AlmacenReclamos reclamos = new AlmacenReclamos();
            //guarda todos los reclamos
            var lista = AlmacenReclamos.CargarReclamos();

            //busca reclamo original
            var original = lista.FirstOrDefault(x =>
                x.NombreComprador == reclamo.NombreComprador &&
                x.Producto == reclamo.Producto &&
                x.FechaRecibo == reclamo.FechaRecibo);

            if(original != null)
            {
                original.Puntuacion = puntaje;
                reclamos.GuardarReclamos(original);
                MessageBox.Show("Gracias por su puntuación");
                this.Close();
            }
        }
    }
}
