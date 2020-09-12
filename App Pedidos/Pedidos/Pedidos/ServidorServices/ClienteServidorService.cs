using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion.Clientes;
using Pedidos.Interface.Portable.Conexion.Pedidos;
using Pedidos.Model.AppModels;
using Pedidos.Model.AppModels.Datos_cliente;
using Pedidos.Model.AppModels.Enums;
using Pedidos.Model.DBMovil;
using Pedidos.Sqlite;
using Pedidos.Tools;
using Plugin.Connectivity;
using SQLite;

namespace Pedidos.ServidorServices
{
    public class ClienteServidorService : IConnectionCliente
    {
        

        public ClienteServidorService()
        {
        }

        //Registrar un nuevo cliente
        public async Task RegistrarCliente(ClientesNuevosDb cliente)
        {
            var cNuevo = EntityConverterMovil.TransformarCliente(cliente);

            var url = $"WebApi/Vendedores/Nuevo/ClienteMovil/{App.LocalData.IdVendedor}/{cliente.RutaId}/{App.LocalData.IdEquipo}";
            await HttpService.PostAsync(url, cNuevo);
        }

        public async Task RegistrarCliente(ClienteMovil cliente)
        {
            var url = $"WebApi/Vendedores/Nuevo/ClienteMovil/{App.LocalData.IdVendedor}/{cliente.RutaId}/{App.LocalData.IdEquipo}";
            await HttpService.PostAsync(url, cliente);
        }

        //Obtienes todos los clientes de la ruta
        public async Task<List<ClientesRutasMovil>> GetClientesRuta(int idVendedor, int rutaId)
        {
            var url = $"WebApi/Vendedores/Consulta/ClientesRuta/{idVendedor}/{rutaId}/{App.LocalData.SucursalId}/{DateTime.Now.Ticks}";
            var clientesRutaActual = await HttpService.GetAsyncList<ClientesRutasMovil>(url);

            //if (clientesRutaActual.Any())
            //    clientesRutaActual = clientesRutaActual.OrderBy(x => x.Cliente.NombreCompleto).ToList();

            return clientesRutaActual;
        }

        //obtiene el siguiente cliente de la ruta por orden de la tabla clientesRuta
        public async Task<ClientesRutasMovil> GetClienteRuta(int idVendedor, int rutaId)
        {
            if (rutaId == 0) return null;

            var fechaActual = DateTime.Now;

            var url = $"WebApi/Vendedores/Consulta/ClienteRuta/{idVendedor}/{rutaId}/{App.LocalData.SucursalId}/{DateTime.Now.Ticks}";
            var rcServidor = await HttpService.GetAsyncList<ClientesRutasMovil>(url);
            var nextCliente = rcServidor.Any() ? rcServidor[0] : null;

            return nextCliente;
        }

        //Obtiene un cliente de extra ruta (el primero que se consiga)
        public async Task<ClientesRutasMovil> GetClienteExtraRuta(int idVendedor, int rutaId)
        {
            var url = $"WebApi/Vendedores/Consulta/ClienteExtraRuta/{idVendedor}/{rutaId}";
            var clienteExtraRuta = await HttpService.GetAsync<ClientesRutasMovil>(url);
            return clienteExtraRuta;
        }

        //Obtiene todos los clientes visitados de la ruta
        public async Task<List<ClienteMovil>> CargarClientesVisitados(int criterio)
        {
            var r = GlobalVar.Ruta != null ? GlobalVar.Ruta.RutaId : (short)0;
            var fechaActual = DateTime.Now.Date;

            var url = $"WebApi/Vendedores/Consulta/ClientesVisitadosRuta/{r}/{DateTime.Now.Ticks}";
            var clientesServidor = await HttpService.GetAsyncList<ClienteMovil>(url);

            //if (clientesServidor.Any())
            //    clientesServidor = clientesServidor.OrderBy(x => x.NombreCompleto).ToList();

            return clientesServidor;
        }

