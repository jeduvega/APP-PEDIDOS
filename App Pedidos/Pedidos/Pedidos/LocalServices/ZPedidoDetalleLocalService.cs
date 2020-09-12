using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;
using Pedidos.Model.AppModels.ExistenciasProductos;
using Pedidos.Model.DBMovil.Temporal;
using Pedidos.Sqlite;

namespace Pedidos.LocalServices
{
    public class ZPedidoDetalleLocalService
    {
        

        public ZPedidoDetalleLocalService()
        {
            
        }

        public int RegistrarDetalleZ(ZPedidoDetalleDb detalleZ)
        {
            return UnitOfWorkGlobal.ZPedidoDetalleRepository.Insert2(detalleZ);
        }

        public short GetConsecutivoPorPedido(string pedidoId)
        {
            return UnitOfWorkGlobal.ZPedidoDetalleRepository.Consecutivo(x => x.PedidoId == pedidoId, y => y.PedidoDetalleId);
        }

        public List<PedidoDetalleMovil> GetAllData()
        {
            var zDetalles = UnitOfWorkGlobal.ZPedidoDetalleRepository.Get();

            return zDetalles.Select(zDetalle => new PedidoDetalleMovil
            {
                PedidoDetalleId = zDetalle.PedidoDetalleId,
                PedidoId = zDetalle.PedidoId.ToString(),
                IdProducto = zDetalle.IdProducto,
                Descripcion = zDetalle.Descripcion,
                Cantidad = zDetalle.Cantidad,
                Precio = zDetalle.Precio,
                Total = zDetalle.Total,
                EsCombo = zDetalle.EsCombo,
                UsuarioId = App.LocalData.IdVendedor,
                VendedorId = App.LocalData.IdVendedor,
                DescripcionCorta = zDetalle.DescripcionCorta,
                EquipoId = App.LocalData.IdEquipo,
                AplicaPuntos = zDetalle.AplicaPuntos,
                CanalId = zDetalle.CanalId,
                ListaId = zDetalle.ListaId,
                EventoId = zDetalle.EventoId,
                CantidadDpc = zDetalle.CantidadDpc,
                Dc1 = zDetalle.Dc1,
                Dc2 = zDetalle.Dc2,
                Dc3 = zDetalle.Dc3,
                Dc4 = zDetalle.Dc4,
                Dc5 = zDetalle.Dc5,
                Df1 = zDetalle.Df1,
                Df2 = zDetalle.Df2,
                Df3 = zDetalle.Df3,
                Df4 = zDetalle.Df4,
                Df5 = zDetalle.Df5,
                ImpoConsumo = zDetalle.ImpoConsumo,
                MargenLiquidacion = zDetalle.MargenLiquidacion,
                MargenProducto = zDetalle.MargenProducto,
                MargenVenta = zDetalle.MargenVenta,
                PrecioCosto = zDetalle.PrecioCosto,
                PrecioVenta = zDetalle.PrecioVenta,
                PrecioCostoPromedio = zDetalle.PrecioCostoPromedio,
                PrecioPublicoReal = zDetalle.PrecioPublicoReal,
                ValorIvaCompra = zDetalle.ValorIvaCompra,
                ValorIvaVenta = zDetalle.ValorIvaVenta,
                PrefijoIvaCompra = zDetalle.PrefijoIvaCompra,
                PrefijoIvaVenta = zDetalle.PrefijoIvaVenta,
                DescuentoProducto = zDetalle.DescuentoProducto,
                CodigoAlterno = zDetalle.CodigoAlterno,
                TipoLiquidacionId = zDetalle.TipoLiquidacionId,
                IvaVentaId = zDetalle.IvaVentaId,
                IvaCompraId = zDetalle.IvaCompraId
            }).ToList();
        }

        public List<ZPedidoDetalleDb> GetPedidoDetalleZ()
        {
            var zDetalles = UnitOfWorkGlobal.ZPedidoDetalleRepository.Get();
            return zDetalles;
        }

