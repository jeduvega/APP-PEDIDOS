using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Conexion;
using Pedidos.Model.AppModels;
using Pedidos.Model.AppModels.Enums;
using Pedidos.Model.DBMovil;
using Pedidos.Model.DBMovil.Temporal;
using Pedidos.Sqlite;
using Pedidos.Tools;

namespace Pedidos.LocalServices
{
    public class ProductosLocalService : IConnectionProductos
    {
        

        public ProductosLocalService()
        {
            
        }


        public List<ProductoMovil> ListaProductos { get; set; }

        public async Task<ProductoEspecial> EstudioProducto(int productoId, int? clienteId, short sucursalId, short equipoId)
        {
            return await GetProductoEspecial(productoId, clienteId, sucursalId, equipoId);
        }

        public Task<List<ProductoMovil>> GetProductosVendedor(short sucursalId, int vendedorId, string busqueda, int criterio = 0)
        {
            return null;
        }

        public async Task<ProductoMovil> GetProducto(int productoId, int? clienteId)
        {
            return await Task.Run(() => InfoProducto(productoId, clienteId));
        }

        private ProductoMovil InfoProducto(int productoId, int? clienteId = null)
        {
            var dpc = true;

            if (clienteId != null)
            {
                dpc = (from x in UnitOfWorkGlobal.ClienteRepository.GetQuerable()
                       where
                            x.ClienteId == clienteId
                       select x.AplicaDpc).FirstOrDefault();
            }

            var producto = GetProductoInfo(productoId);

            if (producto == null) throw new ArgumentNullException("No existe el producto en la base de datos");
            var l = new List<ProductoMovil>();

            var list = new List<ProductoMovil>
            {
                producto
            };

            var pEspecial = GetEspecialProduct(list, clienteId, App.LocalData.SucursalId, 0);

            var index = 0;

            foreach (var i in list)
            {
                var pp = pEspecial.Where(x => x.ProductoId == i.IdProducto).Select(y => y).FirstOrDefault();
                i.InformacionVenta = pp ?? GetDefaultEspecial(i.IdProducto);
                l.Add(i);
                l[index] = CheckDpc(i, dpc);
                index++;
            }

            return list.Where(x => x.IdProducto == productoId).Select(x => x).FirstOrDefault();
        }

        private ProductoMovil GetProductoInfo(int pId)
        {
            var p = (from x in UnitOfWorkGlobal.ProductoRepository.GetQuerable()
                     where
                        x.IdProducto == pId
                     select new ProductoMovil
                     {
                         IdProducto = x.IdProducto,
                         IdFamilia1 = x.IdFamilia1,
                         IdFamilia2 = x.IdFamilia2,
                         IdFamilia3 = x.IdFamilia3,
                         IdFamilia4 = x.IdFamilia4,
                         IdFamilia5 = x.IdFamilia5,
                         CasaComercialId = x.CasaComercialId,
                         ProveedorId = x.ProveedorId,
                         MarcaId = x.MarcaId,
                         DescripcionLarga = x.DescripcionLarga,
                         DescripcionCorta = x.DescripcionCorta,
                         Existencias = x.Existencias,
                         PrecioCosto = x.PrecioCosto,
                         PrecioCostoPromedio = x.PrecioCostoPromedio,
                         PrecioPublico1 = x.PrecioPublico1,
                         PrecioPublico2 = x.PrecioPublico2,
                         PrecioPublico3 = x.PrecioPublico3,
                         PrecioPublico4 = x.PrecioPublico4,
                         Cantidad1 = x.Cantidad1,
                         Cantidad2 = x.Cantidad2,
                         Cantidad3 = x.Cantidad3,
                         Cantidad4 = x.Cantidad4,
                         Utilidad1 = x.Utilidad1,
                         Utilidad2 = x.Utilidad2,
                         Utilidad3 = x.Utilidad3,
                         Utilidad4 = x.Utilidad4,
                         EsCombo = x.EsCombo,
                         Embalaje = x.Embalaje,
                         Dc1 = x.Dc1,
                         Dc2 = x.Dc2,
                         Dc3 = x.Dc3,
                         Dc4 = x.Dc4,
                         Dc5 = x.Dc5,
                         Df1 = x.Df1,
                         Df2 = x.Df2,
                         Df3 = x.Df3,
                         Df4 = x.Df4,
                         Df5 = x.Df5,
                         IvaVentaId = x.IvaVentaId,
                         IvaCompraId = x.IvaCompraId,
                         EsAncheta = x.EsAncheta,
                         EsBolsa = x.EsBolsa,
                         EsConcesion = x.EsConcesion,
                         EsObsequio = x.EsObsequio,
                         EsProduccion = x.EsProduccion,
                         EsServicio = x.EsServicio,
                         Interno = x.Interno,
                         NoManejaInventario = x.NoManejaInventario,
                         PerteneceAsociacion = x.PerteneceAsociacion,
                         ProductoWeb = x.ProductoWeb,
                         TieneLote = x.TieneLote,
                         ImpoConsumo = x.ImpoConsumo,
                         TieneSerial = x.TieneSerial,
                         VenderXFraccion = x.VenderXFraccion,
                         VenderXPeso = x.VenderXPeso,
                         NombreProveedor = x.NombreProveedor
                     }).FirstOrDefault();

            return p;
        }


        public async Task<List<ProductoMovil>> GetListaProductos(string busqueda, int criterio, short sucursalId)
        {
            return await Task.Run(() => GetProductos(busqueda, criterio, sucursalId));
        }

        public List<ProductoMovil> GetProductos(string busqueda, int criterio, short sucursalId)
        {
            var productosDb = (from p in UnitOfWorkGlobal.ProductoRepository.GetQuerable()
                               where
                                    (busqueda == string.Empty || p.DescripcionLarga.ToLower().Contains(busqueda.ToLower()))
                                    && (criterio == 0 || p.IdProducto < criterio)
                               select new ProductoDb
                               {
                                   IdProducto = p.IdProducto,
                                   DescripcionLarga = p.DescripcionLarga,
                                   DescripcionCorta = p.DescripcionCorta,
                                   ProveedorId = p.ProveedorId,
                                   CasaComercialId = p.CasaComercialId,
                                   MarcaId = p.MarcaId,
                                   ImpoConsumo = p.ImpoConsumo,
                                   Existencias = p.Existencias,
                                   IvaVentaId = p.IvaVentaId,
                                   IvaCompraId = p.IvaCompraId,
                                   PrecioCosto = p.PrecioCosto,
                                   PrecioPublico1 = p.PrecioPublico1,
                                   PrecioPublico2 = p.PrecioPublico2,
                                   PrecioPublico3 = p.PrecioPublico3,
                                   PrecioPublico4 = p.PrecioPublico4,
                                   IdFamilia1 = p.IdFamilia1,
                                   IdFamilia2 = p.IdFamilia2,
                                   IdFamilia3 = p.IdFamilia3,
                                   IdFamilia4 = p.IdFamilia4,
                                   IdFamilia5 = p.IdFamilia5,
                                   Cantidad1 = p.Cantidad1,
                                   Cantidad2 = p.Cantidad2,
                                   Cantidad3 = p.Cantidad3,
                                   Cantidad4 = p.Cantidad4,
                                   Utilidad1 = p.Utilidad1,
                                   Utilidad2 = p.Utilidad2,
                                   Utilidad3 = p.Utilidad3,
                                   Utilidad4 = p.Utilidad4,
                                   EsCombo = p.EsCombo,
                                   Dc1 = p.Dc1,
                                   Dc2 = p.Dc2,
                                   Dc3 = p.Dc3,
                                   Dc4 = p.Dc4,
                                   Dc5 = p.Dc5,
                                   Df1 = p.Df1,
                                   Df2 = p.Df2,
                                   Df3 = p.Df3,
                                   Df4 = p.Df4,
                                   Df5 = p.Df5,
                                   Embalaje = p.Embalaje,
                                   EsProduccion = p.EsProduccion,
                                   NoManejaInventario = p.NoManejaInventario,
                                   EsAlterno = p.EsAlterno,
                                   EsConcesion = p.EsConcesion,
                                   EsServicio = p.EsServicio,
                                   TieneSerial = p.TieneSerial,
                                   TieneLote = p.TieneLote,
                                   ProductoWeb = p.ProductoWeb,
                                   Interno = p.Interno,
                                   EsAncheta = p.EsAncheta,
                                   VenderXPeso = p.VenderXPeso,
                                   PerteneceAsociacion = p.PerteneceAsociacion,
                                   EsBolsa = p.EsBolsa,
                                   VenderXFraccion = p.VenderXFraccion,
                                   EsObsequio = p.EsObsequio,
                                   PrecioCostoPromedio = p.PrecioCostoPromedio,
                                   NombreProveedor = p.NombreProveedor
                               }).OrderByDescending(x => x.DescripcionLarga).ToList();

            var productosMovil = EntityConverterMovil.ListaProductosDbToProductosMovil(productosDb);
            return productosMovil;
        }

