using BE;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace WindowsFormsApp1
{
    public partial class FormChart : Form
    {
        private DataSet ds;

        public FormChart(DataSet ds)
        {
            InitializeComponent();
            this.ds = ds;
        }

        private void FormChart_Load(object sender, EventArgs e)
        {
            MostrarChart();
        }

        private void MostrarChart()
        {
            chartCategorias.Series.Clear();
            var serie = new Series("Reclamos")
            {
                ChartType = SeriesChartType.Column
            };

            var productos = ds.Tables["Producto"].AsEnumerable();
            var reclamos = ds.Tables["Reclamo"].AsEnumerable();

            var reclamosPorProducto = from p in productos
                                      join r in reclamos
                                      on p.Field<int>("IdProducto") equals r.Field<int>("IdProducto") into grp
                                      select new
                                      {
                                          Producto = p.Field<string>("Nombre"),
                                          CantidadReclamos = grp.Count()
                                      };

            foreach (var item in reclamosPorProducto)
            {
                serie.Points.AddXY(item.Producto, item.CantidadReclamos);
            }

            chartCategorias.Series.Add(serie);
            chartCategorias.ChartAreas[0].AxisX.Interval = 1;
        }
    }
}
