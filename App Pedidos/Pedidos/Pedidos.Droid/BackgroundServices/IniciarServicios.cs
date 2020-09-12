using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Pedidos.Droid.BackgroundServices;
using Pedidos.Interface.Android;
using Xamarin.Forms;

[assembly: Dependency(typeof(IniciarServicios))]

namespace Pedidos.Droid.BackgroundServices
{
    public class IniciarServicios : IAndroidServices
    {
        private Context _context;

        public IniciarServicios()
        {
            _context = Xamarin.Forms.Forms.Context;
        }

        public void IniciarServicioGps()
        {
            var intent = new Intent(_context, typeof(ServicioGps));
            _context.StartService(intent);

        }
    }
}