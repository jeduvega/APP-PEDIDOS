using Plugin.Connectivity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Helpers.CheckConnection
{
    public static class InternetConnection
    {
        public static bool CheckInternetConnection()
        {
            if (CrossConnectivity.Current.IsConnected)
                return true;
            else
                return false;            
        }
    }
}
