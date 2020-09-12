using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Tools
{
    class Tools
    {
        public static IEnumerable<KeyValuePair<byte, string>> OfByte<T>()
        {
            return Enum.GetValues(typeof(T))
                .Cast<T>()
                .Where(p => Convert.ToByte(p) > 0)
                .Select(p => new KeyValuePair<byte, string>(Convert.ToByte(p), p.ToString()))
                .ToList();
        }
    }
}
