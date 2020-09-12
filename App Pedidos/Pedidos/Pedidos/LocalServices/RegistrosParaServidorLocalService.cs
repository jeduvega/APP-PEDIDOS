using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels.Enums;
using Pedidos.Model.DBMovil;
using Pedidos.Sqlite;

namespace Pedidos.LocalServices
{
    public class RegistrosParaServidorLocalService
    {
        

        public RegistrosParaServidorLocalService()
        {
            
        }

        public void NuevoRegistro(RegistrosParaServidor registro)
        {
            UnitOfWorkGlobal.RegistrosParaServidorRepository.Insert(registro);
        }

        public async Task<List<RegistrosParaServidor>> GetRegistros(bool noProcessed)
        {
            return await Task.Run(() => RegistrosServidor(noProcessed));
        }

        private List<RegistrosParaServidor> RegistrosServidor(bool noProcesados)
        {
            return noProcesados ? UnitOfWorkGlobal.RegistrosParaServidorRepository.Get(x => !x.Procesado) : UnitOfWorkGlobal.RegistrosParaServidorRepository.Get();
        }

        public async Task UpdateRecord(int recordId)
        {
            await Task.Run(() => Update(recordId));
        }

        private void Update(int recordId)
        {
            var record = UnitOfWorkGlobal.RegistrosParaServidorRepository.GetFirst(x => x.Id == recordId);

            if (record == null) return;

            record.Procesado = true;
            UnitOfWorkGlobal.RegistrosParaServidorRepository.Update(record);
        }

        public bool CheckUpload(string NoDocumento)
        {
            var record = UnitOfWorkGlobal.RegistrosParaServidorRepository.GetFirst(x => x.NoRegistro == NoDocumento);
            if (record != null)
            {
                return record.Procesado;
            }

            return false;
        }

        public bool CheckLocalData()
        {

            var record = UnitOfWorkGlobal.RegistrosParaServidorRepository.Get(x => !x.Procesado);
            if (record.Count > 0)
            {
                return true;
            }

            return false;
        }

        public async Task DeleteLastRecord(string id)
        {
            await Task.Run(() => DeleteRecord(id));
        }

        public void DeleteRecord(string id)
        {
            var record = UnitOfWorkGlobal.RegistrosParaServidorRepository.GetFirst(x => x.NoRegistro == id && !x.Procesado);

            if (record != null)
                UnitOfWorkGlobal.RegistrosParaServidorRepository.Delete(record);
        }
    }
}
