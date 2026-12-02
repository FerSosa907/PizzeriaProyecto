using System;
using System.Collections.Generic;
using System.Text;

namespace PizzeriaProyecto.Interfaces;

public interface IPreparacionService
{
    int PedidosEnPreparacion { get; }

    Task PrepararPedidoAsync(
        IProgress<int> progreso,
        CancellationToken cancellationToken);
}
