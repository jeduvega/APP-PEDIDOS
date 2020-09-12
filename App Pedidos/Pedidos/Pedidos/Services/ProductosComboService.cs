using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.LocalServices;
using Pedidos.Model.DBMovil;
using Pedidos.Model.DBMovil.Temporal;
using Pedidos.ServidorServices;

namespace Pedidos.Services
{
    public class ProductosComboService
    {
        public IConnectionProductosCombo Conexion { get; set; }

        public ProductosComboService(bool servidor)
        {
            Conexion = servidor
                ? (IConnectionProductosCombo)new ProductoComboServidorService()
                : new ProductosComboLocalService();
        }

        //public async Task<List<ProductoConjuntoDetalleDb>> GetListaProductosCombo(ZPedidoDetalleDb detalle)
        //{
        //    //return await Task.Run(() => Conexion.GetProductosCombo(detalle));
        //}

        public void GuardaCombo(List<PedidoComboDb> listaProductos)
        {
            Conexion.GuardarProductosCombo(listaProductos);
        }
    }
}
