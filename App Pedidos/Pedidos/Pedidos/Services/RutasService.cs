using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.ServidorServices;
using Pedidos.Sqlite;
using Pedidos.Tools;

namespace Pedidos.Services
{
    public class RutasService
    {
        public IConnectionRutas Conexion { get; set; }

        public RutasService(bool servidor)
        {
            Conexion = servidor
                ? (IConnectionRutas)new RutasServidorService()
                : new RutasLocalService(); ;
        }

        public async Task<RutaMovil> CargarRuta(int vendedorId, int actualDay)
        {
            return await Task.Run(() => Conexion.CargarRutaDiaria(vendedorId, actualDay));
        }

        public async Task<List<RutaMovil>> CargarRutas(int idVendedor, int criterio)
        {
            return await Task.Run(() => Conexion.CargarRutas(idVendedor, criterio));
        }

        public async Task<Tuple<string, string>> GetInfoRutas(short rutaId)
        {
            return await Task.Run(() => Conexion.GetInfoRuta(rutaId));
        }
    }
}
