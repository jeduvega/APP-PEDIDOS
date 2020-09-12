using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.DBMovil;
using Pedidos.Model.DBMovil.Temporal;
using Pedidos.Sqlite;
using Pedidos.Tools;

namespace Pedidos.LocalServices
{
    public class ZPedidoCombosService
    {
        

        public ZPedidoCombosService()
        {
            
        }

        public List<ZPedidoComboDb> GetProductosDelCombo(ZPedidoDetalleDb detalle)
        {
            var producto = (from pc in UnitOfWorkGlobal.ProductoConjuntoRepository.GetQuerable()
                            where
                                pc.ProductoId == detalle.IdProducto
                            select new ProductoConjuntoDb
                            {
                                ProductoId = pc.ProductoId,
                                TipoConjunto = pc.TipoConjunto
                            }).FirstOrDefault();

            if (producto == null) new List<ZPedidoDetalleDb>();

            var productosCombo = (from pcd in UnitOfWorkGlobal.ProductoConjuntoDetalleRepository.GetQuerable()
                                  where
                                    pcd.ProductoId == producto.ProductoId
                                  select new ProductoConjuntoDetalleDb
                                  {
                                      Id = pcd.Id,
                                      Cantidad = pcd.Cantidad,
                                      ProductoId = pcd.ProductoId,
                                      ProductoConjuntoId = pcd.ProductoConjuntoId
                                  }).ToList();

            var desglosados = (from x in productosCombo
                               let ivaVentaInfo = GetIvaVenta(x.ProductoConjuntoId)
                               let ivaCompraInfo = GetIvaCompra(x.ProductoConjuntoId)
                               let precios = GetPrecioProducto(x.ProductoId, x.ProductoConjuntoId)
                               select new ZPedidoComboDb
                               {
                                   Id = detalle.PedidoDetalleId,
                                   NoPedido = detalle.PedidoId,
                                   ProductoId = x.ProductoId,
                                   ProductoComboId = x.ProductoConjuntoId,
                                   ValorIvaVenta = ivaVentaInfo.Item1,
                                   PrefijoIvaVenta = ivaVentaInfo.Item2,
                                   ValorIvaCompra = ivaCompraInfo.Item1,
                                   PrefijoIvaCompra = ivaCompraInfo.Item2,
                                   Cantidad = x.Cantidad,
                                   PrecioCosto = precios != null ? producto.TipoConjunto == 3 ? precios.PrecioCosto : precios.PrecioConjunto : 0,
                                   PrecioCostoPromedio = precios != null ? producto.TipoConjunto == 3 ? precios.PrecioCosto : precios.PrecioConjunto : 0,
                                   PrecioPublico = precios != null ? producto.TipoConjunto == 3 ? precios.PrecioConjunto : precios.PrecioVenta : 0,
                               }).ToList();

            return desglosados;
        }

        public void GuardarCombo(List<ZPedidoComboDb> productosCombo)
        {
            UnitOfWorkGlobal.ZPedidoComboRepository.InsertAll(productosCombo);
        }

        public void GuardarComboServidor(List<PedidoComboDb> productos, string noPedido, int idDetalleZ)
        {
            var combos = EntityConverterMovil.PedidoComboDbToZPedidoComboDb(productos, noPedido, idDetalleZ);
            UnitOfWorkGlobal.ZPedidoComboRepository.InsertAll(combos);
        }

        private ProductoConjuntoPreciosDb GetPrecioProducto(int productoId, int productoComboId)
        {
            var sucursalId = App.LocalData.SucursalId;

            var precio = (from cp in UnitOfWorkGlobal.ProductoConjuntoPreciosRepository.GetQuerable()
                          where cp.ProductoId == productoId
                                && cp.ProductoConjuntoId == productoComboId
                                && cp.SucursalId == sucursalId
                          select new ProductoConjuntoPreciosDb
                          {
                              PrecioConjunto = cp.PrecioConjunto,
                              PrecioVenta = cp.PrecioVenta,
                              PrecioCosto = cp.PrecioCosto
                          }).FirstOrDefault();

            return precio;
        }

        private Tuple<double, string> GetIvaVenta(int productoId)
        {
            var ivaId = (from x in UnitOfWorkGlobal.ProductoRepository.GetQuerable()
                         where
                               x.IdProducto == productoId
                         select x.IvaVentaId).FirstOrDefault();

            if (ivaId == 0) return new Tuple<double, string>(0, string.Empty);

            var iva = (from i in UnitOfWorkGlobal.IvaRepository.GetQuerable()
                       where
                            i.IvaId == ivaId
                       select new Tuple<double, string>(i.Valor, i.Prefijo)).FirstOrDefault();

            return iva;
        }

        private Tuple<double, string> GetIvaCompra(int productoId)
        {
            var ivaId = (from x in UnitOfWorkGlobal.ProductoRepository.GetQuerable()
                         where
                               x.IdProducto == productoId
                         select x.IvaCompraId).FirstOrDefault();

            if (ivaId == 0) return new Tuple<double, string>(0, string.Empty);

            var iva = (from i in UnitOfWorkGlobal.IvaRepository.GetQuerable()
                       where
                            i.IvaId == ivaId
                       select new Tuple<double, string>(i.Valor, i.Prefijo)).FirstOrDefault();

            return iva;
        }

        public void EliminarDetalleCombo(int productoId)
        {
            UnitOfWorkGlobal.ZPedidoComboRepository.Delete(x => x.ProductoId == productoId);
        }

        public void EliminarTodoComboZ()
        {
            UnitOfWorkGlobal.ZPedidoComboRepository.DeleteAll();
        }

        public List<ZPedidoComboDb> GetProductosCombo()
        {
            var productosCombo = UnitOfWorkGlobal.ZPedidoComboRepository.Get();
            return productosCombo;
        }

        public List<ZPedidoComboDb> GetProductos(int productoId)
        {
            var productosCombo = UnitOfWorkGlobal.ZPedidoComboRepository.Get(x => x.ProductoId == productoId);
            return productosCombo;
        }
    }
}