        public void ActualizarDetalle(ZPedidoDetalleDb detalleZ)
        {
            UnitOfWorkGlobal.ZPedidoDetalleRepository.Update(detalleZ);
        }

        public void ActualizarDetalleLista(List<ZPedidoDetalleDb> detalleZ)
        {
            //var zDetalle = new ZPedidoDetalleDb
            //{
            //    PedidoId = Convert.ToInt32(detalleZ.PedidoId),
            //    Descripcion = detalleZ.Descripcion,
            //    Cantidad = detalleZ.Cantidad,
            //    IdProducto = detalleZ.IdProducto,
            //    Precio = detalleZ.Precio,
            //    EsCombo = detalleZ.EsCombo,
            //    Total = detalleZ.Total
            //};

            UnitOfWorkGlobal.ZPedidoDetalleRepository.DeleteAll();
            UnitOfWorkGlobal.ZPedidoDetalleRepository.InsertAll(detalleZ);
        }

        public void EliminarDetalle(ZPedidoDetalleDb detalleZ)
        {
            //var zDetalle = new ZPedidoDetalleDb
            //{
            //    PedidoId = Convert.ToInt32(detalleZ.PedidoId),
            //    Descripcion = detalleZ.Descripcion,
            //    Cantidad = detalleZ.Cantidad,
            //    IdProducto = detalleZ.IdProducto,
            //    Precio = detalleZ.Precio,
            //    EsCombo = detalleZ.EsCombo,
            //    Total = detalleZ.Total
            //};

            UnitOfWorkGlobal.ZPedidoDetalleRepository.Delete(detalleZ);
        }

        public void EliminarTodoDetalle()
        {
            UnitOfWorkGlobal.ZPedidoDetalleRepository.DeleteAll();
        }

        public ZPedidoDetalleDb GetDetalle(int productoId)
        {
            var detalleZ = UnitOfWorkGlobal.ZPedidoDetalleRepository.GetFirst(x => x.IdProducto == productoId);
            return detalleZ;
        }

        public void DeleteDetalle(int productoId)
        {
            UnitOfWorkGlobal.ZPedidoDetalleRepository.Delete(x => x.IdProducto == productoId);
        }

        public void DeleteAllData()
        {
            UnitOfWorkGlobal.ZPedidoDetalleRepository.DeleteAll();
        }

        public List<ExistenciaProducto> GetProductosEnZ()
        {
            var productoServidorEnZ = (from x in UnitOfWorkGlobal.ZPedidoDetalleRepository.GetQuerable()
                                       select new ExistenciaProducto
                                       {
                                           ProductoId = x.IdProducto,
                                           Cantidad = x.Cantidad,
                                           EsCombo = x.EsCombo
                                     }).ToList();

            var idCombos = productoServidorEnZ.Where(x => x.EsCombo).Select(y => y.ProductoId).ToList();

            if (!idCombos.Any()) return productoServidorEnZ;

            var productosCombo = (from x in UnitOfWorkGlobal.ZPedidoComboRepository.GetQuerable().Where(y => idCombos.Contains(y.ProductoId)).ToList()
                                  join xa in productoServidorEnZ.Where(pz => pz.EsCombo) on x.ProductoId equals xa.ProductoId
                                  select new ExistenciaProducto
                                  {
                                      ProductoId = x.ProductoComboId,
                                      Cantidad = (x.Cantidad * xa.Cantidad)
                                  }).ToList();

            if (!productosCombo.Any()) return productoServidorEnZ;

            var soloProductosNormales = productoServidorEnZ.Where(y => !y.EsCombo).Concat(productosCombo);

            var resultadoUnido = (from x in soloProductosNormales
                                  group x by x.ProductoId
                                  into g
                                  select new ExistenciaProducto
                                  {
                                      ProductoId = g.Key,
                                      Cantidad = g.Sum(y => y.Cantidad)
                                  }).ToList();

            return resultadoUnido;
        }
    }
}
