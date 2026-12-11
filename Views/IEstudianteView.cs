using System.Collections.Generic;
using UniversidadApp.Modelo;

namespace UniversidadApp.Views
{
    public interface IEstudianteView
    {
        string NombreEstudiante { get; }
        string ApellidoEstudiante { get; }
        string CorreoEstudiante { get; }

        void MostrarEstudiantes(List<Estudiante> estudiantes);
        void MostrarError(string mensaje);
        void MostrarMensaje(string mensaje);
        void LimpiarCampos();
    }
}