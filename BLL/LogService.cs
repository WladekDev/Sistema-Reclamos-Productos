using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BE;
using DAL;

namespace BLL
{
    public class LogService : IObservador
    {
        //Singleton
        private static LogService _instancia;
        private static readonly object _lock = new object();
        private List<string> _registros = new List<string>();

        private LogService() { }

        public static LogService Instancia
        {
            get
            {
                lock (_lock)
                {
                    if (_instancia == null)
                        _instancia = new LogService();
                    return _instancia;
                }
            }
        }

        public void Actualizar(string accion, string usuario, string detalle)
        {
            try
            {
                var conectar = new ConexionDB();
                var conexion = conectar.Conectar();

                string query = @"INSERT INTO LogEventos (Fecha, Usuario, Accion, Detalle)
                                VALUES (@Fecha, @Usuario, @Accion, @Detalle)";

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@Fecha", DateTime.Now);
                    comando.Parameters.AddWithValue("@Usuario", (object)usuario ?? DBNull.Value);
                    comando.Parameters.AddWithValue("@Accion", accion);
                    comando.Parameters.AddWithValue("@Detalle", detalle);
                    comando.ExecuteNonQuery();
                }

                conectar.Desconectar();
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Error al registrar log: {ex.Message}");
            }
            
        }

        //DataTable y SqlDataAdapter
        public DataTable CargarLogs()
        {
            var dt = new DataTable();

            try
            {
                var conectar = new ConexionDB();
                var conexion = conectar.Conectar();

                string query = "SELECT Fecha, Usuario, Accion, Detalle FROM LogEventos ORDER BY Fecha DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, conexion);
                da.Fill(dt);

                conectar.Desconectar();          
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener logs: {ex.Message}");
            }

            return dt;
        }
    }
}
