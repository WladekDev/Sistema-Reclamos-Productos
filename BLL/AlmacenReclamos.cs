using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using static BLL.AlmacenDataSet;


namespace BLL
{
    public class AlmacenReclamos : AlmacenDataSet, ISujeto
    {
        //Observer
        private List<IObservador> _observadores = new List<IObservador>();

        public void AgregarObservador(IObservador o) => _observadores.Add(o);
        public void QuitarObservador(IObservador o) => _observadores.Remove(o);
        public void NotificarObservadores(string accion, string usuario, string detalle)
        {
            foreach (var obs in _observadores)
                obs.Actualizar(accion, usuario, detalle);
        }

        public static List<ReclamoEscrito> CargarReclamos()
        {
            var conectar = new ConexionDB();
            var conexion = conectar.Conectar();

            var lista = new List<ReclamoEscrito>();
            string query = @"
                SELECT 
                r.IdReclamo,
                r.IdComprador,
                r.IdProducto,
                r.IdVendedor,
                perC.Usuario AS NombreComprador,
                p.Nombre AS Producto,
                perV.Usuario AS VendedorAsignado,
                r.TipoReclamo,
                r.FechaRecibo,
                r.DetalleReclamo,
                r.MedioDePago,
                r.Importe,
                r.Puntuacion
                FROM ReclamoEscrito r
                JOIN Comprador c ON r.IdComprador = c.IdComprador
                JOIN Persona perC ON c.IdComprador = perC.IdPersona
                JOIN Vendedor v ON r.IdVendedor = v.IdVendedor
                JOIN Persona perV ON v.IdVendedor = perV.IdPersona
                JOIN Producto p ON r.IdProducto = p.IdProducto";

            using (SqlCommand comando = new SqlCommand(query, conexion))
            {
                using (SqlDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int idReclamo = Convert.ToInt32(reader["IdReclamo"]);
                        int idComprador = Convert.ToInt32(reader["IdComprador"]);
                        int idProducto = Convert.ToInt32(reader["IdProducto"]);
                        int idVendedor = Convert.ToInt32(reader["IdVendedor"]);

                        string nombrecomprador = reader["NombreComprador"].ToString();
                        string producto = reader["Producto"].ToString();
                        string vendedorasignado = reader["VendedorAsignado"].ToString();
                        string tipoReclamo = reader["TipoReclamo"].ToString();
                        DateTime fechaRecibo = Convert.ToDateTime(reader["FechaRecibo"].ToString());
                        string detalleReclamo = reader["DetalleReclamo"].ToString();
                        string medioDePago = reader["MedioDePago"].ToString();
                        decimal importe = Convert.ToDecimal(reader["Importe"].ToString());
                        int? puntuacion = reader["Puntuacion"] != DBNull.Value ? (int?)Convert.ToInt32(reader["Puntuacion"].ToString()) : null;

                        var reclamo = new ReclamoEscrito(nombrecomprador, producto, vendedorasignado, tipoReclamo, fechaRecibo, detalleReclamo, medioDePago, importe, puntuacion)
                        {
                            IdReclamo = idReclamo,
                            IdComprador = idComprador,
                            IdProducto = idProducto,
                            IdVendedor = idVendedor
                        };

                        lista.Add(reclamo);
                    }
                }
            }
            conectar.Desconectar();
            return lista;
        }

        //DataSet y polimorfismo
        public override void Cargar(DataSet ds)
        {
            var conectar = new ConexionDB();
            SqlConnection conexion = conectar.Conectar();
            string query = @"
            SELECT 
                r.IdReclamo, r.IdComprador, r.IdProducto, r.IdVendedor,
                perC.Usuario AS NombreComprador,
                p.Nombre AS Producto,
                perV.Usuario AS VendedorAsignado,
                r.TipoReclamo, r.FechaRecibo,
                r.DetalleReclamo, r.MedioDePago,
                r.Importe, r.Puntuacion
            FROM ReclamoEscrito r
            JOIN Comprador c ON r.IdComprador = c.IdComprador
            JOIN Persona perC ON c.IdComprador = perC.IdPersona
            JOIN Vendedor v ON r.IdVendedor = v.IdVendedor
            JOIN Persona perV ON v.IdVendedor = perV.IdPersona
            JOIN Producto p ON r.IdProducto = p.IdProducto";

            SqlDataAdapter da = new SqlDataAdapter(query, conexion);

            da.Fill(ds, "Reclamo");
            conectar.Desconectar();
        }

