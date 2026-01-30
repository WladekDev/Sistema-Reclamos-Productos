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
    public partial class FormRecuperar : Form
    {
        public FormRecuperar()
        {
            InitializeComponent();
        }

        private void btnRecuperarClave_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text;
            string email = txtEmail.Text;
            //Validar email
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                throw new ArgumentException("Email inválido");
            }

            GestorUsuarios gestor = new GestorUsuarios();
            Persona p = gestor.CargarUsuarios()
                               .FirstOrDefault(u => u.Usuario == usuario && u.Email == email);

            if (p == null)
            {
                MessageBox.Show("Usuario o email incorrectos.");
                return;
            }
            //Crear contraseña aleatoria de 8 caracteres
            string tempPassword = Guid.NewGuid().ToString().Substring(0, 8);

            MessageBox.Show($"Contraseña temporal enviada: {tempPassword}\nEl usuario deberá cambiarla al iniciar sesión.");
            //Guardar contraseña temporal encriptada
            p.PassHash = Encriptador.EncriptarPassword(tempPassword);

            gestor.ModificarUsuario(p);
        }
    }
}
