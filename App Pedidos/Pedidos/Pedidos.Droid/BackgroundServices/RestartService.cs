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

[assembly: UsesPermission(Name = "android.permission.RECEIVE_BOOT_COMPLETED")]

namespace Pedidos.Droid.BackgroundServices
{
    [BroadcastReceiver(Label = "RestartServiceOnBoot", Name = "com.apl.pedidos.RestartService", Enabled = true, Exported = true, Permission = "RECEIVE_BOOT_COMPLETED")]
    [IntentFilter(new[] {Intent.ActionBootCompleted})]

    public class RestartService : BroadcastReceiver
    {
        public override void OnReceive(Context context, Intent intent)
        {
            if (intent.Action != Intent.ActionBootCompleted) return;
            context.StartService(new Intent(context, typeof (ServicioLocation)));
        }
    }
}