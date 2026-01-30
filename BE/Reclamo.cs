using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BE
{
    public class Reclamo : ICloneable, IComparable<Reclamo>, IDisposable
    {
        public string Usuario { get; set; }
        public string Email { get; set; }
        public decimal Importe { get; set; }
        public DateTime Fecha { get; set; }

        public delegate void ReclamoAgregadoHandler(Reclamo r);
        public static event ReclamoAgregadoHandler ReclamoAgregado;

        public Reclamo(string usuario, string email, decimal importe)
        {
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ArgumentException("Email inválido");

            Usuario = usuario;
            Email = email;
            Importe = importe;
            Fecha = DateTime.Now;

            ReclamoAgregado?.Invoke(this);
        }

        public object Clone() => this.MemberwiseClone();

        public int CompareTo(Reclamo other) => this.Fecha.CompareTo(other.Fecha);

        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
    }
}
