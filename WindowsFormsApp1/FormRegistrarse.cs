using BE;
using BLL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class FormRegistrarse : Form
    {
        private List<Persona> usuarios;
        public FormRegistrarse(List<Persona> listaUsuarios)
        {
            InitializeComponent();
            usuarios = listaUsuarios;
        }
        private List<IObservador> _observadores = new List<IObservador>();

        public void AgregarObservador(IObservador o) => _observadores.Add(o);
        public void QuitarObservador(IObservador o) => _observadores.Remove(o);
        public void NotificarObservadores(string accion, string usuario, string detalle)
        {
            foreach (var obs in _observadores)
                obs.Actualizar(accion, usuario, detalle);
        }

        private void btnRegistrarse_Click(object sender, EventArgs e)
        {
            try
            {
                string usuario = txtUsuario.Text;
                string contraseña = txtContra.Text;
                string nombre = txtNombre.Text;
                string apellido = txtApellido.Text;
                double dni = double.Parse(txtDNI.Text);
                string email = txtEmail.Text;
                if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    throw new ArgumentException("Email inválido");
                }                  
                string telefono = txtTelefono.Text;

                Comprador nuevo = new Comprador(usuario, contraseña, nombre, apellido, dni, email, telefono);

                usuarios.Add(nuevo);

                GestorUsuarios gestor = new GestorUsuarios();

                GestorUsuarios.GuardarUsuariosCSV(usuarios);
                gestor.GuardarUsuario(nuevo);

                NotificarObservadores("Registro", usuario, $"Se registró el usuario {usuario}");

                MessageBox.Show("Registro exitoso.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar usuario: {ex.Message}");
            }
        }
    }
}
