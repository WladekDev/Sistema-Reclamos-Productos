using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BE
{
    public abstract class Persona : IInicioSesion
    {
		private int _idPersona;

		public int IdPersona
		{
			get { return _idPersona; }
			set { _idPersona = value; }
        }

		private string _nombre;
		public string Nombre
		{
			get { return _nombre; }
			set { _nombre = value; }
		}

		private string _apellido;
		public string Apellido
		{
			get { return _apellido; }
			set { _apellido = value; }
		}

        private string _email;
        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        private string _telefono;
		public string Telefono
		{
			get { return _telefono; }
			set { _telefono = value; }
		}

		private double _dni;
		public double DNI
		{
			get { return _dni; }
			set { _dni = value; }
		}

		private string _usuario;
		public string Usuario
		{
			get { return _usuario; }
			set { _usuario = value; }
		}

		private string _passhash;
		public string PassHash
		{
			get { return _passhash; }
			set { _passhash = value; }
		}
		public string contra;
		public string Contra
		{
			get { return contra; }
			set { contra = value; }
		}

		public List<ReclamoEscrito> Reclamos { get; set; } = new List<ReclamoEscrito>();

		protected Persona(int id, string usuario, string contra, bool esHash)
        {
			IdPersona = id;
			Usuario = usuario;
            if (esHash)
            {
                PassHash = contra;
            }
            else
            {
                PassHash = Encriptador.EncriptarPassword(contra);
            }
        }

		protected Persona(string usuario, string contra)
		{
            Usuario = usuario;
            PassHash = Encriptador.EncriptarPassword(contra);
        }

        public bool IniciarSesion(string usuario, string passwordIngresada)
        {
			return Usuario == usuario && Encriptador.EncriptarPassword(passwordIngresada) == this.PassHash;
        }
    }
}
