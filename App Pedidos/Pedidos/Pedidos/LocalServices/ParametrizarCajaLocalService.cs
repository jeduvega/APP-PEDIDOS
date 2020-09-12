using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;
using Pedidos.Model.DBMovil;
using Pedidos.Sqlite;
using Pedidos.Tools;

namespace Pedidos.LocalServices
{
    public class ParametrizarCajaLocalService
    {
        

        public ParametrizarCajaLocalService()
        {
            
        }

        public void NuevoRegistro(ParametrizarCajaMovil parametros)
        {
            var parametrosDb = EntityConverterMovil.PCajaMovilToPCajaDb(parametros);
            UnitOfWorkGlobal.PCajaRepository.Insert(parametrosDb);
        }

        public void ActualizarRegistro(ParametrizarCajaMovil parametros)
        {
            var parametrosDb = EntityConverterMovil.PCajaMovilToPCajaDb(parametros);
            UnitOfWorkGlobal.PCajaRepository.Update(parametrosDb);
        }

        public ParametrizarCajaMovil GetParametrosCaja()
        {
            var parametrosCajaDb = UnitOfWorkGlobal.PCajaRepository.Get();
            if (!parametrosCajaDb.Any()) return null;

            var parametrosMovil = EntityConverterMovil.PCajaDbToPCajaMovil(parametrosCajaDb[0]);
            return parametrosMovil;
        }
    }
}
