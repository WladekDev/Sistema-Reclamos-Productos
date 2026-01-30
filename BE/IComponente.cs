using System.Collections.Generic;

namespace BE
{
    public interface IComponente
    {
        string Nombre { get; set; }
        void Agregar(CategoriaReclamo c);
        void Quitar(CategoriaReclamo c);
        List<CategoriaReclamo> ObtenerHijos();
    }
}