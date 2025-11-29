using MySql.Data.MySqlClient;
using SistemaDeRiego;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaDeRiego
{
    internal class Conexion
    {
        private static string connectionString = "Server=localhost;Database=proyecto;Uid=root;Pwd=12345678;";

        public static float ObtenerUltimoValor(string nombreColumna)
        {
            float valor = 0;
            string sqlQuery = $"SELECT {nombreColumna} FROM bitacora ORDER BY idbitacora DESC LIMIT 1";

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(sqlQuery, conn);
                    object resultado = cmd.ExecuteScalar();

                    if (resultado != null && resultado != DBNull.Value)
                    {
                        valor = Convert.ToSingle(resultado);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al leer la base de datos: " + ex.Message);
                }
            }
            return valor;
        }

      


    }
}

       
        



