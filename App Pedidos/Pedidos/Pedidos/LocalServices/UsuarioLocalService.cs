using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;
using Pedidos.Sqlite;
using Pedidos.Tools;

namespace Pedidos.LocalServices
{
    public class UsuarioLocalService
    {
        

        public UsuarioLocalService()
        {
            
        }

        public List<UsuarioMovil> GetUsuariosLocal()
        {
            var usuariosDb = UnitOfWorkGlobal.UsuarioRepository.Get();
            var usuariosMovil = EntityConverterMovil.ListClienteDbToClienteMovil(usuariosDb);
            return usuariosMovil;
        }

        public bool ExistUsuariosLocal()
        {
            return UnitOfWorkGlobal.UsuarioRepository.GetQuerable().Any();
        }
    }
}
