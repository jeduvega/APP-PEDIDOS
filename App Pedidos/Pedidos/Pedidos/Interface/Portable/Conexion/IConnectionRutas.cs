using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;

namespace Pedidos.Interface.Portable.Conexion
{
    public interface IConnectionRutas
    {
        Task<RutaMovil> CargarRutaDiaria(int vendedorId, int actualDay);
        Task<List<RutaMovil>> CargarRutas(int idVendedor, int criterio);
        Task<Tuple<string, string>> GetInfoRuta(short rutaId);
    }
}
