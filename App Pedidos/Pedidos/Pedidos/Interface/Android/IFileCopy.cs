using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Interface.Android
{
    public interface IFileCopy
    {
        void Backup(string desdeArchivo, string paraArchivo);

        void RestoreBackup(string desdeArchivo, string paraArchivo);
    }
}