        private ProductoEspecial GetProductoListaEspecial(int productoId, int? clienteId, int sucursalId)
        {
            var fecha = DateTime.Now;
            var sw = new Stopwatch();
            sw.Start();

            var producto = (from x in UnitOfWorkGlobal.ProductoRepository.GetQuerable()
                            where
                                x.IdProducto == productoId
                            select new
                            {
                                x.IdProducto,
                                x.ImpoConsumo,
                                MargenProducto = x.Utilidad1,
                                CantidadSalida = x.Cantidad1,
                                x.PrecioCosto,
                                x.PrecioCostoPromedio,
                                PrecioPublico = x.PrecioPublico1,
                                PrecioPublicoReal = x.PrecioPublico1,
                                MargenVenta = 0,
                                CantidadDpc = x.Cantidad1
                            }).FirstOrDefault();

            if (producto == null) return null;

            //var pPrecios = (
            //     from pp in UnitOfWorkGlobal.ProductosPrecioRepository.GetQuerable()
            //     where
            //         pp.ProductoId == productoId
            //         && pp.SucursalId == sucursalId
            //     select new
            //     {
            //         pp.ProductoId,
            //         MargenProducto = pp.Utilidad1,
            //         CantidadSalida = pp.Cantidad1,
            //         PrecioCosto = pp.PrecioCostoNeto,
            //         PrecioCostoPromedio = pp.PrecioCostoPromedio,
            //         PrecioPublico = pp.PrecioPublico1,
            //         PrecioPublicoReal = pp.PrecioPublico1,
            //         //MargenVenta = (100.0 - (100.0 * pp.PrecioCosto)),
            //         MargenVenta = 0,
            //         CantidadDpc = pp.Cantidad1
            //     }).ToList();

            //if (pPrecios == null) return null;

            //var b = (from x in producto
            //         join xa in pPrecios on x.IdProducto equals xa.ProductoId
            //         select new
            //         {
            //             x.ImpoConsumo,
            //             x.IdProducto,
            //             xa.MargenProducto,
            //             xa.CantidadSalida,
            //             xa.PrecioCosto,
            //             xa.PrecioCostoPromedio,
            //             xa.PrecioPublico,
            //             xa.PrecioPublicoReal,
            //             xa.MargenVenta,
            //             xa.CantidadDpc
            //         }).FirstOrDefault();

            Debug.WriteLine("------------------    Tiempo 1 consulta: " + sw.Elapsed + "    -------------------");

            var cliente = (from x in UnitOfWorkGlobal.ClienteRepository.GetQuerable()
                           where
                                x.ClienteId == clienteId
                           select new ClienteDb
                           {
                               ClienteId = x.ClienteId,
                               ListaId = x.ListaId,
                               FechaInicioLista = x.FechaInicioLista,
                               FechaFinLista = x.FechaFinLista
                           }).ToList();

            var lista = UnitOfWorkGlobal.ListaPreciosRepository.Get();
            var listaDetalle = UnitOfWorkGlobal.ListaPreciosDetalleRepository.Get();

            var a = (from c in cliente
                     join l in lista on c.ListaId equals l.ListaId
                     join ld in listaDetalle on l.ListaId equals ld.ListaId
                     where
                        // Filtros
                        ld.ProductoId == productoId
                        && c.ClienteId == clienteId
                        && l.SucursalId == sucursalId
                        && c.FechaInicioLista <= fecha
                        && c.FechaFinLista >= fecha
                     select new ProductoEspecial
                     {
                         DescuentoProducto = 0,
                         CantidadEntrada = 0,
                         PrecioVenta = ld.PrecioLista,
                         NoRemision = string.Empty,
                         NoApartado = string.Empty,
                         ListaId = ld.ListaId,
                         CanalId = 0,
                         EventoId = 0,
                         ImpoConsumo = producto.ImpoConsumo,
                         MargenProducto = producto.MargenProducto,
                         CantidadSalida = producto.CantidadSalida,
                         PrecioCosto = producto.PrecioCosto,
                         PrecioCostoPromedio = producto.PrecioCostoPromedio,
                         PrecioPublico = producto.PrecioPublico,
                         PrecioPublicoReal = producto.PrecioPublicoReal,
                         MargenVenta = (100.0 - (100.0 * (producto.PrecioCosto / ld.PrecioLista))),
                         CantidadDpc = producto.CantidadDpc,
                         TipoLiquidacionId = 0
                     }).AsQueryable();

            var model = a.FirstOrDefault();
            sw.Stop();
            Debug.WriteLine("------------------    Tiempo 2 consulta: " + sw.Elapsed + "    -------------------");

            return model;
        }

