using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class ReclamoSimple : CategoriaReclamo
    {
        public override void Agregar(CategoriaReclamo c) => throw new NotImplementedException();
        public override void Quitar(CategoriaReclamo c) => throw new NotImplementedException();
        public override List<CategoriaReclamo> ObtenerHijos() => new List<CategoriaReclamo>();
    }
}
