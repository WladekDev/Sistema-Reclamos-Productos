using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class UC_ReclamosProductos : UserControl
    {
        private DataSet _ds;
        public UC_ReclamosProductos()
        {
            InitializeComponent();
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
            dgvReclamosProductos.DataSource = consulta.ToList();
        }
    }
}
