using System;
using System.Collections.Generic;
using System.Text;


namespace UniversidadApp.Modelo
{
    public class Estudiante
    {
        public int Id { get; set; }
        public required string Nombre { get; set; }
        public required string Apellido { get; set; }
        public required string Correo { get; set; }
    }
}
