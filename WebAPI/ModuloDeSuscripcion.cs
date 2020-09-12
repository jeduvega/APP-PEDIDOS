using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Charlotte;
using uPLibrary.Networking.M2Mqtt;
using uPLibrary.Networking.M2Mqtt.Managers;

namespace WebAPI
{
    public class ModuloDeSuscripcion : MqttModule
    {
        public ModuloDeSuscripcion() : base(MqttServer.MqttHost, MqttServer.MqttPort, MqttServer.MqttUser, MqttServer.MqttPass)
        {
            //var db = new DemoIoTContext();
            On[MqttServer.MqttTopic] = _ =>
            {
                //var message =  (string) _.Message;
                //var json = JObject.Parse(message);
                //var deviceSerialNumber = (string)json.SelectToken("DeviceSerialNumber");
                //var value = (string)json.SelectToken("Value");

                //var device = db.Devices.FirstOrDefault(m => m.SerialNumber == deviceSerialNumber);

                //if (device == null)
                //    return;

                //var update = new DeviceUpdate
                //{
                //    Value = value,
                //    DateTime = DateTime.Now
                //};
                //device.Updates.Add(update);
                //db.SaveChanges();
            };

            //On[MqttServer.MqttTopicRgb] = _ =>
            //{
            //    var message = (string)_.Message;
            //};

            //On["{topic}/general"] = _ =>
            //{
            //    var topic = (string)_.topic;
            //    var message = (string)_.Message;
            //};

            On["#"] = _ =>
            {
                var topic = (string)_.Topic;
                var message = (string)_.Message;
            };
        }
    }

    public class MqttServer
    {
        public static string MqttHost = "localhost";
        public static int MqttPort = 1883;
        public static string MqttUser = "admin";
        public static string MqttPass = "admin";
        public static string MqttTopic = "DescargaMovil";

        private readonly MqttBroker _broker;
        private Charlotte.Mqtt _client;

        public MqttServer()
        {
            _broker = new MqttBroker();
            var manager = new MqttUacManager();
            manager.UserAuthentication(MqttUser, MqttPass);
            _broker.UserAuth = manager.UserAuth;
        }

        public void Start()
        {
            _broker.Start();

            var subsModule = new ModuloDeSuscripcion();
            subsModule.Run();
        }
    }
}