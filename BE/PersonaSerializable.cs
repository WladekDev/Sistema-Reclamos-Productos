using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BE
{
    [Serializable]
    public class PersonaSerializable
    {
        [XmlElement("IdPersona")]
        public int IdPersona { get; set; }
        [XmlElement("Usuario")]
        public string Usuario { get; set; }
        [XmlElement("PassHash")]
        public string PassHash { get; set; }
        [XmlElement("Nombre")]
        public string Nombre { get; set; }
        [XmlElement("Apellido")]
        public string Apellido { get; set; }
        [XmlElement("DNI")]
        public double DNI { get; set; }
        [XmlElement("Email")]
        public string Email { get; set; }
        [XmlElement("Telefono")]
        public string Telefono { get; set; }
        [XmlElement("Prioridad")]
        public int Prioridad { get; set; }

        public PersonaSerializable() { }

        public PersonaSerializable(Persona p)
        {
            IdPersona = p.IdPersona;
            Usuario = p.Usuario;
            PassHash = p.PassHash;
            Nombre = p.Nombre;
            Apellido = p.Apellido;
            DNI = p.DNI;
            Email = p.Email;
            Telefono = p.Telefono;

            if (p is Administrador) Prioridad = 3;
            else if (p is Vendedor) Prioridad = 2;
            else Prioridad = 1;
        }

        public Persona ToPersona()
        {
            switch (Prioridad)
            {
                case 3:
                    return new Administrador(IdPersona, Usuario, PassHash, true);
                case 2:
                    return new Vendedor(IdPersona, Usuario, PassHash, true);
                case 1:
                    return new Comprador(IdPersona, Usuario, PassHash, true, Nombre, Apellido, DNI, Email, Telefono);
                default:
                    throw new Exception("Tipo de usuario desconocido");
            }
        }
    }
}
