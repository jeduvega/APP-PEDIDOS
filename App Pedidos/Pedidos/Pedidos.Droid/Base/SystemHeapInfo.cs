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

namespace Pedidos.Droid.Base
{
    public class SystemHeapInfo
    {
        /// <summary>Return in MB
        /// 
        /// </summary>
        /// <returns></returns>
        public decimal GetTotalHeap()
        {
            Java.Lang.Runtime runtime = Java.Lang.Runtime.GetRuntime();
            long maxHeapSizeInMB = runtime.MaxMemory() / 1048576L;
            return maxHeapSizeInMB;
        }

        public decimal GetAvailHeap()
        {
            Java.Lang.Runtime runtime = Java.Lang.Runtime.GetRuntime();
            var aval = runtime.FreeMemory();
            return aval / 1048576L;
        }
    }
}