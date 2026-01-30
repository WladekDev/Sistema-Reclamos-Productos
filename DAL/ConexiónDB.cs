using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace DAL
{
    public class ConexionDB
    {   
        SqlConnection conn = new SqlConnection("Server=localhost;Database=ReclamosDB;Trusted_Connection=True;");

        public SqlConnection Conectar()
        {
            conn.Open();
            return conn;
        }

        public SqlConnection Desconectar()
        {
            conn.Close();
            return conn;
        }
    }
}
