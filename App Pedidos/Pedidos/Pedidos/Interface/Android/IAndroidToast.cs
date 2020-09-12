using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Interface.Android
{
    public interface IAndroidToast
    {
        void ShowToast(string message);
        void ShowSnackbar(string message);

        void Notify(
            string message,
            int duration,
            string actionText,
            Action<object> action);
    }
}
