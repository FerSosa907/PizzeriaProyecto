using System;
using System.Collections.Generic;
using System.Text;
using PizzeriaProyecto.Interfaces;

namespace PizzeriaProyecto.Services;

public class PreparacionService : IPreparacionService
{
    private int _pedidosEnPreparacion;

    public int PedidosEnPreparacion
    {
        get => Volatile.Read(ref _pedidosEnPreparacion);
    }

    public async Task PrepararPedidoAsync(
        IProgress<int> progreso,
        CancellationToken cancellationToken)
    {
        const int tiempoPreparacion = 30;

        Interlocked.Increment(ref _pedidosEnPreparacion);

        try
        {
            for (int i = 1; i <= tiempoPreparacion; i++)
            {
                await Task.Delay(1000, cancellationToken);

                cancellationToken.ThrowIfCancellationRequested();

                int porcentaje = i * 100 / tiempoPreparacion;

                progreso.Report(porcentaje);
            }
        }
        finally
        {
            Interlocked.Decrement(ref _pedidosEnPreparacion);
        }
    }
}