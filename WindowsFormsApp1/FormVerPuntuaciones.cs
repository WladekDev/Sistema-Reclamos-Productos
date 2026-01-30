using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BE;
using BLL;

namespace WindowsFormsApp1
{
    public partial class FormVerPuntuaciones : Form
    {
        private Persona vendedorLogueado;
        public FormVerPuntuaciones(Persona user)
        {
            InitializeComponent();
            vendedorLogueado = user;
            IdiomaHelper.Aplicar(this);
        }

        private void CargarEstadisticas()
        {
            //Filtra los reclamos del vendedor logueado que tienen puntuación
            var reclamos = AlmacenReclamos.CargarReclamos()
                .Where(r => r.VendedorAsignado == vendedorLogueado.Usuario && r.Puntuacion.HasValue)
                .ToList();

            //Asigna los datos al DataGridView
            dgvPuntuaciones.DataSource = null;
            dgvPuntuaciones.DataSource = reclamos.Select(r => new
            {
                Producto = r.Producto,
                Detalle = r.DetalleReclamo,
                Fecha = r.FechaRecibo.ToShortDateString(),
                Puntuacion = r.Puntuacion.Value
            }).ToList();

            // Calcula el promedio de puntuación
            double promedio = AlmacenReclamos.CalcularPromedio(vendedorLogueado.Usuario);
            lblPromedio.Text = $"Promedio de atención: {promedio:0.00}";
        }

        private void FormVerPuntuaciones_Load(object sender, EventArgs e)
        {
            CargarEstadisticas();
        }
    }
}
