using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.Model.AppModels;
using Pedidos.Model.DBMovil;
using Pedidos.Sqlite;
using Pedidos.Tools;

namespace Pedidos.LocalServices
{
    public class PedidoLocalService : IConnectionPedido
    {
        

        public PedidoLocalService()
        {
            
        }

        public async Task<List<ProductosSinExistencia>> RegistrarPedido(PedidoMovil pedido)
        {
            return await Task.Run(() => GuardarPedido(pedido));
        }

        public List<ProductosSinExistencia> GuardarPedido(PedidoMovil pedido)
        {
            var nP = EntityConverterMovil.PedidoMovilToPedidoDb(pedido);
            var idPedido = UnitOfWorkGlobal.PedidoRepository.Insert2(nP);

            if (!pedido.PedidoDetalle.Any()) return new List<ProductosSinExistencia>();
            var nuevoDetalle = EntityConverterMovil.DetalleMovilToDetalleDb(pedido.PedidoDetalle.ToList());
            UnitOfWorkGlobal.PedidoDetalleRepository.InsertAll(nuevoDetalle);

            var combos = UnitOfWorkGlobal.ZPedidoComboRepository.Get();
            if (!combos.Any()) return new List<ProductosSinExistencia>();
            var combosDb = EntityConverterMovil.PComboZtoPComboDb(combos);
            UnitOfWorkGlobal.PedidoComboRepository.InsertAll(combosDb);

            return new List<ProductosSinExistencia>();
        }

        public async Task<List<PedidoMovil>> CargarPedidos(int vendedorId, int criterio = 0, DateTime date = default)
        {
            return await Task.Run(() => PedidosActuales(vendedorId, date));
        }

        private List<PedidoMovil> PedidosActuales(int vendedorId, DateTime date = default)
        {
            if (date == default) date = DateTime.Now;
            var p = UnitOfWorkGlobal.PedidoRepository.Get(x => x.FechaPedido.Date == date.Date && x.UsuarioId == vendedorId);

            if (p.Count == 0) return new List<PedidoMovil>();

            var pe = p.Select(x => new PedidoMovil
            {
                PedidoId = x.PedidoId,
                IdCliente = x.IdCliente,
                RutaId = x.RutaId,
                MotivoId = x.MotivoId,
                Procesado = x.Procesado,
                NombreCliente = x.NombreCliente,
                Observacion = x.Observacion,
                FechaPedido = x.FechaPedido,
                TotalPedido = x.TotalPedido,
                BodegaId = x.BodegaId,
                CentroDeCostoId = x.CentroDeCostoId,
                Consecutivo = x.Consecutivo,
                EmpresaId = x.EmpresaId,
                IdEquipo = x.IdEquipo,
                TotalIva = x.TotalIva,
                TotalUtilidad = x.TotalUtilidad,
                NoIdentificacionCliente = x.NoIdentificacionCliente,
                PedidoDetalle = UnitOfWorkGlobal.PedidoDetalleRepository.GetQuerable()
                                          .Where(z => z.PedidoId == x.PedidoId)
                                          .Select(y => new PedidoDetalleMovil
                                          {
                                              PedidoId = y.PedidoId,
                                              IdProducto = y.IdProducto,
                                              PedidoDetalleId = y.PedidoDetalleId,
                                              Descripcion = y.Descripcion,
                                              Cantidad = y.Cantidad,
                                              Precio = y.Precio,
                                              Total = y.Total,
                                              EsCombo = y.EsCombo,
                                              UsuarioId = y.UsuarioId,
                                              VendedorId = y.VendedorId,
                                              EquipoId = y.EquipoId,
                                              CanalId = y.CanalId,
                                              ListaId = y.ListaId,
                                              EventoId = y.EventoId,
                                              PrecioVenta = y.PrecioVenta,
                                              CodigoAlterno = y.CodigoAlterno,
                                              PrecioCosto = y.PrecioCosto,
                                              PrecioCostoPromedio = y.PrecioCostoPromedio,
                                              DescuentoProducto = y.DescuentoProducto,
                                              CantidadDpc = y.CantidadDpc,
                                              AplicaPuntos = y.AplicaPuntos,
                                              DescripcionCorta = y.DescripcionCorta,
                                              Df1 = y.Df1,
                                              Df2 = y.Df2,
                                              Df3 = y.Df3,
                                              Df4 = y.Df4,
                                              Df5 = y.Df5,
                                              Dc1 = y.Dc1,
                                              Dc2 = y.Dc2,
                                              Dc3 = y.Dc3,
                                              Dc4 = y.Dc4,
                                              Dc5 = y.Dc5,
                                              MargenVenta = y.MargenVenta,
                                              MargenProducto = y.MargenProducto,
                                              MargenLiquidacion = y.MargenLiquidacion,
                                              ImpoConsumo = y.ImpoConsumo,
                                              IvaCompraId = y.IvaCompraId,
                                              PrefijoIvaCompra = y.PrefijoIvaCompra,
                                              ValorIvaCompra = y.ValorIvaCompra,
                                              IvaVentaId = y.IvaVentaId,
                                              ValorIvaVenta = y.ValorIvaVenta,
                                              PrefijoIvaVenta = y.PrefijoIvaVenta,
                                              PrecioPublicoReal = y.PrecioPublicoReal,
                                              TipoLiquidacionId = y.TipoLiquidacionId
                                          }).ToList()
            }).ToList();

            return pe;
        }

