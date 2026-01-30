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
using BLL;

namespace WindowsFormsApp1
{
    public partial class Almacen: Form
    {
        public Almacen()
        {
            InitializeComponent();
            IdiomaHelper.Aplicar(this);
        }

        private void almacen_Load(object sender, EventArgs e)
        {
            dgvAlmacen.DataSource = null;
            dgvAlmacen.DataSource = AlmacenProductos.Cargar();

            dgvAlmacen.Columns["_idproducto"].HeaderText = "Codigo";
            dgvAlmacen.Columns["_nombree"].HeaderText = "Nombre";
            dgvAlmacen.Columns["cantidad"].HeaderText = "Cantidad";
        }
    }
}
