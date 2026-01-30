using BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public static class IdiomaHelper
    {
        public static void Aplicar(Control control)
        {
            foreach (Control c in control.Controls)
            {
                string nuevoTexto = IdiomaManager.recursos.GetString(c.Name);
                if (!string.IsNullOrEmpty(nuevoTexto))
                {
                    c.Text = nuevoTexto;
                }
                if(c.Controls.Count > 0)
                {
                    Aplicar(c);
                }
            }
        }
    }
}
