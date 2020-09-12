using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.OS;
using Android.Runtime;
using Android.Support.Design.Widget;
using Android.Views;
using Android.Widget;
using Pedidos.Droid.Base;
using Pedidos.Interface.Android;
using Plugin.CurrentActivity;
using Xamarin.Forms;

[assembly: Dependency(typeof(AndroidToast))]

namespace Pedidos.Droid.Base
{
    public class AndroidToast : IAndroidToast
    {
        public void ShowSnackbar(string message)
        {
            var activity = CrossCurrentActivity.Current.Activity;
            // Get root view of current activity
            var activityRootView = activity.FindViewById(Android.Resource.Id.Content);
            var snackbar = Snackbar.Make(activityRootView, message, Snackbar.LengthLong);
            snackbar.Show();
        }

        public void Notify(
                string message,
                int duration,
                string actionText,
                Action<object> action)
        {
            var view = ((Activity)Forms.Context).FindViewById(Android.Resource.Id.Content);
            var snack = Snackbar.Make(view, message, duration);
            if (actionText != null && action != null)
                snack.SetAction(actionText, action);
            snack.Show();
        }

        public void ShowToast(string message)
        {
            Toast.MakeText(Forms.Context, message, ToastLength.Long).Show();
        }
    }
}