using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MQTTPCL;
using Pedidos.Helpers.CheckConnection;
using Pedidos.Interface.Android;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Model.DBMovil;
using Pedidos.Sqlite;
using Pedidos.Tools;
using Pedidos.View.Login;
using Pedidos.View.MasterPage;
using Pedidos.View.Pedido;
using Pedidos.View.Splash;
using Plugin.Connectivity;
using Plugin.DeviceInfo;
using uPLibrary.Networking.M2Mqtt;
using Xamarin.Forms;

namespace Pedidos
{
    public class App : Application
    {
        
        public static ParametrizarMovil LocalData;
        public static ParametrizarDb _localData;
        private readonly ParametrizarLocalService _configService;
        public static MqttClient ClienteMqtt;
        public static MqttManager MqttManager { get; private set; }
        public static bool IsInternetAvailable
        {
            get => InternetConnection.CheckInternetConnection();
            //get => true;
        }

        public App(string imei)
        {
            GlobalVar.Imei = imei;
            UnitOfWorkGlobal.CrearTablas();
            _configService = new ParametrizarLocalService();
            CreateStyles();
            //CreateMqttManager(_configService);
            MainPage = new SplashPage();
        }

        public static Page PaginaActual
        {
            set
            {
                Device.BeginInvokeOnMainThread(() =>
                {
                    Current.MainPage = value;
                });
            }
        }

        public static void CreateMqttManager(ParametrizarLocalService service)
        {
            var configDb = service.GetConfiguracionMovil();
            if (configDb == null) return;
            if (configDb.Host == null) return;

            var mqttClient = DependencyService.Get<IAndroidMqttClient>().CreateMqttClient(configDb.Host, Constants.brokerPort);

            if (mqttClient == null) return;

            ClienteMqtt = mqttClient;
            MqttManager = new MqttManager(mqttClient);
        }

        private void GetDeviceUniqueId()
        {
            //uniquePhoneId = CrossDeviceInfo.Current.Id;
        }

        protected override void OnStart()
        {
            // Handle when your app starts
        }

        protected override void OnSleep()
        {
            // Handle when your app sleeps
        }

        protected override void OnResume()
        {
            // Handle when your app resumes
        }

        private void CreateStyles()
        {
            //Base Styles
            var primaryColor = Color.FromHex("#1D2430");
            var darkColor = Color.FromHex("#1a1a1c");
            var accentColor = Color.FromHex("#4682b4");
            var closeColor = Color.DarkRed;
            var acceptanceColor = Color.DarkOliveGreen;

            var titleLabel = new Style(typeof(Label))
            {
                Setters =
                {
                    new Setter{Property = Label.TextColorProperty, Value = primaryColor},
                    new Setter{Property = Label.FontSizeProperty, Value = Device.GetNamedSize(NamedSize.Medium, typeof(Label))}
                }
            };

            var secondaryTitleText = new Style(typeof(Label))
            {
                Setters =
                {
                    new Setter{Property = Label.TextColorProperty, Value = primaryColor},
                    new Setter{Property = Label.FontSizeProperty, Value = Device.GetNamedSize(NamedSize.Small, typeof(Label))}
                }
            };

            var secondaryText = new Style(typeof(Label))
            {
                Setters =
                {
                    new Setter{Property = Label.TextColorProperty, Value = accentColor},
                    new Setter{Property = Label.FontSizeProperty, Value = Device.GetNamedSize(NamedSize.Small, typeof(Label))}
                }
            };

            var secondaryListText = new Style(typeof(Label))
            {
                Setters =
                {
                    new Setter{Property = Label.TextColorProperty, Value = Color.Default},
                    new Setter{Property = Label.FontSizeProperty, Value = Device.GetNamedSize(NamedSize.Small, typeof(Label))}
                }
            };

            var listCellTitleLabel = new Style(typeof(Label))
            {
                BasedOn = titleLabel,
                Setters =
                {
                    new Setter{Property = Label.HorizontalOptionsProperty, Value = LayoutOptions.StartAndExpand}
                }
            };

            Resources = new ResourceDictionary
            {
                //Colour Resources
                { "primaryColor", primaryColor },
                { "darkColor", darkColor },
                { "accent", accentColor },
                { "someText", accentColor },
                { "testRes", primaryColor },
                { "barColor", primaryColor },
                { "close", closeColor },
                { "accept", acceptanceColor },

                //Style Resources
                { "listTitle", listCellTitleLabel },
                { "secondaryListText", secondaryListText },
                { "subTitleText", secondaryTitleText },
                { "titleLabel", titleLabel },
                { "secondaryText", secondaryText }
            };
        }
    }
}
