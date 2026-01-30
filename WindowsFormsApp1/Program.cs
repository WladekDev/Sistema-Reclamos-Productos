using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Login loginForm = new Login();

            while (true)
            {
                if (loginForm.ShowDialog() == DialogResult.OK && loginForm.UsuarioAutenticado != null)
                {
                    using (var principal = new FormPrincipal(loginForm.UsuarioAutenticado, loginForm.usuarios))
                    {
                        Application.Run(principal);
                    }

                    loginForm = new Login();
                    continue;
                }
                else
                {
                    break;
                }
            }
        }
    }
}
