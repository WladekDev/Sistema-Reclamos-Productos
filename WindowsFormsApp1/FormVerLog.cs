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
    public partial class FormVerLog : Form
    {
        public FormVerLog()
        {
            InitializeComponent();
            IdiomaHelper.Aplicar(this);
        }

        private void LogDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FormVerLog_Load(object sender, EventArgs e)
        {
            CargarLogs();
        }

        private void CargarLogs()
        {
            var logs = LogService.Instancia.CargarLogs();
            LogDGV.DataSource = logs;

            LogDGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            LogDGV.ReadOnly = true;
            LogDGV.AllowUserToAddRows = false;
            LogDGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarLogs();
        }
    }
}
