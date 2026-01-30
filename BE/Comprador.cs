using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BE
{
    public class Comprador : Persona
    {
        public int IdComprador
        {
            get { return IdPersona; }
            set { IdPersona = value; }
        }

        public Comprador(int id, string usuario, string contra, bool esHash, string nombre, string apellido, double dni, string email, string telefono) : base(id, usuario, contra, esHash)
        {
            Nombre = nombre;
            Apellido = apellido;
            DNI = dni;
            Email = email;
            Telefono = telefono;
        }

        public Comprador(string usuario, string contra, string nombre, string apellido, double dni, string email, string telefono) : base(usuario, contra)
        {
            Nombre = nombre;
            Apellido = apellido;
            DNI = dni;
            Email = email;
            Telefono = telefono;
        }
    }
}