using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BE
{
    public interface IInicioSesion
    {
        bool IniciarSesion(string usuario, string passhash);

    

        
    }
}