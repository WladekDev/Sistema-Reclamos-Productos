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
    public partial class CargarProductos : Form
    {
        public CargarProductos()
        {
            InitializeComponent();
            IdiomaHelper.Aplicar(this);
            CargarUserControl();
        }

        private DataSet ds = new DataSet();


        private void CargarUserControl()
        {
            var uc = new UCProductos();
            uc.CargarDatos(ds);
            uc.Dock = DockStyle.Fill;

            PanelProductos.Controls.Clear();
            PanelProductos.Controls.Add(uc);
        }
    }
}