        private ProductoEspecial GetProductoCanalEspecial(int productoId, int? clienteId, int sucursalId)
        {
            var fecha = DateTime.Now;
            var cliente = UnitOfWorkGlobal.ClienteRepository.Get(x => x.ClienteId == clienteId);
            var canal = UnitOfWorkGlobal.CanalPreciosRepository.Get(x => x.CanalId == cliente[0].CanalId);
            var eCanal = UnitOfWorkGlobal.ExcluirCanalRepository.Get(x => x.CanalId == cliente[0].CanalId);

            if (canal == null) return null;

            var canalProductos = (from c in cliente
                                  join ca in canal on c.CanalId equals ca.CanalId
                                  join cae in eCanal on c.CanalId equals cae.CanalId into lj
                                  from cae in lj.DefaultIfEmpty()
                                  where
                                        c.FechaInicioCanal <= fecha
                                        && c.FechaFinCanal >= fecha
                                  select new
                                  {
                                      cae.CanalId,
                                      ca.EntregaPuntos,
                                      ca.Redondeo,
                                      ca.Tipo,
                                      ca.Valor,
                                      CategoriaCanal = cae == null ? 0 : cae.CategoriaCanal,
                                      CategoriaId = cae == null ? 0 : cae.CategoriaId
                                  }).ToList();

            if (!canalProductos.Any()) return null;

            var consulta = UnitOfWorkGlobal.ProductoRepository.GetQuerable().AsQueryable().Where(x => x.IdProducto == productoId);

            foreach (var item in canalProductos)
            {
                switch (item.CategoriaCanal)
                {
                    case CategoriaCanal.CasaComercial:
                        consulta = consulta.Where(x => x.CasaComercialId != item.CategoriaId);
                        break;
                    case CategoriaCanal.Departamento:
                        consulta = consulta.Where(x => x.IdFamilia1 != item.CategoriaId);
                        break;
                    case CategoriaCanal.Seccion:
                        consulta = consulta.Where(x => x.IdFamilia2 != item.CategoriaId);
                        break;
                    case CategoriaCanal.Familia:
                        consulta = consulta.Where(x => x.IdFamilia3 != item.CategoriaId);
                        break;
                    case CategoriaCanal.SubFamilia:
                        consulta = consulta.Where(x => x.IdFamilia4 != item.CategoriaId);
                        break;
                    case CategoriaCanal.Producto:
                        consulta = consulta.Where(x => x.IdProducto != item.CategoriaId);
                        break;
                }
            }

            var pPrecios = UnitOfWorkGlobal.ProductosPrecioRepository.Get(x => x.ProductoId == productoId);

            var productoCanal = (from c in consulta
                                 join x in pPrecios on c.IdProducto equals x.ProductoId
                                 select new
                                 {
                                     x.PrecioPublico1,
                                     x.Utilidad1,
                                     PrecioCosto = x.PrecioCostoNeto,
                                     c.IvaVentaId,
                                     x.PrecioCostoPromedio,
                                     c.IvaCompraId,
                                     c.ImpoConsumo,
                                     x.Cantidad1
                                 }).FirstOrDefault();

            if (productoCanal == null) return null;

            var caracteristicaCanal = canalProductos[0];
            if (caracteristicaCanal == null) return null;

            //var caracteristicaCanal = canalProductos.FirstOrDefault();
            //if (caracteristicaCanal == null) return null;

            var canalId = caracteristicaCanal.CanalId;
            var margenProducto = productoCanal.Utilidad1;
            var precioVenta = productoCanal.PrecioPublico1;

            switch (caracteristicaCanal.Tipo)
            {
                case TipoCanal.PuntosAlMargen:
                    margenProducto = productoCanal.Utilidad1 + caracteristicaCanal.Valor;
                    precioVenta = productoCanal.PrecioPublico1 * (1 + (margenProducto / 100));
                    break;
                case TipoCanal.AplicarPorcentajeConIvaPrecioventa:
                    precioVenta = productoCanal.PrecioPublico1 * (1 + (caracteristicaCanal.Valor / 100));
                    margenProducto = (100.0 - (100.0 * productoCanal.PrecioCosto) / precioVenta);
                    break;
                case TipoCanal.AplicarPorcentajeSinIvaPrecioventa:
                    {
                        var ivaRepository = UnitOfWorkGlobal.IvaRepository.GetQuerable();
                        var valorIva = ivaRepository.FirstOrDefault(x => x.IvaId == productoCanal.IvaVentaId)?.Valor ?? 0;
                        var baseIva = productoCanal.PrecioPublico1 * (1 / (1 + (valorIva / 100.0)));
                        var porcentaje = (1 + (caracteristicaCanal.Valor / 100));
                        var porcentajeIva = (1 + (valorIva / 100));
                        precioVenta = (baseIva * porcentaje) * porcentajeIva;
                        margenProducto = (100.0 - (100.0 * productoCanal.PrecioCosto) / precioVenta);
                    }
                    break;
                case TipoCanal.CostoPromedio:
                    var precioCostoPromedio = productoCanal.PrecioCostoPromedio *
                                              (1 + (caracteristicaCanal.Valor / 100));
                    precioVenta = precioCostoPromedio * (1 + (margenProducto / 100));
                    break;
                case TipoCanal.AplicarMargen:
                    margenProducto = caracteristicaCanal.Valor;
                    precioVenta = productoCanal.PrecioPublico1 * (1 + (margenProducto / 100));
                    break;
                case TipoCanal.UltimoCosto:
                    var precioCosto = productoCanal.PrecioCosto * (1 + (caracteristicaCanal.Valor / 100));
                    precioVenta = precioCosto * (1 + (margenProducto / 100));
                    break;
                case TipoCanal.VenderAlCosto:
                    margenProducto = 0;
                    precioVenta = productoCanal.PrecioCosto;
                    break;
                case TipoCanal.VenderSinIva:
                    {
                        var ivaRepository = UnitOfWorkGlobal.IvaRepository.GetQuerable();
                        var valorIva = ivaRepository.FirstOrDefault(x => x.IvaId == productoCanal.IvaVentaId)?.Valor ??
                                       0;
                        precioVenta = productoCanal.PrecioPublico1 * (1 / (1 + (valorIva / 100.0)));
                        margenProducto = (100.0 - (100.0 * productoCanal.PrecioCosto) / precioVenta);
                    }
                    break;
            }

            return new ProductoEspecial
            {
                IvaVentaId = productoCanal.IvaVentaId,
                IvaCompraId = productoCanal.IvaCompraId,
                ImpoConsumo = productoCanal.ImpoConsumo,
                MargenProducto = productoCanal.Utilidad1,
                MargenVenta = margenProducto,
                DescuentoProducto = 0,
                CantidadDpc = productoCanal.Cantidad1,
                CantidadEntrada = 0,
                CantidadSalida = productoCanal.Cantidad1,
                PrecioCosto = productoCanal.PrecioCosto,
                PrecioCostoPromedio = productoCanal.PrecioCostoPromedio,
                PrecioPublico = productoCanal.PrecioPublico1,
                PrecioPublicoReal = productoCanal.PrecioPublico1,
                PrecioVenta = precioVenta,
                NoRemision = string.Empty,
                NoApartado = string.Empty,
                CanalId = canalId,
                ListaId = 0,
                EventoId = 0,
                TipoLiquidacionId = 0
            };
        }

