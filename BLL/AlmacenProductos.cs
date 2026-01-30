using BE;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class AlmacenProductos : AlmacenDataSet
    {
        public static List<Producto> Cargar()
        {
            var conectar = new ConexionDB();
            var conexion = conectar.Conectar();

            var productos = new List<Producto>();
            string query = "SELECT IdProducto, Nombre, Cantidad FROM Producto";

            using (SqlCommand comando = new SqlCommand(query, conexion))
            {
                using (SqlDataReader reader = comando.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["IdProducto"].ToString());
                        string nombre = reader["Nombre"].ToString();
                        int cantidad = Convert.ToInt32(reader["Cantidad"].ToString());

                        productos.Add(new Producto(id, nombre, cantidad));
                    }
                }
            }
            conectar.Desconectar();
            return productos;
        }

        private SqlDataAdapter _dataAdapter;

        //DataSet
        public override void Cargar(DataSet ds)
        {
            ConexionDB conectar = new ConexionDB();
            SqlConnection conexion = conectar.Conectar();
            string query = "SELECT IdProducto, Nombre, Cantidad FROM Producto";

            _dataAdapter = new SqlDataAdapter(query, conexion);

            _dataAdapter.Fill(ds, "Producto");
            conectar.Desconectar();
        }

        public void GuardarCambios(DataSet ds)
        {
            SqlCommandBuilder builder = new SqlCommandBuilder(_dataAdapter);
            _dataAdapter.Update(ds, "Producto");
        }



        //Guarda un nuevo producto en la base de datos
        public static void GuardarProducto(Producto producto)
        {
            var conectar = new ConexionDB();
            SqlConnection conexion = conectar.Conectar();

            string query = @"INSERT INTO Producto (Nombre, Cantidad)
                            VALUES (@Nombre, @Cantidad)";

            using (SqlCommand comando = new SqlCommand(query, conexion))
            {
                comando.Parameters.AddWithValue("@Nombre", producto._nombree);
                comando.Parameters.AddWithValue("@Cantidad", producto.cantidad);

                comando.ExecuteNonQuery();
            }
            conectar.Desconectar();
        }

        public static void ModificarProducto(Producto producto)
        {
            var conectar = new ConexionDB();
            SqlConnection conexion = conectar.Conectar();

            string query = @"UPDATE Producto 
                            SET Nombre = @Nombre, Cantidad = @Cantidad
                            WHERE IdProducto = @IdProducto";

            using (SqlCommand comando = new SqlCommand(query, conexion))
            {
                comando.Parameters.AddWithValue("@IdProducto", producto._idproducto);
                comando.Parameters.AddWithValue("@Nombre", producto._nombree);
                comando.Parameters.AddWithValue("@Cantidad", producto.cantidad);

                comando.ExecuteNonQuery();
            }
            conectar.Desconectar();
        }
    }
}
