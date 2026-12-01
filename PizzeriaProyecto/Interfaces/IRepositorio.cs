using System;
using System.Collections.Generic;
using System.Text;
using PizzeriaProyecto.Models;

namespace PizzeriaProyecto.Interfaces;

public interface IRepositorio<T> where T : EntidadBase
{
    Task<List<T>> ObtenerTodosAsync();

    Task<T?> ObtenerPorIdAsync(int id);

    Task AgregarAsync(T entidad);

    Task ActualizarAsync(T entidad);

    Task EliminarAsync(int id);
}