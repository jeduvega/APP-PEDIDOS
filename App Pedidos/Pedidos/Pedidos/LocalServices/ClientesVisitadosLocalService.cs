using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.Model.AppModels;
using Pedidos.Model.DBMovil;
using Pedidos.Sqlite;
using Pedidos.Tools;

namespace Pedidos.LocalServices
{
    public class ClientesVisitadosLocalService : IConnectionClientesVisitados
    {
        

        public ClientesVisitadosLocalService()
        {
            
        }

        public async Task<int> NuevoRegistro(ClientesVisitadosMovil nuevoRegistro)
        {
            return await Task.Run(() => NewRecord(nuevoRegistro));
        }

        private int NewRecord(ClientesVisitadosMovil nR)
        {
            var registroZ = EntityConverterMovil.VisitadosMovilToVisitadosDb(nR);
            var id = UnitOfWorkGlobal.ClientesVisitadosRepository.Insert2(registroZ);
            return id;
        }

        public async Task UpdateVisitado(int idRecord)
        {
            await Task.Run(() => UpdateVisitadoState(idRecord));
        }

        public void UpdateVisitadoState(int idRecord)
        {
            var record = UnitOfWorkGlobal.ClientesVisitadosRepository.GetFirst(x => x.Id == idRecord);

            if (record == null) return;

            record.SubidoAServidor = true;
            UnitOfWorkGlobal.ClientesVisitadosRepository.Update(record);
        }

        public async Task<List<ClientesVisitadosMovil>> GetClientesVisitados(int criterio)
        {
            return await Task.Run(() => ClientesVisitados(criterio));
        }

        public List<ClientesVisitadosMovil> ClientesVisitados(int criterio)
        {
            var clientesVisitados = UnitOfWorkGlobal.ClientesVisitadosRepository.Get(x => x.FechaVisita.Date == DateTime.Now.Date);
            return EntityConverterMovil.ListaVisitadosDbToVisitadosMovil(clientesVisitados);
        }

        public ClientesVisitadosMovil ClienteVisitado(string idPedido, int idCliente)
        {
            var clienteVisitado = UnitOfWorkGlobal.ClientesVisitadosRepository.GetFirst(x => x.FechaVisita.Date == DateTime.Now.Date 
                                                                            && x.IdPedido == idPedido
                                                                            && x.IdCliente == idCliente);

            return EntityConverterMovil.VisitadosDbToVisitadosMovil(clienteVisitado);
        }

        public void ActualizarVisitado(ClientesVisitadosMovil clienteVisitado)
        {
            var registroDb = EntityConverterMovil.VisitadosMovilToVisitadosDb(clienteVisitado);
            UnitOfWorkGlobal.ClientesVisitadosRepository.Update(registroDb);
        }

        public async Task<int> GetNextId()
        {
            return await Task.Run(() => SiguienteId());
        }

        public int SiguienteId()
        {
            var id = UnitOfWorkGlobal.ClientesVisitadosRepository.Consecutivo(x => x.Id);
            return id;
        }

        public bool GetVisitado(string noDoc, int? idC)
        {
            var r = GlobalVar.Ruta != null ? GlobalVar.Ruta.RutaId : 0;
            List<ClientesVisitadosDb> record = null;

            if (idC != null)
            {
                record = r != 0 ? UnitOfWorkGlobal.ClientesVisitadosRepository.Get(x => x.FechaVisita.Date == DateTime.Now.Date
                                                                                && x.IdCliente == idC
                                                                                && x.IdRuta == r)
                                  :
                                  UnitOfWorkGlobal.ClientesVisitadosRepository.Get(x => x.FechaVisita.Date == DateTime.Now.Date
                                                                                && x.IdCliente == idC);

                return record.Any();
            }

            if ((noDoc != null || noDoc != string.Empty))
            {
                record = r != 0 ? UnitOfWorkGlobal.ClientesVisitadosRepository.Get(x => x.FechaVisita.Date == DateTime.Now.Date
                                                                                && x.NoIdentificacionCliente == noDoc
                                                                                && x.IdPedido == string.Empty
                                                                                && x.IdRuta == r)
                                  :
                                  UnitOfWorkGlobal.ClientesVisitadosRepository.Get(x => x.FechaVisita.Date == DateTime.Now.Date
                                                                                && x.IdPedido == string.Empty
                                                                                && x.NoIdentificacionCliente == noDoc);
                return record.Any();
            }

            return false;
        }

        public async Task DeleteLastRecord(int id)
        {
            await Task.Run(() => DeleteRecord(id));
        }

        public void DeleteRecord(int id)
        {
            var visitado = UnitOfWorkGlobal.ClientesVisitadosRepository.GetFirst(x => x.Id == id);

            if (visitado != null)
                UnitOfWorkGlobal.ClientesVisitadosRepository.Delete(visitado);
        }

        public async Task ActualizarEstado(int id)
        {
            await Task.Run(() => UpdateEstado(id));
        }

        public void UpdateEstado(int idnumber)
        {
            var visitado = UnitOfWorkGlobal.ClientesVisitadosRepository.GetFirst(x => x.Id == idnumber);

            if (visitado != null)
            {
                visitado.SubidoAServidor = true;
                UnitOfWorkGlobal.ClientesVisitadosRepository.Update(visitado);
            }                
        }

        public List<ClientesVisitadosDb> GetAllRecords()
        {
            return UnitOfWorkGlobal.ClientesVisitadosRepository.Get();
        }
    }
}
