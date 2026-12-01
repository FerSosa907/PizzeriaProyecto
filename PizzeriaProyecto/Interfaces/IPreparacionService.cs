using System;
using System.Collections.Generic;
using System.Text;

namespace PizzeriaProyecto.Interfaces;

public interface IPreparacionService
{
    Task PrepararPedidoAsync(
        IProgress<int> progreso,
        CancellationToken cancellationToken);
}
