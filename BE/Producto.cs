using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BE
{
    public class Producto
    {
		private int idproducto;
		public int _idproducto
		{
			get { return idproducto; }
			set { idproducto = value; }
		}

		private string nombree;
		public string _nombree
		{
			get { return nombree; }
			set { nombree = value; }
		}
		
		private int _cantidad;
		public int cantidad
		{
			get { return _cantidad; }
			set { _cantidad = value; }
		}

        public Producto(int id, string nombre, int cant)
        {
			_idproducto = id;
			_nombree = nombre;
			cantidad = cant;
        }
    }
}