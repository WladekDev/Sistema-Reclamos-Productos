using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class ReclamoEscrito
    {
        public int IdReclamo { get; set; }
        public string NombreComprador { get; set; }
        public int IdComprador { get; set; }
        public string Producto { get; set; }
        public int IdProducto { get; set; }
        public string VendedorAsignado { get; set; }
        public int IdVendedor { get; set; }
        public string TipoReclamo { get; set; }
        public DateTime FechaRecibo { get; set; }
        public string DetalleReclamo { get; set; }
        public string MedioDePago { get; set; }
        public decimal Importe { get; set; }
        public int? Puntuacion { get; set; }

        public ReclamoEscrito(string nombreComprador, string producto, string vendedorAsignado, string treclamo, DateTime fecharecibo, string dreclamo, string medioDePago, decimal importe, int? puntuacion)
        {
            NombreComprador = nombreComprador;
            Producto = producto;
            VendedorAsignado = vendedorAsignado;
            TipoReclamo = treclamo;
            FechaRecibo = fecharecibo;
            DetalleReclamo = dreclamo;
            MedioDePago = medioDePago;
            Importe = importe;
            Puntuacion = puntuacion;
        }
    }
}
