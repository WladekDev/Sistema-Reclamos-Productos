using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using BE;
using DAL;
using System.Data.SqlClient;
using System.Web;

namespace BLL
{
    public class GestorUsuarios : ISujeto
    {

        private List<IObservador> _observadores = new List<IObservador>();

        public void AgregarObservador(IObservador o) => _observadores.Add(o);
        public void QuitarObservador(IObservador o) => _observadores.Remove(o);
        public void NotificarObservadores(string accion, string usuario, string detalle)
        {
            foreach (var obs in _observadores)
                obs.Actualizar(accion, usuario, detalle);
        }

        public List<Persona> CargarUsuarios()
        {
            var conectar = new ConexionDB();
            var conexion = conectar.Conectar();

            var usuarios = new List<Persona>();
            string query = "SELECT IdPersona, DNI, Prioridad, Usuario, PasswordHash, Nombre, Apellido, Telefono, Email FROM Persona";
            using (SqlCommand comando = new SqlCommand(query, conexion))
            {
                using (SqlDataReader reader = comando.ExecuteReader())
                {

                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["IdPersona"].ToString());
                        double dni = Convert.ToDouble(reader["DNI"].ToString());
                        int prioridad = Convert.ToInt32(reader["Prioridad"].ToString());
                        string usuario = reader["Usuario"].ToString();
                        string passwordHash = reader["PasswordHash"].ToString();
                        string telefono = reader["Telefono"].ToString();
                        string nombre = reader["Nombre"].ToString();
                        string apellido = reader["Apellido"].ToString();
                        string email = reader["Email"].ToString();


                        switch (prioridad)
                        {
                            case 3:
                                usuarios.Add(new Administrador(id, usuario, passwordHash, true));
                                break;
                            case 2:
                                var v = new Vendedor(id, usuario, passwordHash, true);
                                usuarios.Add(v);
                                break;
                            case 1:
                                usuarios.Add(new Comprador(id, usuario, passwordHash, true, nombre, apellido, dni, email, telefono));
                                break;
                        }

                    }
                }
            }
            conectar.Desconectar();

            return usuarios;
        }

        public void GuardarUsuario(Persona usuario)
        {
            var conectar = new ConexionDB();
            string hash;
            if (usuario.PassHash.Length == 44)
            {
                hash = usuario.PassHash;
            }
            else
            {
                hash = Encriptador.EncriptarPassword(usuario.PassHash);
            }
            usuario.PassHash = hash;

            SqlConnection conexion = conectar.Conectar();

            string query = @"INSERT INTO Persona (DNI, Prioridad, Usuario, Nombre, Apellido, Telefono, Email, PasswordHash)
                            VALUES (@DNI, @Prioridad, @Usuario, @Nombre, @Apellido, @Telefono, @Email, @PasswordHash);
                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlCommand comando = new SqlCommand(query, conexion))
            {
                comando.Parameters.AddWithValue("@DNI", usuario.DNI);
                comando.Parameters.AddWithValue("@Prioridad", usuario is Administrador ? 3 : usuario is Vendedor ? 2 : 1);
                comando.Parameters.AddWithValue("@Usuario", usuario.Usuario);
                comando.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                comando.Parameters.AddWithValue("@Apellido", usuario.Apellido);
                comando.Parameters.AddWithValue("@Telefono", usuario.Telefono);
                comando.Parameters.AddWithValue("@Email", usuario.Email);
                comando.Parameters.AddWithValue("@PasswordHash", hash);

                int nuevoId = Convert.ToInt32(comando.ExecuteScalar());
                usuario.IdPersona = nuevoId;
            }

            if(usuario is Comprador)
            {
                string query2 = @"INSERT INTO Comprador (IdComprador)
                            VALUES (@IdComprador);";

                using (SqlCommand comandoComprador = new SqlCommand(query2, conexion))
                {
                    comandoComprador.Parameters.AddWithValue("@IdComprador", usuario.IdPersona);
                    comandoComprador.ExecuteNonQuery();
                }
                conectar.Desconectar();
            }
            conectar.Desconectar();

            NotificarObservadores("Alta de usuario", usuario.Usuario, $"Se creó el usuario {usuario.Nombre} {usuario.Apellido}");
        }

        public void ModificarUsuario(Persona usuario)
        {
            var conectar = new ConexionDB();
            string hash;
            if (usuario.PassHash.Length == 44)
            {
                hash = usuario.PassHash;
            }
            else
            {
                hash = Encriptador.EncriptarPassword(usuario.PassHash);
            }

            SqlConnection conexion = conectar.Conectar();

            string query = @"UPDATE Persona SET DNI = @DNI, Usuario = @Usuario, PasswordHash = @PasswordHash, Nombre = @Nombre, Apellido = @Apellido, Telefono = @Telefono, Email = @Email
                             WHERE IdPersona = @IdPersona";

            using (SqlCommand comando = new SqlCommand(query, conexion))
            {
                comando.Parameters.AddWithValue("@IdPersona", usuario.IdPersona);
                comando.Parameters.AddWithValue("@DNI", usuario.DNI);
                comando.Parameters.AddWithValue("@Usuario", usuario.Usuario);
                comando.Parameters.AddWithValue("@PasswordHash", hash);
                comando.Parameters.AddWithValue("@Nombre", usuario.Nombre);
                comando.Parameters.AddWithValue("@Apellido", usuario.Apellido);
                comando.Parameters.AddWithValue("@Telefono", usuario.Telefono);
                comando.Parameters.AddWithValue("@Email", usuario.Email);

                comando.ExecuteNonQuery();
            }
            conectar.Desconectar();

            NotificarObservadores("Modificacion de usuario", usuario.Usuario, $"Se modificó el usuario {usuario.Nombre}");
        }

        public void EliminarUsuario(Persona usuario)
        {
            var conectar = new ConexionDB();
            SqlConnection conexion = conectar.Conectar();

            
            if(usuario is Comprador)
            {
                string query2 = @"DELETE FROM Comprador WHERE IdComprador = @IdComprador";
                using(SqlCommand comandoComprador = new SqlCommand(query2, conexion))
                {
                    comandoComprador.Parameters.AddWithValue("@IdComprador", usuario.IdPersona);

                    comandoComprador.ExecuteNonQuery();
                }
            }
            string query = @"DELETE FROM Persona WHERE IdPersona = @IdPersona";
            using (SqlCommand comando = new SqlCommand(query, conexion))
            {
                comando.Parameters.AddWithValue("@IdPersona", usuario.IdPersona);

                comando.ExecuteNonQuery();
            }
            conectar.Desconectar();

            NotificarObservadores("Baja de usuario", usuario.Usuario, $"Se eliminó el usuario {usuario.Nombre}");
        }

        private static string archivo = "DatosLogin.csv";

        public static void GuardarUsuariosCSV(List<Persona> usuarios)
        {
            using (StreamWriter sw = new StreamWriter(archivo, false))
            {
                foreach (var usuario in usuarios)
                {
                    string tipo = usuario is Administrador ? "3" :
                                  usuario is Vendedor ? "2" : "1";

                    // siempre guardamos el hash
                    string linea = $"{usuario.IdPersona};{usuario.Usuario};{usuario.PassHash};{tipo}";

                    if (usuario is Comprador c)
                    {
                        linea += $"{usuario.IdPersona};{c.Nombre};{c.Apellido};{c.DNI};{c.Email};{c.Telefono}";
                    }
                    else // rellenamos campos de comprador para mantener compatibilidad
                    {
                        linea += $";-;-;0;-;-";
                    }

                    sw.WriteLine(linea);
                }
            }
        }
    }
}
