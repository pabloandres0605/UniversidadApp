using System;
using System.Collections.Generic;
using UniversidadApp.Modelo;
using UniversidadApp.Repositories;
using UniversidadApp.Views;

namespace UniversidadApp.Presentadores
{
    public class EstudiantePresenter
    {
        private readonly IEstudianteView _vista;
        private readonly IEstudianteRepository _repository;

        public EstudiantePresenter(IEstudianteView vista, IEstudianteRepository? repository = null)
        {
            _vista = vista;

            string connString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Universidad;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30";
            _repository = repository ?? new EstudianteRepository(connString);
        }

        public void CargarEstudiantes()
        {
            try
            {
                List<Estudiante> lista = _repository.ObtenerTodos();
                _vista.MostrarEstudiantes(lista);
            }
            catch (Exception ex)
            {
                _vista.MostrarError("Ocurrió un error: " + ex.Message);
            }
        }

        public void AgregarEstudiante()
        {
            try
            {
                string nombre = _vista.NombreEstudiante.Trim();
                string apellido = _vista.ApellidoEstudiante.Trim();
                string correo = _vista.CorreoEstudiante.Trim();

                if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(apellido) || string.IsNullOrWhiteSpace(correo))
                {
                    _vista.MostrarError("Completa Nombre, Apellido y Correo.");
                    return;
                }

                Estudiante nuevoEstudiante = new()
                {
                    Nombre = nombre,
                    Apellido = apellido,
                    Correo = correo
                };

                _repository.Insertar(nuevoEstudiante);
                _vista.LimpiarCampos();
                _vista.MostrarMensaje("Estudiante agregado correctamente.");
                CargarEstudiantes();
            }
            catch (Exception ex)
            {
                _vista.MostrarError("Ocurrió un error al agregar: " + ex.Message);
            }
        }
    }
}