using System;
using System.Collections.Generic;
using System.Text;

namespace PizzeriaProyecto.Models;

public abstract class ProductoBase
{
    public int IdProducto { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public decimal Precio { get; set; }

    public abstract string ObtenerDescripcion();
}

public class Pizza : ProductoBase
{
    public string Tamano { get; set; } = "Grande";

    public override string ObtenerDescripcion()
    {
        return $"{Nombre} - Tamaño {Tamano}";
    }
}

public class Bebida : ProductoBase
{
    public bool Fria { get; set; } = true;

    public override string ObtenerDescripcion()
    {
        return Nombre + (Fria ? " - Fría" : " - Natural");
    }
}

public class Complemento : ProductoBase
{
    public string Porcion { get; set; } = "Individual";

    public override string ObtenerDescripcion()
    {
        return $"{Nombre} - Porción {Porcion}";
    }
}