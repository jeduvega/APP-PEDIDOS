using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Interface.Android
{
    public interface IAndroidLog
    {
        string RootDirectory { get; }

        void AddLogEntry(string logText);

        void AddExceptionLogEntry(string logText);
    }
}
