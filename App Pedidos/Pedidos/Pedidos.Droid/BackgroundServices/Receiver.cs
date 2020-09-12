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
    [BroadcastReceiver(Name = "com.apl.pedidos.TestReceiver", Enabled = true, Exported = true, Label = "Test Receiver")]

    public class Receiver : BroadcastReceiver
    {
        public override void OnReceive(Context context, Intent intent)
        {
            //if (intent.Package != "com.apl.pedidos") return;
            Toast.MakeText(context, Class.Name, ToastLength.Short).Show();
            context.StartService(new Intent(context, typeof(TestService)));
            //context.StartService(new Intent(context, typeof(ServicioGps)));
        }
    }
}