        private ProductoEspecial GetEventosProducto(int productoId, int sucursalId, short equipoId)
        {
            var fecha = DateTime.Now.Date;
            var hora = DateTime.Now.TimeOfDay;

            var p = (from x in UnitOfWorkGlobal.ProductoRepository.GetQuerable()
                     where
                         x.IdProducto == productoId
                     select new
                     {
                         x.IdProducto,
                         x.ImpoConsumo,
                         x.IvaVentaId,
                         x.IvaCompraId,
                         MargenProducto = x.Utilidad1,
                         CantidadSalida = x.Cantidad1,
                         x.PrecioCosto,
                         x.PrecioCostoPromedio,
                         PrecioPublico = x.PrecioPublico1,
                         PrecioPublicoReal = x.PrecioPublico1,
                         CantidadDpc = x.Cantidad1
                     }).FirstOrDefault();

            if (p == null) return null;

            //var pPrecios = (
            //     from pp in UnitOfWorkGlobal.ProductosPrecioRepository.GetQuerable()
            //     where
            //         pp.ProductoId == productoId
            //         && pp.SucursalId == sucursalId
            //     select new
            //     {
            //         pp.ProductoId,
            //         MargenProducto = pp.Utilidad1,
            //         CantidadSalida = pp.Cantidad1,
            //         PrecioCosto = pp.PrecioCostoNeto,
            //         pp.PrecioCostoPromedio,
            //         PrecioPublico = pp.PrecioPublico1,
            //         PrecioPublicoReal = pp.PrecioPublico1,
            //         CantidadDpc = pp.Cantidad1
            //     }).ToList();

            //if (pPrecios == null) return null;

            //var producto = (from x in p
            //                join xa in pPrecios on x.IdProducto equals xa.ProductoId
            //                select new
            //                {
            //                    x.ImpoConsumo,
            //                    x.IdProducto,
            //                    x.IvaCompraId,
            //                    x.IvaVentaId,
            //                    xa.MargenProducto,
            //                    xa.CantidadSalida,
            //                    xa.PrecioCosto,
            //                    xa.PrecioCostoPromedio,
            //                    xa.PrecioPublico,
            //                    xa.PrecioPublicoReal,
            //                    xa.CantidadDpc
            //                }).FirstOrDefault();

            var eventos = UnitOfWorkGlobal.EventoRepository.Get(x =>
                                                            x.FechaIni.Date <= fecha
                                                            && x.FechaFin.Date >= fecha
                                                            && (fecha.DayOfWeek == DayOfWeek.Monday ? x.Lun
                                                                : (fecha.DayOfWeek == DayOfWeek.Tuesday ? x.Mar
                                                                    : (fecha.DayOfWeek == DayOfWeek.Wednesday ? x.Mie
                                                                        : (fecha.DayOfWeek == DayOfWeek.Thursday ? x.Jue
                                                                            : (fecha.DayOfWeek == DayOfWeek.Friday ? x.Vie
                                                                                : (fecha.DayOfWeek == DayOfWeek.Saturday ? x.Sab
                                                                                    : x.Dom))))))
                                                        );

            foreach (var e in eventos)
            {
                e.HoraI = Convert.ToDateTime(e.HoraIni);
                e.HoraF = Convert.ToDateTime(e.HoraFin);
            }

            var activos = (from x in eventos
                           where
                                x.HoraI.TimeOfDay <= hora
                                && x.HoraF.TimeOfDay >= hora
                           select x).ToList();

            var eventProducts = UnitOfWorkGlobal.EventoDetalleRepository.Get(x => x.ProductoId == productoId);
            var ivaRepo = UnitOfWorkGlobal.IvaRepository.GetQuerable();

            var join = (from x in activos
                        join y in eventProducts on x.EventoId equals y.EventoId
                        select new ProductoEspecial
                        {
                            IvaVentaId = p.IvaVentaId,
                            IvaCompraId = p.IvaCompraId,
                            IvaCompra = ivaRepo.FirstOrDefault(z => z.IvaId == p.IvaCompraId).Prefijo,
                            IvaVenta = ivaRepo.FirstOrDefault(z => z.IvaId == p.IvaVentaId).Prefijo,
                            IvaCompraValor = ivaRepo.FirstOrDefault(z => z.IvaId == p.IvaCompraId).Valor,
                            IvaVentaValor = ivaRepo.FirstOrDefault(z => z.IvaId == p.IvaVentaId).Valor,
                            ImpoConsumo = p.ImpoConsumo,
                            MargenProducto = p.MargenProducto,
                            MargenLiquidacion = y.Descuento,
                            MargenVenta = y.DescuentoTotal,
                            DescuentoProducto = 0,
                            CantidadEntrada = 0,
                            CantidadSalida = p.CantidadSalida,
                            PrecioCosto = p.PrecioCosto,
                            PrecioCostoPromedio = p.PrecioCostoPromedio,
                            PrecioPublicoReal = p.PrecioPublicoReal,
                            PrecioPublico = p.PrecioPublico,
                            PrecioVenta = y.PrecioEvento,
                            CantidadDpc = p.CantidadDpc,
                            NoRemision = string.Empty,
                            NoApartado = string.Empty,
                            CanalId = 0,
                            ListaId = 0,
                            EventoId = x.EventoId,
                            TipoLiquidacionId = y.TipoLiquidacionId
                        }).FirstOrDefault();

            return join;
        }

        public async Task<ProductoEspecial> GetProductoEspecial(int productoId, int? clienteId, int sucursalId, short equipoId)
        {
            if (clienteId != null)
            {
                var validarListaCanal = CheckOpcionesDeVenta(App.LocalData.IdEquipo);

                if (validarListaCanal != null && validarListaCanal.VenderConLista)
                {
                    var productoLista = GetProductoListaEspecial(productoId, clienteId, sucursalId);
                    if (productoLista != null) return productoLista;
                }

                if (validarListaCanal != null && validarListaCanal.VenderConCanal)
                {
                    var productoCanal = GetProductoCanalEspecial(productoId, clienteId, sucursalId);
                    if (productoCanal != null) return productoCanal;
                }
            }

            var productoEvento = GetEventosProducto(productoId, sucursalId, equipoId);
            if (productoEvento != null) return productoEvento;

            var iva = UnitOfWorkGlobal.IvaRepository.GetQuerable();

            var p = (from x in UnitOfWorkGlobal.ProductoRepository.GetQuerable()
                     where
                         x.IdProducto == productoId
                     select new
                     {
                         x.IdProducto,
                         x.ImpoConsumo,
                         x.IvaVentaId,
                         x.IvaCompraId,
                         x.Utilidad1,
                         x.Cantidad1,
                         x.PrecioPublico1,
                         x.PrecioCosto,
                         x.PrecioCostoPromedio,
                         PrecioPublico = x.PrecioPublico1,
                         PrecioPublicoReal = x.PrecioPublico1,
                         CantidadDpc = x.Cantidad1
                     }).ToList();

            if (p == null) return null;

            //var pPrecios = (
            //     from pp in UnitOfWorkGlobal.ProductosPrecioRepository.GetQuerable()
            //     where
            //         pp.ProductoId == productoId
            //         && pp.SucursalId == sucursalId
            //     select new
            //     {
            //         pp.ProductoId,
            //         pp.Utilidad1,
            //         pp.Cantidad1,
            //         pp.PrecioPublico1,
            //         PrecioCosto = pp.PrecioCostoNeto,
            //         pp.PrecioCostoPromedio,
            //         PrecioPublico = pp.PrecioPublico1,
            //         PrecioPublicoReal = pp.PrecioPublico1,
            //         CantidadDpc = pp.Cantidad1
            //     }).ToList();

            //if (pPrecios == null) return null;

            var producto = (from x in p
                            select new ProductoEspecial
                            {
                                IvaVentaId = x.IvaVentaId,
                                IvaVentaValor = iva.FirstOrDefault(y => y.IvaId == x.IvaVentaId).Valor,
                                IvaVenta = iva.FirstOrDefault(y => y.IvaId == x.IvaVentaId).Prefijo,
                                IvaCompraId = x.IvaCompraId,
                                IvaCompraValor = iva.FirstOrDefault(y => y.IvaId == x.IvaCompraId).Valor,
                                IvaCompra = iva.FirstOrDefault(y => y.IvaId == x.IvaCompraId).Prefijo,
                                ImpoConsumo = x.ImpoConsumo,
                                MargenProducto = x.Utilidad1,
                                MargenVenta = x.Utilidad1,
                                DescuentoProducto = 0,
                                CantidadDpc = x.Cantidad1,
                                CantidadEntrada = 0,
                                CantidadSalida = x.Cantidad1,
                                PrecioCosto = x.PrecioCosto,
                                PrecioCostoPromedio = x.PrecioCostoPromedio,
                                PrecioPublicoReal = x.PrecioPublico1,
                                PrecioPublico = x.PrecioPublico1,
                                PrecioVenta = x.PrecioPublico1,
                                NoRemision = string.Empty,
                                NoApartado = string.Empty,
                                CanalId = 0,
                                ListaId = 0,
                                EventoId = 0
                            }).FirstOrDefault();

            return producto;
        }

        public async Task<string> GetCodigoAlterno(int productoId)
        {
            return await Task.Run(() => CodigoAlterno(productoId));
        }

        public string CodigoAlterno(int productoId)
        {
            return (from pa in UnitOfWorkGlobal.ProductoAlternoRepository.GetQuerable()
                    where pa.ProductoId == productoId
                    select pa.CodigoAlterno).FirstOrDefault();
        }

        public async Task<List<ProductoMovil>> GetProductoCodigoAlterno(string codigoAlterno)
        {
            return await Task.Run(() => ProductoCodigoAlterno(codigoAlterno));
        }