        //Transaction
        public void GuardarReclamos(ReclamoEscrito reclamo)
        {
            var conectar = new ConexionDB();
            SqlConnection conexion = conectar.Conectar();
            SqlTransaction trans = conexion.BeginTransaction();

            try
            {
                //Insertar reclamo
                string query = @"INSERT INTO ReclamoEscrito 
                        (IdComprador, IdProducto, IdVendedor, TipoReclamo, FechaRecibo, DetalleReclamo, MedioDePago, Importe, Puntuacion)
                        VALUES
                        (@IdComprador, @IdProducto, @IdVendedor, @TipoReclamo, @FechaRecibo, @DetalleReclamo, @MedioDePago, @Importe, @Puntuacion);
                        SELECT CAST(SCOPE_IDENTITY() AS int);";

                //Validación decimal
                const decimal MaxImporte = 99999999.99M;
                decimal importeValue = decimal.Round(reclamo.Importe, 2);
                if (importeValue > MaxImporte || importeValue < -MaxImporte)
                    throw new ArgumentOutOfRangeException(nameof(reclamo.Importe));

                int idReclamo;

                using (SqlCommand comando = new SqlCommand(query, conexion, trans))
                {
                    comando.Parameters.AddWithValue("@IdComprador", reclamo.IdComprador);
                    comando.Parameters.AddWithValue("@IdProducto", reclamo.IdProducto);
                    comando.Parameters.AddWithValue("@IdVendedor", reclamo.IdVendedor);
                    comando.Parameters.AddWithValue("@TipoReclamo", reclamo.TipoReclamo);
                    comando.Parameters.AddWithValue("@FechaRecibo", reclamo.FechaRecibo);
                    comando.Parameters.AddWithValue("@DetalleReclamo", reclamo.DetalleReclamo);
                    comando.Parameters.AddWithValue("@MedioDePago", reclamo.MedioDePago);
                    comando.Parameters.AddWithValue("@Importe", reclamo.Importe);
                    comando.Parameters.AddWithValue("@Puntuacion", reclamo.Puntuacion ?? (object)DBNull.Value);

                    object result = comando.ExecuteScalar();
                    if (result == null || result == DBNull.Value)
                        throw new Exception("No se generó Id del reclamo.");

                    idReclamo = (int)result;
                }

                //Insertar mensaje inicial
                string mensajeInicial = $"Gracias {reclamo.NombreComprador} por contactarnos. Envie su mensaje y el vendedor asignado le contestará lo antes posible.";

                string queryMensaje = @"INSERT INTO Mensaje (IdReclamo, IdEmisor, Fecha, Contenido)
                                VALUES (@IdReclamo, @IdEmisor, @Fecha, @Contenido)";

                using (SqlCommand comandoMensaje = new SqlCommand(queryMensaje, conexion, trans))
                {
                    comandoMensaje.Parameters.AddWithValue("@IdReclamo", idReclamo);
                    comandoMensaje.Parameters.Add("@IdEmisor", SqlDbType.Int).Value = DBNull.Value;
                    comandoMensaje.Parameters.AddWithValue("@Fecha", DateTime.Now);
                    comandoMensaje.Parameters.AddWithValue("@Contenido", mensajeInicial);

                    comandoMensaje.ExecuteNonQuery();
                }

                //Obtener nombre comprador
                string nombreComprador = "";
                using (SqlCommand cmdNombre = new SqlCommand(
                    "SELECT Nombre + ' ' + Apellido FROM Persona WHERE IdPersona = @id",
                    conexion, trans))
                {
                    cmdNombre.Parameters.AddWithValue("@id", reclamo.IdComprador);
                    object res = cmdNombre.ExecuteScalar();
                    if (res != null) nombreComprador = res.ToString();
                }

                //Obtener nombre de producto
                string producto = "";
                using (SqlCommand cmdProd = new SqlCommand(
                    "SELECT Nombre FROM Producto WHERE IdProducto = @id",
                    conexion, trans))
                {
                    cmdProd.Parameters.AddWithValue("@id", reclamo.IdProducto);
                    object res = cmdProd.ExecuteScalar();
                    if (res != null) producto = res.ToString();
                }

                //Confirmar transacción
                trans.Commit();

                //Notificar a los observadores
                NotificarObservadores("Creación de reclamos", nombreComprador, $"{nombreComprador} hizo un reclamo sobre {producto}");
            }
            catch (Exception)
            {
                trans.Rollback();
                throw;
            }
            finally
            {
                conectar.Desconectar();
            }
        }

        public static double CalcularPromedio(string vendedor)
        {
            var reclamos = AlmacenReclamos.CargarReclamos();

            //Filtra los reclamos asignados al vendedor y que tienen puntuación
            var puntuaciones = reclamos
                .Where(r => r.VendedorAsignado == vendedor && r.Puntuacion.HasValue)
                .Select(r => r.Puntuacion.Value)
                .ToList();

            if (puntuaciones.Count == 0)
            {
                return 0;
            }
            
            return puntuaciones.Average();
        }
    }
}