using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Interface.Android
{
    public interface IGeolocation
    {
        Task<bool> IsGpsEnabled();
        Task<Tuple<double, double>> GetLocationAsync();
        Task<double?[]> GetLocation();
    }
}