        public List<ProductoMovil> ProductoCodigoAlterno(string codigoAlterno)
        {
            var pCodigoAlterno = (from pa in UnitOfWorkGlobal.ProductoAlternoRepository.GetQuerable()
                                  where pa.CodigoAlterno == codigoAlterno
                                  select pa).FirstOrDefault();

            if (pCodigoAlterno == null) return new List<ProductoMovil>();

            var idProducto = pCodigoAlterno.ProductoAlternoId ?? pCodigoAlterno.ProductoId;

            var productoAlterno = (from p in UnitOfWorkGlobal.ProductoRepository.GetQuerable()
                                   where p.IdProducto == idProducto
                                   select new ProductoMovil
                                   {
                                       IdProducto = p.IdProducto,
                                       DescripcionLarga = p.DescripcionLarga,
                                       DescripcionCorta = p.DescripcionCorta,
                                       ProveedorId = p.ProveedorId,
                                       CasaComercialId = p.CasaComercialId,
                                       MarcaId = p.MarcaId,
                                       ImpoConsumo = p.ImpoConsumo,
                                       Existencias = p.Existencias,
                                       IvaVentaId = p.IvaVentaId,
                                       IvaCompraId = p.IvaCompraId,
                                       PrecioCosto = p.PrecioCosto,
                                       PrecioPublico1 = p.PrecioPublico1,
                                       PrecioPublico2 = p.PrecioPublico2,
                                       PrecioPublico3 = p.PrecioPublico3,
                                       PrecioPublico4 = p.PrecioPublico4,
                                       IdFamilia1 = p.IdFamilia1,
                                       IdFamilia2 = p.IdFamilia2,
                                       IdFamilia3 = p.IdFamilia3,
                                       IdFamilia4 = p.IdFamilia4,
                                       IdFamilia5 = p.IdFamilia5,
                                       Cantidad1 = p.Cantidad1,
                                       Cantidad2 = p.Cantidad2,
                                       Cantidad3 = p.Cantidad3,
                                       Cantidad4 = p.Cantidad4,
                                       Utilidad1 = p.Utilidad1,
                                       Utilidad2 = p.Utilidad2,
                                       Utilidad3 = p.Utilidad3,
                                       Utilidad4 = p.Utilidad4,
                                       EsCombo = p.EsCombo,
                                       Dc1 = p.Dc1,
                                       Dc2 = p.Dc2,
                                       Dc3 = p.Dc3,
                                       Dc4 = p.Dc4,
                                       Dc5 = p.Dc5,
                                       Df1 = p.Df1,
                                       Df2 = p.Df2,
                                       Df3 = p.Df3,
                                       Df4 = p.Df4,
                                       Df5 = p.Df5,
                                       Embalaje = p.Embalaje,
                                       EsProduccion = p.EsProduccion,
                                       NoManejaInventario = p.NoManejaInventario,
                                       EsAlterno = p.EsAlterno,
                                       EsConcesion = p.EsConcesion,
                                       EsServicio = p.EsServicio,
                                       TieneSerial = p.TieneSerial,
                                       TieneLote = p.TieneLote,
                                       ProductoWeb = p.ProductoWeb,
                                       Interno = p.Interno,
                                       EsAncheta = p.EsAncheta,
                                       VenderXPeso = p.VenderXPeso,
                                       PerteneceAsociacion = p.PerteneceAsociacion,
                                       EsBolsa = p.EsBolsa,
                                       VenderXFraccion = p.VenderXFraccion,
                                       EsObsequio = p.EsObsequio,
                                       PrecioCostoPromedio = p.PrecioCostoPromedio
                                   }).ToList();

            //var productosMovil = EntityConverterMovil.ListaProductosDbToProductosMovil(productoAlterno);
            return productoAlterno;
        }

        public async Task<List<ProductoMovil>> GetResultBusqueda(string busqueda, int criterio, int? clienteId = null)
        {
            return await Task.Run(() => GetBusqueda(busqueda, criterio, clienteId));
        }

        private List<ProductoMovil> GetBusqueda(string busqueda, int criterio, int? clienteId = null)
        {
            var productos = GetProductos(busqueda, criterio, App.LocalData.SucursalId);
            var l = new List<ProductoMovil>();
            var dpc = true;

            if (clienteId != null)
            {
                dpc = (from x in UnitOfWorkGlobal.ClienteRepository.GetQuerable()
                       where
                            x.ClienteId == clienteId
                       select x.AplicaDpc).FirstOrDefault();
            }

            if (productos.Any())
            {
                var pEspecial = GetEspecialProduct(productos, clienteId, App.LocalData.SucursalId, App.LocalData.IdEquipo);
                var index = 0;
                foreach (var i in productos)
                {
                    var pp = pEspecial.Where(x => x.ProductoId == i.IdProducto).Select(y => y).FirstOrDefault();
                    i.InformacionVenta = pp ?? GetDefaultEspecial(i.IdProducto);
                    l.Add(i);
                    l[index] = CheckDpc(i, dpc);
                    index++;
                }

                return productos;
            }

            var productoAlterno = ProductoCodigoAlterno(busqueda);

            if (productoAlterno.Any())
            {
                var pEspecial = GetEspecialProduct(productoAlterno, clienteId, App.LocalData.SucursalId, App.LocalData.IdEquipo);
                var index = 0;
                foreach (var i in productoAlterno)
                {
                    var pp = pEspecial.Where(x => x.ProductoId == i.IdProducto).Select(y => y).FirstOrDefault();
                    i.InformacionVenta = pp ?? GetDefaultEspecial(i.IdProducto);
                    l.Add(i);
                    l[index] = CheckDpc(i, dpc);
                    index++;
                }

                return l;
            }

            return new List<ProductoMovil>();
        }

        public async Task<List<SuggestedProducts>> GetSugeridos(int clienteId, short sucusalId)
        {
            //ignored
            return null;
        }

        public Task<List<ProductosSinExistencia>> GetProductosSinExistencia(List<ProductosSinExistencia> productos)
        {
            //ignored
            return null;
        }

        private List<ProductoEspecial> GetEspecialProduct(List<ProductoMovil> productos, int? clienteId, int sucursalId, short equipoId)
        {
            var listaIds = productos.Select(x => x.IdProducto).ToList();

            if (clienteId != null)
            {
                var validarListaCanal = CheckOpcionesDeVenta(App.LocalData.IdEquipo);

                if (validarListaCanal != null && validarListaCanal.VenderConLista)
                {
                    var productoLista = GetProductoListaEspecial(productos, clienteId, sucursalId);
                    if (productoLista != null) return productoLista;
                }

                if (validarListaCanal != null && validarListaCanal.VenderConCanal)
                {
                    var productoCanal = GetProductoCanalEspecial(productos, clienteId, sucursalId);
                    if (productoCanal != null) return productoCanal;
                }
            }

            var productoEvento = GetEventosProducto(productos, sucursalId, equipoId, clienteId);
            if (productoEvento != null && productoEvento.Any()) return productoEvento;

            var iva = UnitOfWorkGlobal.IvaRepository.Get();

            var p = (from x in UnitOfWorkGlobal.ProductoRepository.GetQuerable().Where(x => listaIds.Contains(x.IdProducto))
                     select new
                     {
                         x.IdProducto,
                         x.ImpoConsumo,
                         x.IvaVentaId,
                         x.IvaCompraId
                     }).ToList();

            if (p == null) return null;

            var pPrecios = (
                 from pp in UnitOfWorkGlobal.ProductosPrecioRepository.GetQuerable().Where(x => listaIds.Contains(x.ProductoId))
                 where
                     pp.SucursalId == sucursalId
                 select new
                 {
                     pp.ProductoId,
                     pp.Utilidad1,
                     pp.Cantidad1,
                     pp.PrecioPublico1,
                     PrecioCosto = pp.PrecioCostoNeto,
                     pp.PrecioCostoPromedio,
                     PrecioPublico = pp.PrecioPublico1,
                     PrecioPublicoReal = pp.PrecioPublico1,
                     CantidadDpc = pp.Cantidad1
                 }).ToList();

            if (pPrecios == null) return null;

            var producto = (from x in p
                            join xa in pPrecios on x.IdProducto equals xa.ProductoId
                            select new ProductoEspecial
                            {
                                IvaVentaId = x.IvaVentaId,
                                IvaVentaValor = iva.FirstOrDefault(y => y.IvaId == x.IvaVentaId).Valor,
                                IvaVenta = iva.FirstOrDefault(y => y.IvaId == x.IvaVentaId).Prefijo,
                                IvaCompraId = x.IvaCompraId,
                                IvaCompraValor = iva.FirstOrDefault(y => y.IvaId == x.IvaCompraId).Valor,
                                IvaCompra = iva.FirstOrDefault(y => y.IvaId == x.IvaCompraId).Prefijo,
                                ImpoConsumo = x.ImpoConsumo,
                                MargenProducto = xa.Utilidad1,
                                MargenVenta = xa.Utilidad1,
                                DescuentoProducto = 0,
                                CantidadDpc = xa.Cantidad1,
                                CantidadEntrada = 0,
                                CantidadSalida = xa.Cantidad1,
                                PrecioCosto = xa.PrecioCosto,
                                PrecioCostoPromedio = xa.PrecioCostoPromedio,
                                PrecioPublicoReal = xa.PrecioPublico1,
                                PrecioPublico = xa.PrecioPublico1,
                                PrecioVenta = xa.PrecioPublico1,
                                NoRemision = string.Empty,
                                NoApartado = string.Empty,
                                CanalId = 0,
                                ListaId = 0,
                                EventoId = 0
                            }).ToList();

            return producto;
        }

