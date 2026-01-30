using BE;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BLL
{
    public static class GestorXML
    {
        private static string archivoXML = "Usuarios.xml";

        // Guardar la lista de usuarios a XML
        public static void ExportarUsuarios(List<Persona> usuarios)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<PersonaSerializable>));

            // Convertimos la lista de Persona a lista serializable
            List<PersonaSerializable> serializables = new List<PersonaSerializable>();
            foreach (var u in usuarios)
            {
                serializables.Add(new PersonaSerializable(u));
            }

            using (StreamWriter writer = new StreamWriter(archivoXML))
            {
                serializer.Serialize(writer, serializables);
            }
        }

        public static List<Persona> ImportarUsuarios()
        {
            if (!File.Exists(archivoXML))
                return new List<Persona>();

            XmlSerializer serializer = new XmlSerializer(typeof(List<PersonaSerializable>));
            using (StreamReader reader = new StreamReader(archivoXML))
            {
                var serializables = (List<PersonaSerializable>)serializer.Deserialize(reader);
                List<Persona> usuarios = new List<Persona>();
                foreach (var s in serializables)
                {
                    usuarios.Add(s.ToPersona());
                }
                return usuarios;
            }
        }
    }
}
