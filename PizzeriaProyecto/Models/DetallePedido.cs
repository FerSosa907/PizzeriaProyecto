using System;
using System.Collections.Generic;

namespace PizzeriaProyecto.Models;

public partial class DetallePedido : EntidadBase
{
    private int _cantidad;

    public int IdDetallePedido { get; set; }

    public int IdPedido { get; set; }

    public int IdProducto { get; set; }

    public int Cantidad
    {
        get { return _cantidad; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("La cantidad debe ser mayor a cero");

            _cantidad = value;
        }
    }

    public decimal PrecioUnitario { get; set; }

    public virtual Pedido IdPedidoNavigation { get; set; } = null!;

    public virtual Producto IdProductoNavigation { get; set; } = null!;

    public decimal CalcularSubtotal()
    {
        return Cantidad * PrecioUnitario;
    }

    public override int ObtenerId()
    {
        return IdDetallePedido;
    }
}