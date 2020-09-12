using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.Tools;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class FacturaWebService : Herramientas<SalidasDeMercancia>
    {
        #region Constructor

        public FacturaWebService(BDPlusEntities db) : base(db)
        {
            _db = db;
        }

        #endregion

        #region Variables

        private readonly BDPlusEntities _db;

        #endregion

        #region Metodos

        public void NuevaFactura(PedidoMovil f)
        {
            AgregarInsercionFactura(f);
            AgregarInsercionTipoDePagoFactura(f);
            AgregarInsercionMovimientoXProcesar(f);

            _db.SaveChanges();
        }

        public List<PedidoMovil> GetFacturasActuales(int vendedorId, DateTime date)
        {
            var appDate = date.Date;

            var a = (from p in _db.SalidasDeMercancias
                     where
                        p.TipoDocumento == "FV"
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
                     }).OrderByDescending(z => z.FechaPedido).ToList();

            return a;
        }

        public List<PedidoMovil> FiltrarFacturasVendedor(int vendedorId, DateTime fechaInicial, DateTime fechaFin, int clienteId, int criterio)
        {
            var tipoPagoRepo = _db.Tesorerias;

            var facturasFiltrados = (from p in _db.SalidasDeMercancias
                                    join pd in _db.SalidasDeMercanciaDetalles on p.NoDocumento equals pd.NoDocumento
                                    join tp in _db.Tesorerias on p.NoDocumento equals tp.NoDocumento
                                    where p.TipoDocumento == "FV"
                                          && p.VendedorId == vendedorId
                                          && DbFunctions.TruncateTime(p.FechaDeSalida) >= fechaInicial
                                          && DbFunctions.TruncateTime(p.FechaDeSalida) <= fechaFin
                                          && (clienteId == 0 || p.ClienteId == clienteId)
                                          && (criterio == 0 || p.Consecutivo < criterio)
                                    group new { p, pd, tp } by new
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
                                        p.TotalCancelo,
                                        p.TotalCredito,
                                        p.TotalPuntos,
                                        p.Resolucion
                                    } into g
                                    select new PedidoMovil
                                    {
                                        PedidoId = g.Key.NoDocumento,
                                        Consecutivo = g.Key.Consecutivo,
                                        IdCliente = g.Key.ClienteId ?? 0,
                                        NombreCliente = g.Key.NombreCompleto,
                                        RutaId = 0,
                                        MotivoId = g.Key.MotivoId ?? 0,
                                        VendedorId = g.Key.VendedorId ?? 0,
                                        Procesada = g.Key.Procesada,
                                        Observacion = g.Key.Observacion,
                                        FechaPedido = g.Key.FechaDeSalida,
                                        TotalPedido = g.Key.TotalSalida,
                                        TotalCancelado = g.Key.TotalCancelo,
                                        TotalCredito = g.Key.TotalCredito,
                                        TotalPuntos = g.Key.TotalPuntos,
                                        BodegaId = g.Key.BodegaId,
                                        CentroDeCostoId = g.Key.CentroDeCostoId,
                                        EmpresaId = g.Key.EmpresaId,
                                        IdEquipo = g.Key.EquipoId,
                                        TotalIva = g.Key.TotalIva,
                                        TotalUtilidad = g.Key.TotalUtilidad,
                                        UsuarioId = g.Key.UsuarioId,
                                        Resolucion = g.Key.Resolucion,
                                        TiposDePago = tipoPagoRepo.Where(y => y.NoDocumento == g.Key.NoDocumento)
                                                                    .Select(t => new FacturaTipoPago
                                                                    {
                                                                        FacturaId = t.NoDocumento,
                                                                        TipoPagoId = t.TipoDePago,
                                                                        Valor = t.Valor
                                                                    }).ToList(),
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

            return facturasFiltrados;
        }

        public List<PedidoMovil> GetHistoricoVendedor(int vendedorId, short equipoId, int criterio)
        {
            var fechaActual = DateTime.Now.Date;

            var consulta = (from p in _db.SalidasDeMercancias
                            join pd in _db.SalidasDeMercanciaDetalles on p.NoDocumento equals pd.NoDocumento
                            where
                                p.VendedorId == vendedorId
                                && p.EquipoId == equipoId
                                && p.TipoDocumento == "FV"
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
                            }).Take(10).OrderByDescending(x => x.Consecutivo).ToList();

            return consulta;
        }


        public int GetIdConsecutivo(short equipodId)
        {
            var consecutivo = Consecutivo(x => x.Consecutivo, y => y.TipoDocumento == "FV" && y.EquipoId == equipodId);
            return consecutivo;
        }

        public long GetConsecutivoMovimiento()
        {
            var dbContext = new Herramientas<MovimientosxProcesar>(_db);
            var consecutivo = dbContext.Consecutivo(x => x.Id);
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

        public List<PedidoMovil> FiltrarFacturasVendedor(int vendedorId, short equipoId, DateTime fechaInicial, DateTime fechaFin, int clienteId, short rutaId, int criterio)
        {
            var pedidosFiltrados = (from p in _db.SalidasDeMercancias
                                    join pd in _db.SalidasDeMercanciaDetalles on p.NoDocumento equals pd.NoDocumento
                                    where
                                        p.TipoDocumento == "FV"
                                        && p.EquipoId == equipoId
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

        private void AgregarInsercionMovimientoXProcesar(PedidoMovil factura)
        {
            var movimientoXProcesar = EntityConverter.EntidadMovimientoFactura(factura, GetConsecutivoMovimiento());
            _db.MovimientosxProcesars.Add(movimientoXProcesar);
        }

        private void AgregarInsercionTipoDePagoFactura(PedidoMovil factura)
        {
            var tiposPagoServidor = EntityConverter.EntidadTipoDePagoServidor(factura);
            _db.Tesorerias.AddRange(tiposPagoServidor);
        }

        private void AgregarInsercionFactura(PedidoMovil factura)
        {
            var salidaDeMercancia = EntityConverter.EntidadSalidaMercanciaFactura(factura);
            var salidaDeMercanciaDetalle = EntityConverter.EntidadPedidoDetalleServidor(factura, factura.PedidoDetalle);
            salidaDeMercancia.SalidasDeMercanciaDetalles = salidaDeMercanciaDetalle;
            _db.SalidasDeMercancias.Add(salidaDeMercancia);
        }

        public string VerificarResolucion(PedidoMovil factura)
        {
            var regimenEmpresa = _db.Empresas.FirstOrDefault(x => x.EmpresaId == factura.ParamsEmpresa.EmpresaId)?.RegimenId;

            if (regimenEmpresa == null || regimenEmpresa == 0)
                throw new Exception("Hay un problema con el regimen de la empresa!");

            if (regimenEmpresa == 2)
                return "No aplica resolución";

            var fecha = DateTime.Now;

            var resolucion = (from x in _db.ResolucionDians
                              where
                                x.EquipoId == factura.IdEquipo
                                && x.Estado == 1
                              select x).FirstOrDefault();

            if (resolucion == null)
                throw new Exception($"No hay resoluciones activas para el equipo: {factura.IdEquipo}");

            if (resolucion.FechaResolucion.Date > fecha)
                throw new Exception($"La resolución para el equipo: {factura.IdEquipo} no há entrado en vigencia!");

            if (fecha > resolucion.FechaVencimiento.Date)
                throw new Exception($"La resolución para el equipo: {factura.IdEquipo} ya expiró!");

            if (resolucion.NumeroIni > factura.Consecutivo || factura.Consecutivo > resolucion.NumeroFin)
                throw new Exception($"El documento {factura.PedidoId} no está en el rango de facturas permitidas en la resolución");

            return resolucion.Resolucion;
        }

        public PedidoMovil AgregarResolucion(PedidoMovil factura)
        {
            var regimenEmpresa = _db.Empresas.FirstOrDefault(x => x.EmpresaId == factura.ParamsEmpresa.EmpresaId).RegimenId;

            if (regimenEmpresa == 0)
                throw new Exception("La empresa no tiene regimen asignado!");

            if (regimenEmpresa == 2)
                return factura;

            var fecha = DateTime.Now;

            var resolucion = (from x in _db.ResolucionDians
                              where
                                x.EquipoId == factura.IdEquipo
                                && x.Estado == 1
                              select x).FirstOrDefault();

            if (resolucion == null)
                throw new Exception($"No hay resoluciones activas para el equipo: {factura.IdEquipo}");

            factura.Resolucion = resolucion.Resolucion;
            return factura;
        }

        #endregion
    }
}