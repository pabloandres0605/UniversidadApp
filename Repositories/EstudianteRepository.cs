using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using UniversidadApp.Modelo;

namespace UniversidadApp.Repositories
{
    public class EstudianteRepository : IEstudianteRepository
    {
        private readonly string _connString;

        public EstudianteRepository(string connString)
        {
            if (string.IsNullOrWhiteSpace(connString))
            {
                throw new ArgumentException("La cadena de conexión no puede estar vacía.", nameof(connString));
            }

            _connString = connString;
        }

        public List<Estudiante> BuscarPorNombre(string filtro)
        {
            throw new NotImplementedException();
        }

        public int Insertar(Estudiante estudiante)
        {
            using SqlConnection conexion = new(_connString);
            string query = "INSERT INTO Estudiante (Nombre, Apellido, Correo) VALUES (@Nombre, @Apellido, @Correo)";
            using SqlCommand comando = new(query, conexion);

            comando.Parameters.AddWithValue("@Nombre", estudiante.Nombre);
            comando.Parameters.AddWithValue("@Apellido", estudiante.Apellido);
            comando.Parameters.AddWithValue("@Correo", estudiante.Correo);

            conexion.Open();
            return comando.ExecuteNonQuery();
        }

        public List<Estudiante> ObtenerTodos()
        {
            List<Estudiante> lista = [];
            using SqlConnection conexion = new(_connString);
            string query = "SELECT Id, Nombre, Apellido, Correo FROM Estudiante";
            using SqlCommand comando = new(query, conexion);
            conexion.Open();
            using SqlDataReader reader = comando.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Estudiante
                {
                    Id = (int)reader["Id"],
                    Nombre = reader["Nombre"]?.ToString() ?? string.Empty,
                    Apellido = reader["Apellido"]?.ToString() ?? string.Empty,
                    Correo = reader["Correo"]?.ToString() ?? string.Empty
                });
            }
            return lista;
        }
    }
}