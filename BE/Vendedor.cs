using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BE
{
    public class Vendedor : Persona
    {
		private int _PuntajeAtencion;
		public int PuntajeAtencion
		{
			get { return _PuntajeAtencion; }
			set { _PuntajeAtencion = value; }
		}

		public int IdVendedor
		{
            get { return IdPersona; }
            set { IdPersona = value; }
        }

		public int PromediarPuntos { get; set; }

		public List<ReclamoEscrito> ReclamosAsignados { get;set; } = new List<ReclamoEscrito>();

        public Vendedor(int id, string usuario, string contra, bool esHash) : base(id, usuario, contra, esHash)
        {
        }

		public Vendedor(string usuario, string contra) : base(usuario, contra)
		{
        }	
    }
}