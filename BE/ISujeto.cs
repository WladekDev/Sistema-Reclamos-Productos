using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public interface ISujeto
    {
        void AgregarObservador(IObservador o);
        void QuitarObservador(IObservador o);
        void NotificarObservadores(string accion, string usuario, string detalle);
    }
}
