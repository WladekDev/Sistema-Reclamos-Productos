using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Mensaje
    {
        public int IdMensaje { get; set; }
        public int IdReclamo { get; set; }
        public int Emisor { get; set; }
        public DateTime Fecha { get; set; }
        public string Contenido { get; set; }

        public Mensaje(int idmensaje, int idreclamo, int emisor, DateTime fecha, string contenido)
        {
            IdMensaje = idmensaje;
            IdReclamo = idreclamo;
            Emisor = emisor;
            Fecha = fecha;
            Contenido = contenido;
        }

        public Mensaje(int idreclamo, int emisor, string contenido)
        {
            IdReclamo = idreclamo;
            Emisor = emisor;
            Fecha = DateTime.Now;
            Contenido = contenido;
        }
    }
}
