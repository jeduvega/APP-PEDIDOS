using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Transactions;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.Tools;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class PedidoWebService : Herramientas<SalidasDeMercancia>
    {
        #region Constructor

        public PedidoWebService(BDPlusEntities db) : base(db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos

        public void NuevoPedido(PedidoMovil pedido)
        {
            var pedidoWeb = EntityConverter.EntidadSalidaMercancia(pedido);
            var detalleWeb = EntityConverter.EntidadPedidoDetalleServidor(pedido, pedido.PedidoDetalle);
            pedidoWeb.SalidasDeMercanciaDetalles = detalleWeb;

            _db.SalidasDeMercancias.Add(pedidoWeb);

            if (pedido.Visitado != null)
            {
                var visitadoServidor = EntityConverter.EntidadClientesVisitados(pedido.Visitado, GetIdConsecutivoVisitado());
                _db.ClientesVisitados.Add(visitadoServidor);
            }

            var movimientoXProcesar = EntityConverter.EntidadMovimiento(pedido, GetConsecutivoMovimiento());
            _db.MovimientosxProcesars.Add(movimientoXProcesar);

            _db.SaveChanges();
        }

        public List<PedidoMovil> GetPedidosActuales(int vendedorId, DateTime date)
        {
            var appDate = date.Date;

            var a = (from p in _db.SalidasDeMercancias
                     where p.TipoDocumento == "PE"
                           && p.VendedorId == vendedorId
                           && DbFunctions.TruncateTime(p.FechaDeSalida) == appDate
                     select new PedidoMovil
                     {
                         PedidoId = p.NoDocumento,
                         IdCliente = p.ClienteId ?? 0,
                         Consecutivo = p.Consecutivo,
                         RutaId = p.RutaPedidoId ?? 0,
                         MotivoId = p.MotivoId ?? 0,
                         Procesada = true,
                         NombreCliente = p.Cliente.Persona.NombreCompleto,
                         Observacion = p.Observacion,
                         FechaPedido = p.FechaDeSalida,
                         TotalPedido = p.TotalSalida,
                         BodegaId = p.BodegaId,
                         CentroDeCostoId = p.CentroDeCostoId,
                         EmpresaId = p.EmpresaId,
                         IdEquipo = p.EquipoId,
                         TotalIva = p.TotalIva,
                         TotalUtilidad = p.TotalUtilidad,
                         UsuarioId = p.UsuarioId,
                         VendedorId = p.VendedorId ?? 0
                     }).OrderByDescending(z => z.FechaPedido).ToList();

            return a;
        }

        public List<PedidoDetalleMovil> GetDetallesPedido(string pedidoId)
        {
            var detalles = (from x in _db.SalidasDeMercanciaDetalles
                            where
                                x.NoDocumento == pedidoId
                            select new PedidoDetalleMovil
                            {
                                PedidoId = x.NoDocumento,
                                PedidoDetalleId = x.Id,
                                Descripcion = x.DescripcionLarga,
                                Cantidad = x.CantidadSalida,
                                IdProducto = x.ProductoId,
                                Precio = x.PrecioPublico,
                                Total = x.Total,
                                EsCombo = x.EsConjunto,
                                VendedorId = x.VendedorId ?? 0,
                                EquipoId = x.EquipoId,
                                UsuarioId = x.UsuarioId,
                                CanalId = x.CanalId ?? 0,
                                ListaId = x.ListaId ?? 0,
                                EventoId = x.EventoId ?? 0,
                                PrecioCosto = x.PrecioCosto,
                                PrecioVenta = x.PrecioVenta,
                                ImpoConsumo = x.ImpoConsumo,
                                AplicaPuntos = x.AplicaPuntos,
                                CodigoAlterno = x.CodigoAlterno,
                                CantidadDpc = x.CantidadDpc,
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
                                DescripcionCorta = x.DescripcionCorta,
                                DescuentoProducto = x.DescuentoProducto,
                                MargenLiquidacion = x.MargenLiquidacion,
                                MargenVenta = x.MargenVenta,
                                MargenProducto = x.MargenProducto,
                                PrecioCostoPromedio = x.PrecioCostoPromedio,
                                PrecioPublicoReal = x.PrecioPublicoReal,
                                PrefijoIvaCompra = x.PrefijoIvaCompra,
                                PrefijoIvaVenta = x.PrefijoIvaVenta,
                                ValorIvaCompra = x.ValorIvaCompra,
                                ValorIvaVenta = x.ValorIvaVenta
                            }).ToList();

            return detalles;
        }

        public List<PedidoMovil> GetPedido(int vendedorId, int rutaId, int clienteId)
        {
            var fechaActual = DateTime.Now.Date;

            return (from p in _db.SalidasDeMercancias
                    where p.VendedorId == vendedorId
                          && p.TipoDocumento == "PE"
                          && p.RutaPedidoId == rutaId
                          && p.ClienteId == clienteId
                          && DbFunctions.TruncateTime(p.FechaDeSalida) == fechaActual
                    select new PedidoMovil
                    {
                        PedidoId = p.NoDocumento,
                        IdCliente = p.ClienteId ?? 0,
                        Consecutivo = p.Consecutivo,
                        RutaId = p.RutaPedidoId ?? 0,
                        MotivoId = p.MotivoId ?? 0,
                        Procesada = true,
                        NombreCliente = p.Cliente.Persona.NombreCompleto,
                        Observacion = p.Observacion,
                        FechaPedido = p.FechaDeSistema,
                        TotalPedido = p.TotalSalida,
                        BodegaId = p.BodegaId,
                        CentroDeCostoId = p.CentroDeCostoId,
                        EmpresaId = p.EmpresaId,
                        IdEquipo = p.EquipoId,
                        TotalIva = p.TotalIva,
                        TotalUtilidad = p.TotalUtilidad,
                        UsuarioId = p.UsuarioId,
                        VendedorId = p.VendedorId ?? 0
                    }).Distinct().Take(10).OrderByDescending(z => z.Consecutivo).ToList();
        }

        public List<PedidoMovil> GetHistoricoVendedor(int vendedorId, int criterio)
        {
            var fechaActual = DateTime.Now.Date;

            var consulta = (from p in _db.SalidasDeMercancias
                            join pd in _db.SalidasDeMercanciaDetalles on p.NoDocumento equals pd.NoDocumento
                            where p.VendedorId == vendedorId
                                    && p.TipoDocumento == "PE"
                                    && DbFunctions.TruncateTime(p.FechaDeSalida) <= fechaActual
                                  && (criterio == 0 || p.Consecutivo < criterio)
                            group new { p, pd } by new
                            {
                                p.NoDocumento,
                                p.Consecutivo,
                                p.ClienteId,
                                p.Cliente.Persona.NombreCompleto,
                                p.RutaPedidoId,
                                p.MotivoId,
                                p.VendedorId,
                                p.Procesada,
                                p.Observacion,
                                p.FechaDeSalida,
                                p.TotalSalida,
                                p.BodegaId,
                                p.CentroDeCostoId,
                                p.EmpresaId,
                                p.EquipoId,
                                p.TotalIva,
                                p.TotalUtilidad,
                                p.UsuarioId,
                            } into g
                            select new PedidoMovil
                            {
                                PedidoId = g.Key.NoDocumento,
                                Consecutivo = g.Key.Consecutivo,
                                IdCliente = g.Key.ClienteId ?? 0,
                                NombreCliente = g.Key.NombreCompleto,
                                RutaId = g.Key.RutaPedidoId ?? 0,
                                MotivoId = g.Key.MotivoId ?? 0,
                                VendedorId = g.Key.VendedorId ?? 0,
                                Procesada = g.Key.Procesada,
                                Observacion = g.Key.Observacion,
                                FechaPedido = g.Key.FechaDeSalida,
                                TotalPedido = g.Key.TotalSalida,
                                BodegaId = g.Key.BodegaId,
                                CentroDeCostoId = g.Key.CentroDeCostoId,
                                EmpresaId = g.Key.EmpresaId,
                                IdEquipo = g.Key.EquipoId,
                                TotalIva = g.Key.TotalIva,
                                TotalUtilidad = g.Key.TotalUtilidad,
                                UsuarioId = g.Key.UsuarioId,
                                PedidoDetalle = g.Select(c => new PedidoDetalleMovil
                                {
                                    PedidoId = c.pd.NoDocumento,
                                    PedidoDetalleId = c.pd.Id,
                                    Descripcion = c.pd.DescripcionLarga,
                                    Cantidad = c.pd.CantidadSalida,
                                    IdProducto = c.pd.ProductoId,
                                    Precio = c.pd.PrecioPublico,
                                    Total = c.pd.Total,
                                    EsCombo = c.pd.EsConjunto,
                                    VendedorId = c.pd.VendedorId ?? 0,
                                    EquipoId = (short)c.pd.EquipoId,
                                    UsuarioId = c.pd.UsuarioId,
                                    CanalId = c.pd.CanalId ?? 0,
                                    ListaId = c.pd.ListaId ?? 0,
                                    EventoId = c.pd.EventoId ?? 0,
                                    PrecioCosto = c.pd.PrecioCosto,
                                    PrecioVenta = c.pd.PrecioVenta,
                                    ImpoConsumo = c.pd.ImpoConsumo,
                                    AplicaPuntos = c.pd.AplicaPuntos,
                                    CodigoAlterno = c.pd.CodigoAlterno,
                                    CantidadDpc = c.pd.CantidadDpc,
                                    Dc1 = c.pd.Dc1,
                                    Dc2 = c.pd.Dc2,
                                    Dc3 = c.pd.Dc3,
                                    Dc4 = c.pd.Dc4,
                                    Dc5 = c.pd.Dc5,
                                    Df1 = c.pd.Df1,
                                    Df2 = c.pd.Df2,
                                    Df3 = c.pd.Df3,
                                    Df4 = c.pd.Df4,
                                    Df5 = c.pd.Df5,
                                    DescripcionCorta = c.pd.DescripcionCorta,
                                    DescuentoProducto = c.pd.DescuentoProducto,
                                    MargenLiquidacion = c.pd.MargenLiquidacion,
                                    MargenVenta = c.pd.MargenVenta,
                                    MargenProducto = c.pd.MargenProducto,
                                    PrecioCostoPromedio = c.pd.PrecioCostoPromedio,
                                    PrecioPublicoReal = c.pd.PrecioPublicoReal,
                                    PrefijoIvaCompra = c.pd.PrefijoIvaCompra,
                                    PrefijoIvaVenta = c.pd.PrefijoIvaVenta,
                                    ValorIvaCompra = c.pd.ValorIvaCompra,
                                    ValorIvaVenta = c.pd.ValorIvaVenta
                                }).ToList()
                            }).Take(10).OrderByDescending(x => x.Consecutivo).ToList();

            return consulta;
        }

        //Obtiene el siguiente consecutivo para los registros nuevos
        public int GetIdConsecutivo(short equipodId)
        {
            var consecutivo = Consecutivo(x => x.Consecutivo, y => y.TipoDocumento == "PE" && y.EquipoId == equipodId);
            return consecutivo;
        }

        //Obtiene el siguiente consecutivo para los registros nuevos
        public int GetIdConsecutivoVisitado()
        {
            var dbContext = new Herramientas<ClientesVisitado>(_db);
            var consecutivo = dbContext.Consecutivo(x => x.ClienteVisitadoId);
            return consecutivo;
        }

        public long GetConsecutivoMovimiento()
        {
            var dbContext = new Herramientas<MovimientosxProcesar>(_db);
            var consecutivo = dbContext.Consecutivo(x => x.Id);
            return consecutivo;
        }

        public int GetConsecutivoClientesNuevo()
        {
            var result = (from cn in _db.ClientesNuevos
                          select cn);

            var consecutivo = result.Any() ? (result.Max(x => x.Id) + 1) : 1;
            return consecutivo;
        }

        private string FormatearIdPedido(short idEquipo, int idPedido)
        {
            var sufijo = "PE";
            var formatoEquipo = $"{idEquipo:000}";
            var formatoPedido = $"{idPedido:00000000}";

            var formato = sufijo + formatoEquipo + formatoPedido;
            return formato;
        }

        public List<PedidoMovil> FiltrarPedidosVendedor(int vendedorId, DateTime fechaInicial, DateTime fechaFin, int clienteId, short rutaId, int criterio)
        {
            var pedidosFiltrados = (from p in _db.SalidasDeMercancias
                                    join pd in _db.SalidasDeMercanciaDetalles on p.NoDocumento equals pd.NoDocumento
                                    where p.TipoDocumento == "PE"
                                          && p.VendedorId == vendedorId
                                          && DbFunctions.TruncateTime(p.FechaDeSalida) >= fechaInicial
                                          && DbFunctions.TruncateTime(p.FechaDeSalida) <= fechaFin
                                          && (clienteId == 0 || p.ClienteId == clienteId)
                                          && (rutaId == 0 || p.RutaPedidoId == rutaId)
                                          && (criterio == 0 || p.Consecutivo < criterio)
                                    group new { p, pd } by new
                                    {
                                        p.NoDocumento,
                                        p.Consecutivo,
                                        p.ClienteId,
                                        p.Cliente.Persona.NombreCompleto,
                                        p.RutaPedidoId,
                                        p.MotivoId,
                                        p.VendedorId,
                                        p.Procesada,
                                        p.Observacion,
                                        p.FechaDeSalida,
                                        p.TotalSalida,
                                        p.BodegaId,
                                        p.CentroDeCostoId,
                                        p.EmpresaId,
                                        p.EquipoId,
                                        p.TotalIva,
                                        p.TotalUtilidad,
                                        p.UsuarioId,
                                    } into g
                                    select new PedidoMovil
                                    {
                                        PedidoId = g.Key.NoDocumento,
                                        Consecutivo = g.Key.Consecutivo,
                                        IdCliente = g.Key.ClienteId ?? 0,
                                        NombreCliente = g.Key.NombreCompleto,
                                        RutaId = g.Key.RutaPedidoId ?? 0,
                                        MotivoId = g.Key.MotivoId ?? 0,
                                        VendedorId = g.Key.VendedorId ?? 0,
                                        Procesada = g.Key.Procesada,
                                        Observacion = g.Key.Observacion,
                                        FechaPedido = g.Key.FechaDeSalida,
                                        TotalPedido = g.Key.TotalSalida,
                                        BodegaId = g.Key.BodegaId,
                                        CentroDeCostoId = g.Key.CentroDeCostoId,
                                        EmpresaId = g.Key.EmpresaId,
                                        IdEquipo = g.Key.EquipoId,
                                        TotalIva = g.Key.TotalIva,
                                        TotalUtilidad = g.Key.TotalUtilidad,
                                        UsuarioId = g.Key.UsuarioId,
                                        PedidoDetalle = g.Select(c => new PedidoDetalleMovil
                                        {
                                            PedidoId = c.pd.NoDocumento,
                                            PedidoDetalleId = c.pd.Id,
                                            Descripcion = c.pd.DescripcionLarga,
                                            Cantidad = c.pd.CantidadSalida,
                                            IdProducto = c.pd.ProductoId,
                                            Precio = c.pd.PrecioPublico,
                                            Total = c.pd.Total,
                                            EsCombo = c.pd.EsConjunto,
                                            VendedorId = c.pd.VendedorId ?? 0,
                                            EquipoId = c.pd.EquipoId,
                                            UsuarioId = c.pd.UsuarioId,
                                            CanalId = c.pd.CanalId ?? 0,
                                            ListaId = c.pd.ListaId ?? 0,
                                            EventoId = c.pd.EventoId ?? 0,
                                            PrecioCosto = c.pd.PrecioCosto,
                                            PrecioVenta = c.pd.PrecioVenta,
                                            ImpoConsumo = c.pd.ImpoConsumo,
                                            AplicaPuntos = c.pd.AplicaPuntos,
                                            CodigoAlterno = c.pd.CodigoAlterno,
                                            CantidadDpc = c.pd.CantidadDpc,
                                            Dc1 = c.pd.Dc1,
                                            Dc2 = c.pd.Dc2,
                                            Dc3 = c.pd.Dc3,
                                            Dc4 = c.pd.Dc4,
                                            Dc5 = c.pd.Dc5,
                                            Df1 = c.pd.Df1,
                                            Df2 = c.pd.Df2,
                                            Df3 = c.pd.Df3,
                                            Df4 = c.pd.Df4,
                                            Df5 = c.pd.Df5,
                                            DescripcionCorta = c.pd.DescripcionCorta,
                                            DescuentoProducto = c.pd.DescuentoProducto,
                                            MargenLiquidacion = c.pd.MargenLiquidacion,
                                            MargenVenta = c.pd.MargenVenta,
                                            MargenProducto = c.pd.MargenProducto,
                                            PrecioCostoPromedio = c.pd.PrecioCostoPromedio,
                                            PrecioPublicoReal = c.pd.PrecioPublicoReal,
                                            PrefijoIvaCompra = c.pd.PrefijoIvaCompra,
                                            PrefijoIvaVenta = c.pd.PrefijoIvaVenta,
                                            ValorIvaCompra = c.pd.ValorIvaCompra,
                                            ValorIvaVenta = c.pd.ValorIvaVenta
                                        }).ToList()
                                    }).OrderByDescending(z => z.Consecutivo).ToList();

            return pedidosFiltrados;
        }

        public bool VerificarPedido(string pedidoId)
        {
            var pedido = (from x in _db.SalidasDeMercancias
                          where
                            x.NoDocumento == pedidoId
                          select x).FirstOrDefault();

            return pedido != null;
        }
        #endregion
    }
}