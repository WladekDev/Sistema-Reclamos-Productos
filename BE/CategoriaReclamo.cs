using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public abstract class CategoriaReclamo : IComponente
    {
        public string Nombre { get; set; }
        public abstract void Agregar(CategoriaReclamo c);
        public abstract void Quitar(CategoriaReclamo c);
        public abstract List<CategoriaReclamo> ObtenerHijos();
    }
}