        private List<ProductoEspecial> GetProductoListaEspecial(List<ProductoMovil> productos, int? clienteId, int sucursalId)
        {
            var fecha = DateTime.Today;

            var pIds = productos.Select(x => x.IdProducto).ToList();

            var pPrecios = (
                 from pp in UnitOfWorkGlobal.ProductosPrecioRepository.GetQuerable().Where(x => pIds.Contains(x.ProductoId))
                 where
                     pp.SucursalId == sucursalId
                 select new
                 {
                     pp.ProductoId,
                     MargenProducto = pp.Utilidad1,
                     CantidadSalida = pp.Cantidad1,
                     PrecioCosto = pp.PrecioCostoNeto,
                     PrecioCostoPromedio = pp.PrecioCostoPromedio,
                     PrecioPublico = pp.PrecioPublico1,
                     PrecioPublicoReal = pp.PrecioPublico1,
                     MargenVenta = 0,
                     CantidadDpc = pp.Cantidad1
                 }).ToList();

            if (pPrecios == null) return null;

            var b = (from x in productos
                     join xa in pPrecios on x.IdProducto equals xa.ProductoId
                     select new
                     {
                         x.IvaCompraId,
                         x.IvaVentaId,
                         x.ImpoConsumo,
                         x.IdProducto,
                         xa.MargenProducto,
                         xa.CantidadSalida,
                         xa.PrecioCosto,
                         xa.PrecioCostoPromedio,
                         xa.PrecioPublico,
                         xa.PrecioPublicoReal,
                         xa.MargenVenta,
                         xa.CantidadDpc
                     }).ToList();

            var cliente = (from x in UnitOfWorkGlobal.ClienteRepository.GetQuerable()
                           where
                                x.ClienteId == clienteId
                           select new ClienteDb
                           {
                               ClienteId = x.ClienteId,
                               ListaId = x.ListaId,
                               FechaInicioLista = x.FechaInicioLista,
                               FechaFinLista = x.FechaFinLista
                           }).ToList();

            var lista = UnitOfWorkGlobal.ListaPreciosRepository.Get();
            var listaDetalle = UnitOfWorkGlobal.ListaPreciosDetalleRepository.Get(x => pIds.Contains(x.ProductoId));
            var ivas = UnitOfWorkGlobal.IvaRepository.Get();

            var a = (from ld in listaDetalle
                     join p in b on ld.ProductoId equals p.IdProducto
                     join l in lista on ld.ListaId equals l.ListaId
                     join c in cliente on l.ListaId equals c.ListaId
                     join iv in ivas on p.IvaVentaId equals iv.IvaId
                     join ic in ivas on p.IvaCompraId equals ic.IvaId
                     where
                        // Filtros
                        c.ClienteId == clienteId
                        && l.SucursalId == sucursalId
                        && c.FechaInicioLista <= fecha
                        && c.FechaFinLista >= fecha
                     select new ProductoEspecial
                     {
                         ProductoId = p.IdProducto,
                         IvaCompraId = p.IvaCompraId,
                         IvaCompraValor = ic.Valor,
                         IvaCompra = ic.Prefijo,
                         IvaVentaId = p.IvaVentaId,
                         IvaVentaValor = iv.Valor,
                         IvaVenta = iv.Prefijo,
                         DescuentoProducto = 0,
                         CantidadEntrada = 0,
                         PrecioVenta = ld.PrecioLista,
                         NoRemision = string.Empty,
                         NoApartado = string.Empty,
                         ListaId = ld.ListaId,
                         CanalId = 0,
                         EventoId = 0,
                         ImpoConsumo = p.ImpoConsumo,
                         MargenProducto = p.MargenProducto,
                         CantidadSalida = p.CantidadSalida,
                         PrecioCosto = p.PrecioCosto,
                         PrecioCostoPromedio = p.PrecioCostoPromedio,
                         PrecioPublico = p.PrecioPublico,
                         PrecioPublicoReal = p.PrecioPublicoReal,
                         MargenVenta = (100.0 - (100.0 * (p.PrecioCosto / ld.PrecioLista))),
                         CantidadDpc = p.CantidadDpc,
                         TipoLiquidacionId = 0
                     }).ToList();

            return a;
        }

