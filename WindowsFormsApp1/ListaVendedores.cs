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
    public partial class ListaVendedores : Form
    {
        public ListaVendedores(List<Persona> listausuarios, Persona user)
        {
            InitializeComponent();
            listadeusuarios = listausuarios;
            this.usuarioLogueado = user;
            CargarLista();
            dgvVendedorAdmin.ReadOnly = true;
            dgvVendedorAdmin.AutoGenerateColumns = false;
            IdiomaHelper.Aplicar(this);
            dgvVendedorAdmin.Columns["PassHash"].Visible = false;
        }

        List<Persona> listadeusuarios;
        private Persona usuarioLogueado;

        private List<IObservador> _observadores = new List<IObservador>();

        public void AgregarObservador(IObservador o) => _observadores.Add(o);
        public void QuitarObservador(IObservador o) => _observadores.Remove(o);
        public void NotificarObservadores(string accion, string usuario, string detalle)
        {
            foreach (var obs in _observadores)
                obs.Actualizar(accion, usuario, detalle);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var vendedorSeleccionado = (Vendedor)dgvVendedorAdmin.CurrentRow.DataBoundItem;
            if (vendedorSeleccionado != null)
            {
                txtUsuario.Text = vendedorSeleccionado.Usuario;
            }
        }

        List<Vendedor> listaVendedores = new List<Vendedor>();

        private void CargarLista()
        {
            listaVendedores.Clear();
            foreach (var a in listadeusuarios)
            {
                if (a is Vendedor)
                {
                    listaVendedores.Add((Vendedor)a);
                }
            }

            foreach(var ven in listaVendedores)
            {
                ven.PuntajeAtencion = (int)Math.Round(AlmacenReclamos.CalcularPromedio(ven.Usuario));
            }

            dgvVendedorAdmin.Columns.Clear();

            dgvVendedorAdmin.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "Usuario",
                DataPropertyName = "Usuario"
            });

            dgvVendedorAdmin.Columns.Add(new DataGridViewTextBoxColumn()
            {
                HeaderText = "ID",
                DataPropertyName = "IdVendedor"
            });

            dgvVendedorAdmin.Columns.Add(new DataGridViewTextBoxColumn()
            { 
                HeaderText = "Puntaje Promedio",
                DataPropertyName = "PuntajeAtencion"
            });

            this.dgvVendedorAdmin.DataSource = null;
            this.dgvVendedorAdmin.DataSource = listaVendedores;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            GestorUsuarios gestor = new GestorUsuarios();
            string usuario = txtUsuario.Text;
            string contraseña = txtContraseña.Text;
            int id = int.Parse(txtID.Text);

            Vendedor nuevo = new Vendedor(usuario, contraseña);
            nuevo.IdVendedor = (int)id;

            NotificarObservadores("Registro vendedor", usuario, $"Se registró el vendedor {usuario}");

            listadeusuarios.Add(nuevo);
            gestor.GuardarUsuario(nuevo);
            CargarLista();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            var seleccionado = (Vendedor)dgvVendedorAdmin.CurrentRow.DataBoundItem;
            GestorUsuarios gestor = new GestorUsuarios();

            seleccionado.Usuario = txtUsuario.Text;
            if (!string.IsNullOrEmpty(txtContraseña.Text))
            {
                seleccionado.PassHash = Encriptador.EncriptarPassword(txtContraseña.Text);
            }
            seleccionado.IdVendedor = int.Parse(txtID.Text);

            gestor.ModificarUsuario(seleccionado);
            CargarLista();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            var seleccionado = (Vendedor)dgvVendedorAdmin.CurrentRow.DataBoundItem;
            GestorUsuarios gestor = new GestorUsuarios();

            //Confirmación de eliminación
            if (MessageBox.Show($"¿Está seguro de eliminar al cliente {seleccionado.Usuario}?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                listadeusuarios.Remove(seleccionado);
                gestor.EliminarUsuario(seleccionado);
                CargarLista();
            }
        }
    }
}
