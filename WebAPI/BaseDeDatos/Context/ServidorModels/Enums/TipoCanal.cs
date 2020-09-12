using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAPI.BaseDeDatos.Context.ServidorModels.Enums
{
    public enum TipoCanal : byte
    {
        Vacio = 0,
        AplicarPorcentajeConIvaPrecioventa=1,
        AplicarPorcentajeSinIvaPrecioventa = 2,
        PuntosAlMargen = 3,
        VenderAlCosto = 4,
        VenderSinIva = 5,
        PorcentajePieDeFactura = 6,
        AplicarMargen = 7,
        UltimoCosto = 8,
        CostoPromedio = 9,
        PrecioEspecial = 10
    }
}