        private List<ProductoEspecial> GetProductoCanalEspecial(List<ProductoMovil> productos, int? clienteId, int sucursalId)
        {
            var fecha = DateTime.Now;
            var cliente = UnitOfWorkGlobal.ClienteRepository.Get(x => x.ClienteId == clienteId);

            if (!cliente.Any()) return new List<ProductoEspecial>();

            var canal = UnitOfWorkGlobal.CanalPreciosRepository.GetFirst(x => x.CanalId == cliente[0].CanalId);

            if (canal == null) return new List<ProductoEspecial>();

            var eCanal = UnitOfWorkGlobal.ExcluirCanalRepository.Get(x => x.CanalId == cliente[0].CanalId);

            var pIds = productos.Select(x => x.IdProducto).ToList();

            var excluidos = (from x in UnitOfWorkGlobal.ProductoRepository.GetQuerable().Where(xa => pIds.Contains(xa.IdProducto)).ToList()
                             join dep in eCanal.Where(y => y.CategoriaCanal == CategoriaCanal.Departamento).ToList()
                                    on new { k = (int)x.IdFamilia1 } equals new { k = dep.CategoriaId } into ljdep
                             from dep in ljdep.DefaultIfEmpty()
                             join sec in eCanal.Where(y => y.CategoriaCanal == CategoriaCanal.Seccion).ToList()
                                    on new { k = (int?)x.IdFamilia2 ?? 0 } equals new { k = sec.CategoriaId } into ljsec
                             from sec in ljsec.DefaultIfEmpty()
                             join fam in eCanal.Where(y => y.CategoriaCanal == CategoriaCanal.Familia).ToList()
                                    on new { k = (int?)x.IdFamilia3 ?? 0 } equals new { k = fam.CategoriaId } into ljfam
                             from fam in ljfam.DefaultIfEmpty()
                             join subf in eCanal.Where(y => y.CategoriaCanal == CategoriaCanal.SubFamilia).ToList()
                                    on new { k = (int?)x.IdFamilia4 ?? 0 } equals new { k = subf.CategoriaId } into ljsubf
                             from subf in ljsubf.DefaultIfEmpty()
                             join p in eCanal.Where(y => y.CategoriaCanal == CategoriaCanal.Producto).ToList()
                                    on new { k = x.IdProducto } equals new { k = p.CategoriaId } into ljp
                             from p in ljp.DefaultIfEmpty()
                             join cc in eCanal.Where(y => y.CategoriaCanal == CategoriaCanal.CasaComercial).ToList()
                                    on new { k = (int?)x.CasaComercialId ?? 0 } equals new { k = cc.CategoriaId } into ljcc
                             from cc in ljcc.DefaultIfEmpty()
                             where
                                    x.IdFamilia1 == dep?.CategoriaId
                                    || (x.IdFamilia2 ?? 0) == sec?.CategoriaId
                                    || (x.IdFamilia3 ?? 0) == fam?.CategoriaId
                                    || (x.IdFamilia4 ?? 0) == subf?.CategoriaId
                                    || x.IdProducto == p?.CategoriaId
                                    || (x.CasaComercialId ?? 0) == cc?.CategoriaId
                             group x by new
                             {
                                 x.IdProducto,
                                 x.DescripcionLarga
                             } into g
                             select g.Key.IdProducto).ToList();

            var ivas = UnitOfWorkGlobal.IvaRepository.Get();
            var noCifras = UnitOfWorkGlobal.ParametrosSucursalRepository.GetFirst(x => x.SucursalId == sucursalId)?.MultiploPrecio1 ?? 0;

            var result = (
                    from p in productos
                    join pe in excluidos on p.IdProducto equals pe into ljpe
                    from pe in ljpe.DefaultIfEmpty()
                    let re = pe == 0 ? CalcPrecioCanal(canal, p, (short)sucursalId, ivas) : new Tuple<double, double>(p.PrecioPublico1, p.Utilidad1)
                    join iv in ivas on p.IvaVentaId equals iv.IvaId
                    join ic in ivas on p.IvaCompraId equals ic.IvaId
                    select new ProductoEspecial
                    {
                        ProductoId = p.IdProducto,
                        IvaVentaId = (byte)p.IvaVentaId,
                        IvaCompraId = (byte)p.IvaCompraId,
                        IvaVentaValor = iv.Valor,
                        IvaVenta = iv.Prefijo,
                        IvaCompraValor = ic.Valor,
                        IvaCompra = ic.Prefijo,
                        ImpoConsumo = p.ImpoConsumo,
                        MargenProducto = p.Utilidad1,
                        MargenVenta = re.Item2,
                        DescuentoProducto = 0,
                        CantidadDpc = p.Cantidad1,
                        CantidadEntrada = 0,
                        CantidadSalida = p.Cantidad1,
                        PrecioCosto = p.PrecioCosto,
                        PrecioCostoPromedio = p.PrecioCostoPromedio,
                        PrecioPublico = p.PrecioPublico1,
                        PrecioPublicoReal = p.PrecioPublico1,
                        PrecioVenta = pe == 0 ? (canal.Redondeo
                            ? CalcRedondeoCanal(re.Item1, noCifras) : re.Item1)
                            : p.PrecioPublico1,
                        NoRemision = string.Empty,
                        NoApartado = string.Empty,
                        CanalId = canal.CanalId,
                        ListaId = 0,
                        EventoId = 0
                    }).ToList();

            return result;
        }

        private Tuple<double, double> CalcPrecioCanal(CanalDb canalProductos, ProductoMovil producto, short sucursalId, List<IvaDb> ivas)
        {
            var pInfo = (from pp in UnitOfWorkGlobal.ProductosPrecioRepository.GetQuerable()
                         where
                            pp.ProductoId == producto.IdProducto
                            && pp.SucursalId == sucursalId
                         select new
                         {
                             PrecioCosto = pp.PrecioCostoNeto,
                             pp.PrecioCostoPromedio,
                             pp.Cantidad1
                         }).FirstOrDefault();

            var margen = producto.Utilidad1;
            var precioVenta = producto.PrecioPublico1;

            switch (canalProductos.Tipo)
            {
                case TipoCanal.PuntosAlMargen:
                    margen = margen + canalProductos.Valor;
                    precioVenta = precioVenta * (1 + (margen / 100));
                    break;

                case TipoCanal.AplicarPorcentajeConIvaPrecioventa:
                    precioVenta = precioVenta * (1 + (canalProductos.Valor / 100));
                    margen = precioVenta != 0 ? (100.0 - (100.0 * producto.PrecioCosto) / precioVenta) : 0;
                    break;

                case TipoCanal.AplicarPorcentajeSinIvaPrecioventa:
                    var valorIva = ivas.FirstOrDefault(x => x.IvaId == producto.IvaVentaId)?.Valor;
                    var baseIva = precioVenta * (double)(1 / (1 + (valorIva / 100.0)));
                    var porcentaje = (1 + (canalProductos.Valor / 100));
                    var porcentajeIva = (1 + ((byte)valorIva / 100));
                    precioVenta = (baseIva * porcentaje) * porcentajeIva;
                    var dd = precioVenta != 0 ? (100.0 * producto.PrecioCosto / precioVenta) : 0;
                    margen = 100.0 - dd;
                    break;

                case TipoCanal.CostoPromedio:
                    var precioCostoPromedio = pInfo.PrecioCostoPromedio *
                                              (1 + (canalProductos.Valor / 100));
                    precioVenta = precioCostoPromedio * (1 + (margen / 100));
                    break;

                case TipoCanal.AplicarMargen:
                    margen = canalProductos.Valor;
                    precioVenta = precioVenta * (1 + (margen / 100));
                    break;

                case TipoCanal.UltimoCosto:
                    var precioCosto = producto.PrecioCosto * (1 + (canalProductos.Valor / 100));
                    precioVenta = precioCosto * (1 + (margen / 100));
                    break;

                case TipoCanal.VenderAlCosto:
                    margen = 0;
                    precioVenta = producto.PrecioCosto;
                    break;

                case TipoCanal.VenderSinIva:
                    var vIva = ivas.FirstOrDefault(x => x.IvaId == producto.IvaVentaId)?.Valor ?? 0;
                    precioVenta = precioVenta * (1 / (1 + (vIva / 100.0)));
                    var ee = precioVenta != 0 ? (100.0 * producto.PrecioCosto / precioVenta) : 0;
                    margen = (100.0 - ee);
                    break;
            }

            return new Tuple<double, double>(precioVenta, margen);
        }

        public double CalcRedondeoCanal(double valor, int noCifras)
        {
            if (noCifras == 1 || noCifras == 0) return valor;

            var min = Math.Pow(noCifras, 1);
            var valorRedondeo = (double)(Convert.ToInt32(Math.Round((Convert.ToDouble(valor) / min), 0) * min));
            //
            return valorRedondeo;
        }

