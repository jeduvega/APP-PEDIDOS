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
using Pedidos.Droid.Base;
using Pedidos.Interface.Android;

[assembly: Xamarin.Forms.Dependency(typeof(MetodosAndroid))]

namespace Pedidos.Droid.Base
{
    public class MetodosAndroid : IMetodosAndroid
    {
        public void CloseApp()
        {
            Android.OS.Process.KillProcess(Android.OS.Process.MyPid());
        }
    }
}