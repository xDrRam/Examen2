using System;
using MySql.Data.MySqlClient;

namespace Examen2
{
    public class Conexion
    {
        private string cadena = "server=192.168.1.9;port=3307;user=root;password=ramouyed;database=db_biblioteca;";
        public MySqlConnection GetConexion()
        {
            return new MySqlConnection(cadena);
        }
    }
}