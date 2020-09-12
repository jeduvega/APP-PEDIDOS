using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.Tools;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class ProductosComboWebService
    {
        #region Constructor

        public ProductosComboWebService(BDPlusEntities db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos

        public void NuevoProductoCombo(List<PedidoComboDb> listaProductosCombo)
        {
            var pComboServidor = EntityConverter.PComboMoviltoPComboServidor(listaProductosCombo);
            _db.SalidasDeMercanciaComboes.AddRange(pComboServidor);

            _db.SaveChanges();
        }

        public List<PedidoComboDb> GetProductosCombo(int productoId, short sucursalId)
        {
            var list = new List<PedidoComboDb>();
            var iva = _db.Ivas;

            var detalleCombo = (from x in _db.ProductosConjuntosDetalles
                                join xb in _db.ProductosConjuntosPrecios on new { x.ProductoId, x.Id, sucursal = sucursalId }  equals new { xb.ProductoId, xb.Id, sucursal = xb.SucursalId }
                                join xc in _db.Productos on x.ProductoConjuntoId equals xc.ProductoId
                                where 
                                    x.ProductoId == productoId
                                select new PedidoComboDb
                                {
                                    ProductoId = x.ProductoId,
                                    ProductoComboId = x.ProductoConjuntoId,
                                    ValorIvaVenta = iva.Where(z => z.IvaId == xc.IvaVentaId).Select(y => y.Valor).FirstOrDefault(),
                                    PrefijoIvaVenta = iva.Where(z => z.IvaId == xc.IvaVentaId).Select(y => y.Prefijo).FirstOrDefault(),
                                    ValorIvaCompra = iva.Where(z => z.IvaId == xc.IvaCompraId).Select(y => y.Valor).FirstOrDefault(),
                                    PrefijoIvaCompra = iva.Where(z => z.IvaId == xc.IvaCompraId).Select(y => y.Prefijo).FirstOrDefault(),
                                    Cantidad = x.Cantidad,
                                    //PrecioCosto = xb.PrecioCosto,
                                    PrecioCosto = xc.EsAncheta ? xb.PrecioCosto : xb.PrecioConjunto,
                                    PrecioCostoPromedio = xc.EsAncheta ? xb.PrecioCosto : xb.PrecioConjunto,
                                    PrecioPublico = xc.EsAncheta ? xb.PrecioConjunto : xb.PrecioVenta
                                }).ToList();

            return detalleCombo;
        }

        private ProductoConjuntoPreciosDb GetPrecioProducto(int productoId, int productoComboId, int sucursalId)
        {
            var precio = (from cp in _db.ProductosConjuntosPrecios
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
            var p = (from pr in _db.Productos
                       where 
                        pr.ProductoId == productoId
                     select pr).FirstOrDefault();

            var iva = (from i in _db.Ivas
                       where 
                            i.IvaId == p.IvaVentaId
                       select new { i.Valor, i.Prefijo }).FirstOrDefault();

            return new Tuple<double, string>(iva.Valor, iva.Prefijo);
        }

        private Tuple<double, string> GetIvaCompra(int productoId)
        {
            var p = (from pr in _db.Productos
                     where
                      pr.ProductoId == productoId
                     select pr).FirstOrDefault();

            var iva = (from i in _db.Ivas
                       where
                            i.IvaId == p.IvaCompraId
                       select new { i.Valor, i.Prefijo }).FirstOrDefault();

            return new Tuple<double, string>(iva.Valor, iva.Prefijo);
        }

        #endregion
    }
}