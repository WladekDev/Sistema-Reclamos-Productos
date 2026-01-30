using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BE
{
    public class Administrador : Persona
    {
       public Administrador(int id, string usuario, string passhash, bool esHash) : base(id, usuario, passhash, esHash)
        {
            
        }
    }
}
