using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;

namespace Pedidos.Droid.BackgroundServices
{
    public class LocationServiceBinder : Binder
    {
        public ServicioLocation Service
        {
            get { return this.service; }
        }
        protected ServicioLocation service;

        public bool IsBound { get; set; }

        // constructor
        public LocationServiceBinder(ServicioLocation service)
        {
            this.service = service;
        }
    }
}