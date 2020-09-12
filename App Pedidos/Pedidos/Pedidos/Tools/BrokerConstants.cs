using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Tools
{
    public static class BrokerConstants
    {
        public static string BrokerAddr = "190.85.92.142";
        //public static string BrokerAddr = "192.168.0.200";
        //public static string BrokerAddr = "192.168.0.206";
        public static int BrokerPort = 1883;
        public static string ClientId = Guid.NewGuid().ToString();
        public static string User = "admin";
        public static string Passwd = "admin";
    }
}