        private bool CheckPedido(string doc)
        {
            var result = UnitOfWorkGlobal.PedidoRepository.GetFirst(x => x.PedidoId == doc);
            if (result != null)
            {
                return result.Procesado;
            }

            return false;
        }

        public Task<PedidoMovil> CargarPedido(int vendedorId, int pedidoId)
        {
            return null;
        }

        public async Task<List<PedidoMovil>> GetPedidosCliente(int clienteId)
        {
            return await Task.Run(() => ConsultaPedido(clienteId));
        }

        private List<PedidoMovil> ConsultaPedido(int clienteId)
        {
            var p = UnitOfWorkGlobal.PedidoRepository.Get(x => x.FechaPedido.Date == DateTime.Now.Date);
            var pMovil = EntityConverterMovil.ListaPedidoDbToListaPedidoMovil(p);

            return pMovil;
        }

        public async Task<List<PedidoDb>> GetPedidosDb()
        {
            return await Task.Run(() => PedidosDb());
        }

        private List<PedidoDb> PedidosDb()
        {
            return UnitOfWorkGlobal.PedidoRepository.Get();
        }

        public async Task<PedidoDb> GetPedido()
        {
            return await Task.Run(() => Pedido());
        }

        private PedidoDb Pedido()
        {
            return UnitOfWorkGlobal.PedidoRepository.GetFirst(x => x.IdEquipo == App.LocalData.IdEquipo && x.Consecutivo > 0);
        }

        public async Task<int> GetConsecutivo()
        {
            return await Task.Run(() => Consecutivo());
        }

        private int Consecutivo()
        {
            return UnitOfWorkGlobal.PedidoRepository.Consecutivo(y => y.IdEquipo == App.LocalData.IdEquipo, x => x.Consecutivo);
        }

        public async Task<int> GetLastId()
        {
            return await Task.Run(() => LastId());
        }

        private int LastId()
        {
            return UnitOfWorkGlobal.PedidoRepository.LastInsertedId();
        }

        public async Task DeleteLastRecord(string id)
        {
            await Task.Run(() => DeleteRecord(id));
        }

        public void DeleteRecord(string id)
        {
            var pedido = UnitOfWorkGlobal.PedidoRepository.GetFirst(x => x.PedidoId == id);

            if (pedido != null)
                UnitOfWorkGlobal.PedidoRepository.Delete(pedido);
        }

        public void DeleteDetalleRecord(string idPedido)
        {
            var detalles = UnitOfWorkGlobal.PedidoDetalleRepository.Get(x => x.PedidoId == idPedido);

            if (detalles.Count != 0)
            {
                foreach (var i in detalles)
                {
                    UnitOfWorkGlobal.PedidoDetalleRepository.Delete(x => x.IdProducto == i.IdProducto && x.PedidoId == idPedido);

                    if (i.EsCombo)
                    {
                        UnitOfWorkGlobal.PedidoComboRepository.Delete(y => y.ProductoId == i.IdProducto && y.NoPedido == idPedido);
                    }
                }
            }
        }

        public void BorrarTodo()
        {
            UnitOfWorkGlobal.PedidoRepository.DeleteAll();
        }

        public List<PedidoComboDb> GetAllPedidoCombosRecords()
        {
            return UnitOfWorkGlobal.PedidoComboRepository.Get();
        }

        public async Task ActualizarEstado(string pedidoId)
        {
            await Task.Run(() => UpdateEstadoPedido(pedidoId));
        }

        public void UpdateEstadoPedido(string pId)
        {
            var p = UnitOfWorkGlobal.PedidoRepository.GetFirst(x => x.PedidoId == pId);

            if (p == null) return;

            p.Procesado = true;
            UnitOfWorkGlobal.PedidoRepository.Update(p);
        }

        public Task<bool> VerificarSalidaServidor(string pedidoId)
        {
            throw new NotImplementedException();
        }
    }
}
