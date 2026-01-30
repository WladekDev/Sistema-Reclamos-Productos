using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class AlmacenMensajes
    {
        public static List<Mensaje> CargarMensajes(int idReclamo)
        {
            var conectar = new ConexionDB();
            var conexion = conectar.Conectar();

            var lista = new List<Mensaje>();
            string query = @"SELECT IdMensaje, IdReclamo, IdEmisor, Fecha, Contenido
                            FROM Mensaje
                            WHERE IdReclamo = @IdReclamo
                            ORDER BY Fecha ASC";

            using (SqlCommand comando = new SqlCommand(query, conexion))
            {
                comando.Parameters.AddWithValue("@IdReclamo", idReclamo);

                using (SqlDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int idEmisor = reader.IsDBNull(reader.GetOrdinal("IdEmisor")) ? 0 : Convert.ToInt32(reader["IdEmisor"]);
                        lista.Add(new Mensaje(Convert.ToInt32(reader["IdMensaje"]),
                                              Convert.ToInt32(reader["IdReclamo"]),
                                              idEmisor,
                                              Convert.ToDateTime(reader["Fecha"]),
                                              reader["Contenido"].ToString()
                        ));
                    }
                }
            }
            conectar.Desconectar();
            return lista;
        }

        public static void GuardarMensaje(Mensaje mensaje)
        {

            if (mensaje == null) throw new ArgumentNullException(nameof(mensaje));
            if (mensaje.IdReclamo <= 0) throw new InvalidOperationException("IdReclamo inválido. Asegure que el reclamo existe y que se ha cargado su Id antes de enviar un mensaje.");

            var conectar = new ConexionDB();
            var conexion = conectar.Conectar();

            string query = @"INSERT INTO Mensaje (IdReclamo, IdEmisor, Fecha, Contenido)
                             VALUES (@IdReclamo, @IdEmisor, @Fecha, @Contenido)";

            using (SqlCommand comando = new SqlCommand(query, conexion))
            {
                comando.Parameters.AddWithValue("@IdReclamo", mensaje.IdReclamo);
                comando.Parameters.AddWithValue("@IdEmisor", mensaje.Emisor);
                comando.Parameters.AddWithValue("@Fecha", mensaje.Fecha);
                comando.Parameters.AddWithValue("@Contenido", mensaje.Contenido);

                comando.ExecuteNonQuery();
            }

            conectar.Desconectar();
        }
    }
}
