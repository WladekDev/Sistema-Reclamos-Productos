using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace WindowsFormsApp1
{
    public partial class ListaClientes: Form
    {
        List<Persona> listadeusuarios;
        private Persona usuarioLogueado;
        public ListaClientes(List<Persona> listausuarios, Persona user)
        {
            InitializeComponent();
            listadeusuarios = listausuarios;
            this.usuarioLogueado = user;
            CargarLista();
            dgvClientesAdmin.ReadOnly = true;
            IdiomaHelper.Aplicar(this);
            dgvClientesAdmin.Columns["PassHash"].Visible = false;

        }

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
            var clienteSeleccionado = (Comprador)dgvClientesAdmin.CurrentRow.DataBoundItem;
            if(clienteSeleccionado != null)
            {
                txtUsuario.Text = clienteSeleccionado.Usuario;
                txtEmail.Text = clienteSeleccionado.Email;
                txtNombre.Text = clienteSeleccionado.Nombre;
                txtApellido.Text = clienteSeleccionado.Apellido;
                txtTelefono.Text = clienteSeleccionado.Telefono;
                txtDNI.Text = clienteSeleccionado.DNI.ToString();
            }
        }

        List<Comprador> listacompradores = new List<Comprador>();

        private void CargarLista()
        {
            listacompradores.Clear();
            foreach(var a in listadeusuarios)
            {
                if(a is Comprador)
                {
                    listacompradores.Add((Comprador)a);
                }
            }

            this.dgvClientesAdmin.DataSource = null;
            this.dgvClientesAdmin.DataSource = listacompradores;
            dgvClientesAdmin.Columns["Contra"].HeaderText = "Contraseña";
            dgvClientesAdmin.Columns["Email"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            GestorUsuarios gestor = new GestorUsuarios();
            

            string usuario = txtUsuario.Text;
            string contraseña = txtContraseña.Text;
            string email = txtEmail.Text;
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                throw new ArgumentException("Email inválido");
            }
            string nombre = txtNombre.Text;
            string apellido = txtApellido.Text;
            string telefono = txtTelefono.Text;
            double dni = double.Parse(txtDNI.Text);

            Comprador nuevo = new Comprador(usuario, contraseña, nombre, apellido, dni, email, telefono);

            NotificarObservadores("Registro", usuario, $"Se registró el usuario {usuario}");

            listadeusuarios.Add(nuevo);
            gestor.GuardarUsuario(nuevo);
            CargarLista();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            var seleccionado = (Comprador)dgvClientesAdmin.CurrentRow.DataBoundItem;
            GestorUsuarios gestor = new GestorUsuarios();

            seleccionado.Usuario = txtUsuario.Text;
            if (!string.IsNullOrEmpty(txtContraseña.Text))
            {
                seleccionado.PassHash = Encriptador.EncriptarPassword(txtContraseña.Text);
            }
            seleccionado.Email = txtEmail.Text;
            if (!Regex.IsMatch(seleccionado.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                throw new ArgumentException("Email inválido");
            }
            seleccionado.Nombre = txtNombre.Text;
            seleccionado.Apellido = txtApellido.Text;
            seleccionado.DNI = double.Parse(txtDNI.Text);
            seleccionado.Telefono = txtTelefono.Text;

            gestor.ModificarUsuario(seleccionado);
            CargarLista();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            var seleccionado = (Comprador)dgvClientesAdmin.CurrentRow.DataBoundItem;
            GestorUsuarios gestor = new GestorUsuarios();

            //Confirmación de eliminación
            if (MessageBox.Show($"¿Está seguro de eliminar al cliente {seleccionado.Nombre} {seleccionado.Apellido}?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                listadeusuarios.Remove(seleccionado);
                gestor.EliminarUsuario(seleccionado);
                CargarLista();
            }
        }

        private void btnImportarXML_Click(object sender, EventArgs e)
        {
            listadeusuarios = GestorXML.ImportarUsuarios();
            MessageBox.Show($"Se importaron {listadeusuarios.Count} usuarios desde XML.");
        }

        private void btnExportarXML_Click(object sender, EventArgs e)
        {
            GestorXML.ExportarUsuarios(listadeusuarios);
            MessageBox.Show("Usuarios exportados a XML correctamente.");
        }
    }
}
