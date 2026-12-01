using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using PizzeriaProyecto.Data;
using PizzeriaProyecto.Interfaces;
using PizzeriaProyecto.Models;

namespace PizzeriaProyecto.Repositories;

public class Repositorio<T> : IRepositorio<T>
    where T : EntidadBase
{
    private readonly IDbContextFactory<PizzeriaBdContext> _factory;

    public Repositorio(IDbContextFactory<PizzeriaBdContext> factory)
    {
        _factory = factory;
    }

    public async Task<List<T>> ObtenerTodosAsync()
    {
        using var context = _factory.CreateDbContext();

        return await context.Set<T>().ToListAsync();
    }

    public async Task<T?> ObtenerPorIdAsync(int id)
    {
        using var context = _factory.CreateDbContext();

        return await context.Set<T>().FindAsync(id);
    }

    public async Task AgregarAsync(T entidad)
    {
        using var context = _factory.CreateDbContext();

        context.Set<T>().Add(entidad);

        await context.SaveChangesAsync();
    }

    public async Task ActualizarAsync(T entidad)
    {
        using var context = _factory.CreateDbContext();

        context.Set<T>().Update(entidad);

        await context.SaveChangesAsync();
    }

    public async Task EliminarAsync(int id)
    {
        using var context = _factory.CreateDbContext();

        var entidad = await context.Set<T>().FindAsync(id);

        if (entidad != null)
        {
            context.Set<T>().Remove(entidad);

            await context.SaveChangesAsync();
        }
    }
}
