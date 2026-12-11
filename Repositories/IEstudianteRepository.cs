using System.Collections.Generic;
using UniversidadApp.Modelo;

namespace UniversidadApp.Repositories
{
    public interface IEstudianteRepository
    {
        List<Estudiante> BuscarPorNombre(string filtro);
        int Insertar(Estudiante estudiante);
        List<Estudiante> ObtenerTodos();
    }
}


//Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30