using Pedidos.Interface.Android;
using Pedidos.Model.AppModels.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Pedidos.Model.AppModels
{
    public class InicioSesion
    {
        public string User { get; set; }
        public string Pass { get; set; }
        public bool RecordarPass { get; set; }

        public static InicioSesion GetDatosSesion(string usuario, string contrasena, bool remember, TipoSesion tipo)
        {
            return new InicioSesion
            {
                User = usuario,
                Pass = tipo == TipoSesion.Automatica ? DependencyService.Get<ISecurity>().Desencriptar(contrasena) : contrasena,
                RecordarPass = remember
            };
        }
    }
}
