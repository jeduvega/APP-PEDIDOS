using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net.NetworkInformation;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;

namespace WebAPI.BaseDeDatos.WebServices
{
    public class CargueMercanciaWebService
    {

        private readonly BDPlusEntities _db;

        public CargueMercanciaWebService(BDPlusEntities db)
        {
            _db = db;
        }

        public List<ClientesCargueMercancias> GetClientesCargueMercanciaByConductor(int conductorId, string noDocumento)
        {
            var query = (
                from cm in _db.CargueDeMercancias
                join cmf in _db.CargueDeMercanciaFacturas on cm.NoDocumento equals cmf.NoDocumento
                join sm in _db.SalidasDeMercancias on cmf.NoDocumentoFactura equals sm.NoDocumento
                join c in _db.Clientes on sm.ClienteId equals c.PersonaId
                join p in _db.Personas on c.PersonaId equals p.PersonaId
                where cm.ConductorId == conductorId
                && cm.NoDocumento == noDocumento
                orderby cm.FechaDeSistema descending
                select new ClientesCargueMercancias
                {
                    NoDocumentoCargue = cm.NoDocumento,
                    NoDocumentoFactura = sm.NoDocumento,
                    ClienteId = c.PersonaId,
                    Fecha = cm.FechaRevisado,
                    NoPedido = sm.NoPedido,
                    
                    Cliente = new ClienteMovil
                    {
                        Alias = c.Persona.Alias,
                        ClienteId = c.Persona.PersonaId,
                        NombreCompleto = c.Persona.NombreCompleto,
                        Email = c.Persona.Email,
                        Coordenadas = c.Coordenadas,
                        UrlGps = c.UrlGps,
                        Direccion = c.Persona.Direccion,
                        NoIdentificacion = p.NoIdentificacion,
                    },
                    Pedido = (
                    from pd in _db.SalidasDeMercanciaDetalles
                    where pd.NoDocumento == sm.NoDocumento
                    group pd by new
                    {
                        sm.NoDocumento,
                        sm.Consecutivo,
                        sm.ClienteId,
                        sm.Cliente.Persona.NombreCompleto,
                        sm.RutaPedidoId,
                        sm.MotivoId,
                        sm.VendedorId,
                        sm.Procesada,
                        sm.Observacion,
                        sm.FechaDeSalida,
                        sm.TotalSalida,
                        sm.BodegaId,
                        sm.CentroDeCostoId,
                        sm.EmpresaId,
                        sm.EquipoId,
                        sm.TotalIva,
                        sm.TotalUtilidad,
                        sm.UsuarioId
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
                            PedidoId = c.NoDocumento,
                            PedidoDetalleId = c.Id,
                            Descripcion = c.DescripcionLarga,
                            Cantidad = c.CantidadSalida,
                            IdProducto = c.ProductoId,
                            Precio = c.PrecioPublico,
                            Total = c.Total,
                            EsCombo = c.EsConjunto,
                            VendedorId = c.VendedorId ?? 0,
                            EquipoId = (short)c.EquipoId,
                            UsuarioId = c.UsuarioId,
                            CanalId = c.CanalId ?? 0,
                            ListaId = c.ListaId ?? 0,
                            EventoId = c.EventoId ?? 0,
                            PrecioCosto = c.PrecioCosto,
                            PrecioVenta = c.PrecioVenta,
                            ImpoConsumo = c.ImpoConsumo,
                            AplicaPuntos = c.AplicaPuntos,
                            CodigoAlterno = c.CodigoAlterno,
                            CantidadDpc = c.CantidadDpc,
                            Dc1 = c.Dc1,
                            Dc2 = c.Dc2,
                            Dc3 = c.Dc3,
                            Dc4 = c.Dc4,
                            Dc5 = c.Dc5,
                            Df1 = c.Df1,
                            Df2 = c.Df2,
                            Df3 = c.Df3,
                            Df4 = c.Df4,
                            Df5 = c.Df5,
                            DescripcionCorta = c.DescripcionCorta,
                            DescuentoProducto = c.DescuentoProducto,
                            MargenLiquidacion = c.MargenLiquidacion,
                            MargenVenta = c.MargenVenta,
                            MargenProducto = c.MargenProducto,
                            PrecioCostoPromedio = c.PrecioCostoPromedio,
                            PrecioPublicoReal = c.PrecioPublicoReal,
                            PrefijoIvaCompra = c.PrefijoIvaCompra,
                            PrefijoIvaVenta = c.PrefijoIvaVenta,
                            ValorIvaCompra = c.ValorIvaCompra,
                            ValorIvaVenta = c.ValorIvaVenta
                        }).ToList()
                    }
                    ).FirstOrDefault() 
                }
                ).ToList();

            return query;
        }

        public List<CargueMercancias> GetCargueMercanciaByConductorAsync(int conductorId, DateTime fecha)
        {
            var query = (
                from cm in _db.CargueDeMercancias
                where cm.ConductorId == conductorId
                && DbFunctions.TruncateTime(cm.FechaRevisado) == fecha
                select new CargueMercancias
                {
                    NoDocumento = cm.NoDocumento,
                    ConductorId = cm.ConductorId,
                    FechaDeSistema = cm.FechaDeSistema,
                    FechaRevisado = cm.FechaRevisado,
                    Revisado = cm.Revisado,
                    CantidadClientes = (
                    from cmf in _db.CargueDeMercanciaFacturas
                    join sm in _db.SalidasDeMercancias on cmf.NoDocumentoFactura equals sm.NoDocumento
                    where cmf.NoDocumento == cm.NoDocumento
                    select sm.NoDocumento
                    ).Distinct().Count()
                }).ToList();

            return query;
        }
    }
}