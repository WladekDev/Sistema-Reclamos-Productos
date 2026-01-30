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
using BE;
using BLL;

namespace WindowsFormsApp1
{
    public partial class Login : Form, ISujeto
    {
        
        public Login()
        {
            InitializeComponent();
            IdiomaHelper.Aplicar(this);
        }

        private List<IObservador> _observadores = new List<IObservador>();

        public void AgregarObservador(IObservador o) => _observadores.Add(o);
        public void QuitarObservador(IObservador o) => _observadores.Remove(o);
        public void NotificarObservadores(string accion, string usuario, string detalle)
        {
            foreach (var obs in _observadores)
                obs.Actualizar(accion, usuario, detalle);
        }

        public Persona UsuarioAutenticado { get; private set; }

        public List<Persona> usuarios = new List<Persona>();

        private void login_Load(object sender, EventArgs e)
        {
            var gestor = new GestorUsuarios();
            usuarios = gestor.CargarUsuarios();

            AgregarObservador(LogService.Instancia);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string useringresado = txtUsuario.Text.Trim();
            string contraseñaingresada = txtContra.Text;

            var gestor = new GestorUsuarios();
            usuarios = gestor.CargarUsuarios();

            bool loginexitoso = false;

            foreach(var user in usuarios)
            {
                if(user.IniciarSesion(useringresado, contraseñaingresada))
                {
                    UsuarioAutenticado = user;
                    loginexitoso = true;

                    NotificarObservadores("Inicio de sesión", useringresado, $"El usuario {useringresado} inició sesión.");

                    if (user is Administrador)
                    {
                        MessageBox.Show("Bienvenido Administrador");
                        DialogResult = DialogResult.OK;
                        return;
                    }
                    else if(user is Vendedor)
                    {
                        MessageBox.Show("Bienvenido vendedor");
                        DialogResult = DialogResult.OK;
                        return;
                    }
                    else if(user is Comprador)
                    {
                        MessageBox.Show("Bienvenido cliente");
                        DialogResult = DialogResult.OK;
                        return;
                    }
                }
            }

            if (!loginexitoso)
            {
                MessageBox.Show("Usuario o contraseña incorrectos");
                txtUsuario.Clear();
                txtContra.Clear();
                txtUsuario.Focus();
            }
        }

        private void btnRegistrarse_Click(object sender, EventArgs e)
        {
            FormRegistrarse Fr = new FormRegistrarse(usuarios);
            Fr.Show();
        }

        private void btnRecuperarClave_Click(object sender, EventArgs e)
        {
            FormRecuperar Fr = new FormRecuperar();
            Fr.Show();
        }
    }
}
