using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;

namespace Pedidos.Interface.Ruta
{
    public interface IActualizarDatosRuta
    {
        void ActualizarDatosRuta(int diaRuta, List<RutaMovil> rutas = null,  bool externalCall = false);
    }
}