        //Obtiene todos los clientes pendientes de la ruta
        public async Task<List<ClienteMovil>> CargarClientesPendientes(short rutaId)
        {
            var fechaActual = DateTime.Now.Date;
            var listaClientesVisitados = new List<ClienteMovil>();

            var url = $"WebApi/Vendedores/Consulta/ClientesPendientes/{rutaId}/{App.LocalData.SucursalId}/{App.LocalData.IdVendedor}/{DateTime.Now.Ticks}";
            var clientesServidor = await HttpService.GetAsyncList<ClienteMovil>(url);

            //if (clientesServidor.Any())
            //    clientesServidor = clientesServidor.OrderBy(x => x.NombreCompleto).ToList();

            return clientesServidor;
        }

        //Obtiene todos los clientes de extra ruta
        public async Task<List<ClienteMovil>> CargarClientesExtraRutas(int vendedorId, int rutaId, int criterio = 0)
        {
            var url = $"WebApi/Vendedores/Consulta/ClientesExtraRutas/{vendedorId}/{rutaId}/{App.LocalData.SucursalId}/{criterio}";
            var listaClientes = await HttpService.GetAsyncList<ClienteMovil>(url);
            return listaClientes;
        }

        //Obtiene todos los clientes del vendedor
        public async Task<List<ClienteMovil>> CargarClientes(int vendedorId, int criterio)
        {
            var url = $"WebApi/Vendedores/Consulta/ClientesVendedor/{vendedorId}/{App.LocalData.SucursalId}/{criterio}";
            var listaClientes = await HttpService.GetAsyncList<ClienteMovil>(url);
            return listaClientes;
        }

        public async Task<ClienteMovil> GetClienteInfo(int? clienteId, string noDocumento)
        {
            var url = $"WebApi/Vendedores/Consulta/Cliente/{clienteId}/{DateTime.Now.Ticks}";
            var listaClientes = await HttpService.GetAsync<ClienteMovil>(url);
            return listaClientes;
        }

        //Obtiene el siguiente id para nuevos registros
        public async Task<int> GetNextId()
        {
            var url = "WebApi/Vendedores/Consulta/Cliente/SiguienteConsecutivo";
            var id = await HttpService.GetAsync<int>(url);
            return id;
        }

        //Obtiene el conteo de los clientes de la ruta especificada
        public async Task<RutaSeguimiento> GetConteoClientes(int vendedorId, int rutaId)
        {
            var url = $"WebApi/Vendedores/Consulta/ConteoClientes/{vendedorId}/{rutaId}/{DateTime.Now.Ticks}";
            var conteo = await HttpService.GetAsync<RutaSeguimiento>(url);
            return conteo;
        }
        
        //Obtiene datos del cliente
        public async Task<ClienteData> GetClienteData(short tDocumentoId, short dptoId, short ciudadId, short barrioId, short regimenId, short tContribuyenteId)
        {
            var url = $"WebApi/Vendedores/Consulta/ClienteData/{tDocumentoId}/{dptoId}/{ciudadId}/{barrioId}/{regimenId}/{tContribuyenteId}";
            var data = await HttpService.GetAsync<ClienteData>(url);
            return data;
        }

        public async Task<List<ClienteMovil>> CargarClientesNuevos(int criterio)
        {
            throw new Exception("Clientes nuevos no disponibles en modo servidor");
        }

        private List<ClientesVisitadosDb> GetListaVisitados()
        {
            var fecha = DateTime.Now.Date;
            var visitados = UnitOfWorkGlobal.ClientesVisitadosRepository.Get(x => x.FechaVisita.Date == fecha);
            return visitados;
        }

        public async Task<bool> CheckCliente(string noIdentificacion)
        {
            var url = $"WebApi/Vendedores/Consulta/ExisteCliente/{noIdentificacion}";
            var result = await HttpService.GetAsyncBool(url);
            return result;
        }

        public async Task<ClienteMovil> GetClienteData(int? clienteId)
        {
            var url = $"WebApi/Vendedores/Consulta/ClienteData/{clienteId}/{App.LocalData.SucursalId}";
            var cliente = await HttpService.GetAsync<ClienteMovil>(url);
            return cliente;
        }
    }
}
