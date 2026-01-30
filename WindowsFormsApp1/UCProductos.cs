using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class UCProductos : UserControl
    {
        private DataSet _ds = new DataSet();
        private AlmacenProductos almacen = new AlmacenProductos();

        public UCProductos()
        {
            InitializeComponent();
            almacen.Cargar(_ds);
            dgvUCProductos.DataSource = _ds.Tables["Producto"];
        }

        public void CargarDatos(DataSet ds)
        {
            _ds = ds;

            var productos = ds.Tables["Producto"].AsEnumerable();
            var reclamos = ds.Tables["Reclamo"].AsEnumerable();

            var consulta =
                from p in productos
                join r in reclamos on p.Field<int>("IdProducto") equals r.Field<int>("IdProducto") into reclamosGrupo
                select new
                {
                    IdProducto = p.Field<int>("IdProducto"),
                    Nombre = p.Field<string>("Nombre"),
                    Cantidad = p.Field<int>("Cantidad"),
                    TotalReclamos = reclamosGrupo.Count()
                };
            dgvUCProductos.DataSource = consulta.ToList();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            almacen.GuardarCambios(_ds);
            MessageBox.Show("Cambios guardados correctamente.");
        }
    }
}
