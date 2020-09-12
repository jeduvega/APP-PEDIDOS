using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.Model.AppModels;
using Pedidos.Sqlite;

namespace Pedidos.LocalServices
{
    public class MotivoLocalService : IConnectionMotivo
    {
        

        public MotivoLocalService()
        {
            
        }

        public async Task<List<MotivoMovil>> GetMotivos()
        {
            return await Task.Run(() => ConsultaMotivos());
        }

        private List<MotivoMovil> ConsultaMotivos()
        {
            return (from m in UnitOfWorkGlobal.MotivoRepository.GetQuerable()
                select new MotivoMovil
                {
                    MotivoId = m.MotivoId,
                    Descripcion = m.Descripcion
                }).ToList();
        } 
    }
}
