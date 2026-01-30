using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class CategoriaCompuesta : CategoriaReclamo
    {
        private List<CategoriaReclamo> hijos = new List<CategoriaReclamo>();

        public override void Agregar(CategoriaReclamo c) => hijos.Add(c);
        public override void Quitar(CategoriaReclamo c) => hijos.Remove(c);
        public override List<CategoriaReclamo> ObtenerHijos() => hijos;
    }
}