        private List<ProductoEspecial> GetEventosProducto(List<ProductoMovil> productos, int sucursalId, short equipoId, int? clienteId)
        {
            var noParticipaEventos = false;

            if (clienteId != null)
            {
                noParticipaEventos = (from x in UnitOfWorkGlobal.ClienteRepository.GetQuerable()
                                      where
                                          x.ClienteId == clienteId
                                      select x.NoParticipaEvento).FirstOrDefault();

                if (noParticipaEventos) return new List<ProductoEspecial>();
            }

            var fecha = DateTime.Now.Date;
            var hora = DateTime.Now.TimeOfDay;

            var pIds = productos.Select(x => x.IdProducto).ToList();

            //var pPrecios = (
            //     from pp in UnitOfWorkGlobal.ProductosPrecioRepository.GetQuerable().Where(x => pIds.Contains(x.ProductoId))
            //     where
            //         pp.SucursalId == sucursalId
            //     select new
            //     {
            //         pp.ProductoId,
            //         MargenProducto = pp.Utilidad1,
            //         CantidadSalida = pp.Cantidad1,
            //         PrecioCosto = pp.PrecioCostoNeto,
            //         pp.PrecioCostoPromedio,
            //         PrecioPublico = pp.PrecioPublico1,
            //         PrecioPublicoReal = pp.PrecioPublico1,
            //         CantidadDpc = pp.Cantidad1
            //     }).ToList();

            //if (pPrecios == null) return null;

            //var producto = (from x in productos
            //                join xa in pPrecios on x.IdProducto equals xa.ProductoId
            //                select new
            //                {
            //                    x.ImpoConsumo,
            //                    x.IdProducto,
            //                    x.IvaCompraId,
            //                    x.IvaVentaId,
            //                    xa.MargenProducto,
            //                    xa.CantidadSalida,
            //                    xa.PrecioCosto,
            //                    xa.PrecioCostoPromedio,
            //                    xa.PrecioPublico,
            //                    xa.PrecioPublicoReal,
            //                    xa.CantidadDpc
            //                }).FirstOrDefault();

            var eventos = UnitOfWorkGlobal.EventoRepository.Get(x =>
                                                            x.FechaIni.Date <= fecha
                                                            && x.FechaFin.Date >= fecha
                                                            && (fecha.DayOfWeek == DayOfWeek.Monday ? x.Lun
                                                                : (fecha.DayOfWeek == DayOfWeek.Tuesday ? x.Mar
                                                                    : (fecha.DayOfWeek == DayOfWeek.Wednesday ? x.Mie
                                                                        : (fecha.DayOfWeek == DayOfWeek.Thursday ? x.Jue
                                                                            : (fecha.DayOfWeek == DayOfWeek.Friday ? x.Vie
                                                                                : (fecha.DayOfWeek == DayOfWeek.Saturday ? x.Sab
                                                                                    : x.Dom))))))
                                                        );

            var activos = eventos.Select(x => new EventoDb
            {
                EventoId = x.EventoId,
                Descripcion = x.Descripcion,
                FechaIni = x.FechaIni,
                HoraIni = x.HoraIni,
                HoraI = Convert.ToDateTime(x.HoraIni),
                FechaFin = x.FechaIni,
                HoraFin = x.HoraIni,
                HoraF = Convert.ToDateTime(x.HoraFin),
            }).ToList();

            var eventProducts = UnitOfWorkGlobal.EventoDetalleRepository.Get(x => pIds.Contains(x.ProductoId));
            var ivaRepo = UnitOfWorkGlobal.IvaRepository.GetQuerable();

            var join = (from x in activos
                        join y in eventProducts on x.EventoId equals y.EventoId
                        join p in productos on y.ProductoId equals p.IdProducto
                        select new ProductoEspecial
                        {
                            ProductoId = p.IdProducto,
                            IvaVentaId = p.IvaVentaId,
                            IvaCompraId = p.IvaCompraId,
                            IvaCompra = ivaRepo.FirstOrDefault(z => z.IvaId == p.IvaCompraId).Prefijo,
                            IvaVenta = ivaRepo.FirstOrDefault(z => z.IvaId == p.IvaVentaId).Prefijo,
                            IvaCompraValor = ivaRepo.FirstOrDefault(z => z.IvaId == p.IvaCompraId).Valor,
                            IvaVentaValor = ivaRepo.FirstOrDefault(z => z.IvaId == p.IvaVentaId).Valor,
                            ImpoConsumo = p.ImpoConsumo,
                            MargenProducto = p.Utilidad1,
                            MargenLiquidacion = y.Descuento,
                            MargenVenta = y.DescuentoTotal,
                            DescuentoProducto = 0,
                            CantidadEntrada = 0,
                            CantidadSalida = p.Cantidad1,
                            PrecioCosto = p.PrecioCosto,
                            PrecioCostoPromedio = p.PrecioCostoPromedio,
                            PrecioPublicoReal = p.PrecioPublico1,
                            PrecioPublico = p.PrecioPublico1,
                            PrecioVenta = y.PrecioEvento,
                            CantidadDpc = p.Cantidad1,
                            NoRemision = string.Empty,
                            NoApartado = string.Empty,
                            CanalId = 0,
                            ListaId = 0,
                            EventoId = x.EventoId,
                            TipoLiquidacionId = y.TipoLiquidacionId
                        }).ToList();

            return join;
        }

        private ProductoEspecial GetDefaultEspecial(int pId)
        {
            var iva = UnitOfWorkGlobal.IvaRepository.Get();

            return (from p in UnitOfWorkGlobal.ProductoRepository.GetQuerable()
                    where
                        p.IdProducto == pId
                    select new ProductoEspecial
                    {
                        ProductoId = p.IdProducto,
                        IvaVentaId = p.IvaVentaId,
                        IvaVentaValor = iva.FirstOrDefault(x => x.IvaId == p.IvaVentaId).Valor,
                        IvaVenta = iva.FirstOrDefault(x => x.IvaId == p.IvaVentaId).Prefijo,
                        IvaCompraId = p.IvaCompraId,
                        IvaCompraValor = iva.FirstOrDefault(x => x.IvaId == p.IvaCompraId).Valor,
                        IvaCompra = iva.FirstOrDefault(x => x.IvaId == p.IvaCompraId).Prefijo,
                        ImpoConsumo = p.ImpoConsumo,
                        MargenProducto = p.Utilidad1,
                        MargenVenta = p.Utilidad1,
                        DescuentoProducto = 0,
                        CantidadDpc = p.Cantidad1,
                        CantidadEntrada = 0,
                        CantidadSalida = p.Cantidad1,
                        PrecioCosto = p.PrecioCosto,
                        PrecioCostoPromedio = p.PrecioCostoPromedio,
                        PrecioPublicoReal = p.PrecioPublico1,
                        PrecioPublico = p.PrecioPublico1,
                        PrecioVenta = p.PrecioPublico1,
                        NoRemision = string.Empty,
                        NoApartado = string.Empty,
                        CanalId = 0,
                        ListaId = 0,
                        EventoId = 0
                    }).FirstOrDefault();
        }

        private ProductoMovil CheckDpc(ProductoMovil p, bool dpc)
        {
            if (p.EsCombo) return p;

            if (!dpc)
            {
                p.PrecioPublico1 = p.InformacionVenta.PrecioVenta;
                p.PrecioPublico2 = p.InformacionVenta.PrecioVenta;
                p.PrecioPublico3 = p.InformacionVenta.PrecioVenta;
                p.PrecioPublico4 = p.InformacionVenta.PrecioVenta;
            }

            if (p.InformacionVenta.CanalId != 0
                || p.InformacionVenta.ListaId != 0
                || p.InformacionVenta.EventoId != 0)
            {
                p.PrecioPublico1 = p.InformacionVenta.PrecioVenta;
                p.PrecioPublico2 = p.InformacionVenta.PrecioVenta;
                p.PrecioPublico3 = p.InformacionVenta.PrecioVenta;
                p.PrecioPublico4 = p.InformacionVenta.PrecioVenta;
            }

            return p;
        }
        private ParametrizarDb CheckOpcionesDeVenta(short equipoId)
        {
            return UnitOfWorkGlobal.ParametrizarRepository.GetFirst(x => x.IdEquipo == equipoId);
        }

    }
}
