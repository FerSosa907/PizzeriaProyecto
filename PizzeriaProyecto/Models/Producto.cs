using System;
using System.Collections.Generic;

namespace PizzeriaProyecto.Models;

public partial class Producto : EntidadBase
{
    private string _nombre = string.Empty;
    private decimal _precio;

    public int IdProducto { get; set; }

    public string Nombre
    {
        get { return _nombre; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre es obligatorio");

            _nombre = value;
        }
    }

    public decimal Precio
    {
        get { return _precio; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("El precio debe ser mayor a cero");

            _precio = value;
        }
    }

    public string Tipo { get; set; } = null!;

    public virtual ICollection<DetallePedido> DetallePedidos { get; set; }
        = new List<DetallePedido>();

    public override int ObtenerId()
    {
        return IdProducto;
    }
}
