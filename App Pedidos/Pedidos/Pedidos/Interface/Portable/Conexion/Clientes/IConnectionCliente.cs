using System.Collections.Generic;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;
using Pedidos.Model.AppModels.Datos_cliente;
using Pedidos.Model.DBMovil;

namespace Pedidos.Interface.Portable.Conexion.Clientes
{
    public interface IConnectionCliente
    {
        Task RegistrarCliente(ClientesNuevosDb cliente);
        Task<List<ClientesRutasMovil>> GetClientesRuta(int idVendedor, int rutaId);
        Task<ClientesRutasMovil> GetClienteRuta(int idVendedor, int rutaId);
        Task<ClientesRutasMovil> GetClienteExtraRuta(int idVendedor, int rutaId);
        Task<List<ClienteMovil>> CargarClientesVisitados(int criterio);
        Task<List<ClienteMovil>> CargarClientesPendientes(short rutaId);
        Task<List<ClienteMovil>> CargarClientesNuevos(int criterio);
        Task<List<ClienteMovil>> CargarClientesExtraRutas(int vendedorId, int rutaId, int criterio);
        Task<List<ClienteMovil>> CargarClientes(int vendedorId, int criterio);
        Task<ClienteMovil> GetClienteInfo(int? clienteId, string noIdentificacion);
        Task<int> GetNextId();
        Task<RutaSeguimiento> GetConteoClientes(int vendedorId, int rutaId);
        Task<ClienteMovil> GetClienteData(int? clienteId);

        Task<ClienteData> GetClienteData(short tDocumentoId, short dptoId, short ciudadId, short barrioId,
            short regimenId, short tContribuyenteId);

        Task<bool> CheckCliente(string noIdentificacion);


    }
}
