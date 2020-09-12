using System.Collections.Generic;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion.Clientes;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Model.AppModels.Datos_cliente;
using Pedidos.Model.DBMovil;
using Pedidos.ServidorServices;
using Pedidos.Sqlite;
using Pedidos.Tools;

namespace Pedidos.Services
{
    public class ClienteService
    {
        public IConnectionCliente Conexion { get; set; }

        public ClienteService(bool servidor)
        {
            Conexion = servidor
                ? (IConnectionCliente)new ClienteServidorService()
                : new ClienteLocalService();
        }

        public async Task RegistrarCliente(ClientesNuevosDb cliente)
        {
            await Conexion.RegistrarCliente(cliente);
        }

        public async Task<List<ClienteMovil>> CargarClientes( int vendedorId, int criterio)
        {
            return await Conexion.CargarClientes(vendedorId, criterio);
        }

        public async Task<List<ClienteMovil>> CargarClientesVisitados(int criterio)
        {
            return await Conexion.CargarClientesVisitados(criterio);
        }

        public async Task<List<ClienteMovil>> CargarClientesPendientes(short rutaId)
        {
            return await Conexion.CargarClientesPendientes(rutaId);
        }

        public async Task<List<ClienteMovil>> CargarClientesNuevos(int criterio)
        {
            return await Conexion.CargarClientesNuevos(criterio);
        }

        public async Task<List<ClienteMovil>> CargarClientesExtraRutas(int vendedorId, int rutaId, int criterio)
        {
            return await Conexion.CargarClientesExtraRutas(vendedorId, rutaId, criterio);
        }

        public async Task<ClienteMovil> GetClienteInfo(int? clienteId, string noIdentificacion)
        {
            return await Conexion.GetClienteInfo(clienteId, noIdentificacion);
        }

        public async Task<int> GetnextId()
        {
            return await Conexion.GetNextId();
        }

        public async Task<RutaSeguimiento> GetConteoClientes(int vendedorId, int rutaId)
        {
            return await Conexion.GetConteoClientes(vendedorId, rutaId);
        }

        public async Task<ClientesRutasMovil> GetClienteRuta(int idVendedor, int rutaId)
        {
            return await Conexion.GetClienteRuta(idVendedor, rutaId);
        }

        public async Task<ClientesRutasMovil> GetClienteExtraRuta(int idVendedor, int rutaId)
        {
            return await Conexion.GetClienteExtraRuta(idVendedor, rutaId);
        }

        public async Task<List<ClientesRutasMovil>> GetClientesRuta(int idVendedor, int rutaId)
        {
            return await Conexion.GetClientesRuta(idVendedor, rutaId);
        }

        public async Task<ClienteData> GetClienteData(short tDocumentoId, short dptoId, short ciudadId, short barrioId, short regimenId, short tContribuyenteId)
        {
            return await Conexion.GetClienteData(tDocumentoId, dptoId, ciudadId, barrioId, regimenId, tContribuyenteId);
        }

        public async Task<ClienteMovil> GetClienteData(int? cId)
        {
            return await Conexion.GetClienteData(cId);
        }

        public async Task<bool> CheckCliente(string noIdentificacion)
        {
            return await Conexion.CheckCliente(noIdentificacion);
        }
    }
}
