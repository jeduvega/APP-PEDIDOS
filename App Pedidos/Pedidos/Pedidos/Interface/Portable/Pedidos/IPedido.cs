using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;

namespace Pedidos.Interface.Portable.Pedidos
{
    public interface IPedido
    {
        PedidoMovil PedidoMovil { get; set; }

        Task<bool> CargarCliente(ClienteMovil idCliente);
        //void ActualizarLista();
    }
}
