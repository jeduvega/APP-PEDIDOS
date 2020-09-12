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
    public class ParametrizarLocalService
    {
        

        public ParametrizarLocalService()
        {
            
        }

        public void GuardarParametros(ParametrizarMovil config)
        {
            var configDb = EntityConverterMovil.ParamsMovilToParamsDb(config);

            UnitOfWorkGlobal.ParametrizarRepository.Insert(configDb);
        }

        public ParametrizarMovil GetConfiguracionMovil()
        {
            var configDb = UnitOfWorkGlobal.ParametrizarRepository.GetFirst(x => x.Id > 0);
            if (configDb == null) return null;

            var configMovil = EntityConverterMovil.paramsDbToParamsMovil(configDb);
            return configMovil;
        }

        public ParametrizarDb GetConfiguracion()
        {
            var configDb = UnitOfWorkGlobal.ParametrizarRepository.GetFirst(x => x.Id > 0);
            if (configDb == null) return null;

            return configDb;
        }

        public void UpdateConfig(ParametrizarMovil configuracion)
        {
            var configDb = EntityConverterMovil.ParamsMovilToParamsDb(configuracion);
            UnitOfWorkGlobal.ParametrizarRepository.Update(configDb);
        }

        public async Task<double> GetValorMinimoPedido()
        {
            return await Task.Run(() => GetMinimoPedido());
        }

        private double GetMinimoPedido()
        {
            var parametros = UnitOfWorkGlobal.ParametrizarRepository.GetFirst(x => x.Id > 0);

            return parametros != null ? parametros.ValorMinimoPedido : 0.0;
        }

        public async Task<bool> CheckExigeOrden()
        {
            return await Task.Run(() => VerificarExigeOrden());
        }

        private bool VerificarExigeOrden()
        {
            return UnitOfWorkGlobal.ParametrizarRepository.GetFirst(x => x.Id > 0).ExigeOrden;
        }
    }
}
