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
using Pedidos.Tools;
using uPLibrary.Networking.M2Mqtt;
using Xamarin.Forms;

[assembly: Dependency(typeof(AndroidMqttClient))]

namespace Pedidos.Droid.Base
{
    public class AndroidMqttClient : IAndroidMqttClient
    {
        public MqttClient CreateMqttClient(string address, int port)
        {
            var adrs = address.Split(':');
            var client = new MqttClient(adrs[0], BrokerConstants.BrokerPort, false, null, MqttSslProtocols.None);
            return client;
        }
    }
}