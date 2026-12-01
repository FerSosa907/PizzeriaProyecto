using System;
using System.Collections.Generic;
using System.Text;
using PizzeriaProyecto.Models;

namespace PizzeriaProyecto.Services;

public static class Utilidades
{
    public static int ObtenerId<T>(T entidad)
        where T : EntidadBase
    {
        return entidad.ObtenerId();
    }
}