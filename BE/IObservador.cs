using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public interface IObservador
    {
        void Actualizar(string accion, string usuario, string detalle);
    }
}
