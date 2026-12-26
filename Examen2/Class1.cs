using System;
using MySql.Data.MySqlClient;

namespace Examen2
{
    public class Conexion
    {
        // La contraseña no va en el código. Se lee de una variable de entorno (ver README.md).
        private readonly string cadena =
            Environment.GetEnvironmentVariable("BIBLIOTECA_DB")
            ?? throw new InvalidOperationException("Falta la variable de entorno BIBLIOTECA_DB. Revisa README.md.");

        public MySqlConnection GetConexion()
        {
            return new MySqlConnection(cadena);
        }
    }
}