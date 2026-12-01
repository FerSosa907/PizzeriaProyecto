using System;
using System.Collections.Generic;

namespace PizzeriaProyecto.Models;

public partial class Pedido : EntidadBase
{
    public int IdPedido { get; set; }

    public string NombreCliente { get; set; } = null!;

    public DateTime FechaPedido { get; set; }

    public string Estado { get; set; } = "Pendiente";

    public decimal Total { get; set; }

    public virtual ICollection<DetallePedido> DetallePedidos { get; set; }
        = new List<DetallePedido>();

    public override int ObtenerId()
    {
        return IdPedido;
    }
}
