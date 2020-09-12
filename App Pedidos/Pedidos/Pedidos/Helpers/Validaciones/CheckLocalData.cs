using Pedidos.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Helpers.Validaciones
{
    public static class CheckLocalData
    {
        public static bool CheckClientes()
        {
            var a = UnitOfWorkGlobal.ClienteRepository.GetQuerable().Count();

            if (a == 0) return false;

            return true;
        }

        public static bool CheckRutas()
        {
            var a = UnitOfWorkGlobal.RutasRepository.GetQuerable().Count();

            if (a == 0) return false;

            return true;
        }

        public static bool CheckRutasClientes()
        {
            var a = UnitOfWorkGlobal.ClientesRutasRepository.GetQuerable().Count();

            if (a == 0) return false;

            return true;
        }

        public static bool CheckRegistrosXProcesar()
        {
            var a = UnitOfWorkGlobal.RegistrosParaServidorRepository.GetQuerable().Count();

            if (a == 0) return false;

            return true;
        }
    }
}
