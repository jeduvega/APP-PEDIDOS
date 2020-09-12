using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebAPI.BaseDeDatos.Context;
using WebAPI.BaseDeDatos.Context.ServidorModels;
using WebAPI.BaseDeDatos.Context.ServidorModels.EnSas;
using WebAPI.BaseDeDatos.Context.ServidorModels.Enums;

namespace WebAPI.BaseDeDatos.Tools
{
    public static class EntityConverter
    {

        public static ClienteMovil EntidadClienteMovil(Cliente clienteWeb)
        {
            var clienteMovil = new ClienteMovil
            {
                ClienteId = clienteWeb.PersonaId,
                TipoDocumento = clienteWeb.Persona.TipoDeDocumentoId,
                NoIdentificacion = clienteWeb.Persona.NoIdentificacion,
                NombreCompleto = clienteWeb.Persona.NombreCompleto,
                PrimerNombre = clienteWeb.Persona.PrimerNombre,
                PrimerApellido = clienteWeb.Persona.PrimerApellido,
                SegundoNombre = clienteWeb.Persona.SegundoNombre,
                SegundoApellido = clienteWeb.Persona.SegundoApellido,
                Direccion = clienteWeb.Persona.Direccion,
                Telefono = clienteWeb.Persona.Direccion,
                Email = clienteWeb.Persona.Email,
                PaisId = clienteWeb.Persona.PaisId,
                DepartamentoId = clienteWeb.Persona.DepartamentoId,
                CiudadId = clienteWeb.Persona.CiudadId,
                BarrioId = clienteWeb.Persona.BarrioId ?? 0,
                CiudadExpedicionId = clienteWeb.Persona.CiudadDeExpedicionId,
                FechaNacimiento = clienteWeb.Persona.FechaNacimiento,
                TipoPersonaId = clienteWeb.Persona.TipoPersona,
                RegimenId = clienteWeb.Persona.RegimenId,
                TipoContribuyenteId = clienteWeb.Persona.TipoDeContribuyenteId,
                FechaSistema = clienteWeb.Persona.FechaDeSistema,
                AplicaDpc = clienteWeb.AplicaDpc,
                UsaDatos = clienteWeb.PermiteUsoDeDatos,
                CanalId = clienteWeb.CanalId,
                TipoClienteId = clienteWeb.ClienteTipoId,
                Alias = clienteWeb.Persona.Alias
            };

            return clienteMovil;
        }

        public static List<SalidasDeMercanciaDetalle> EntidadPedidoDetalleServidor(PedidoMovil s, List<PedidoDetalleMovil> detalleMovil)
        {
            if (detalleMovil == null) return new List<SalidasDeMercanciaDetalle>();
            return detalleMovil.Select(x => new SalidasDeMercanciaDetalle
            {
                NoDocumento = s.PedidoId,
                Id = (short)x.PedidoDetalleId,
                ProductoId = x.IdProducto,
                CodigoAlterno = x.CodigoAlterno,
                Fecha = DateTime.Now,
                DescripcionLarga = x.Descripcion,
                DescripcionCorta = x.DescripcionCorta,
                Embalaje = x.Embalaje,
                ImpoConsumo = x.ImpoConsumo,
                PrecioCosto = x.PrecioCosto,
                PrecioCostoPromedio = x.PrecioCostoPromedio,
                PrecioPublico = x.Precio,
                PrecioPublicoReal = x.PrecioPublicoReal,
                CantidadSalida = x.Cantidad,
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
                Total = x.Total,
                TipoDocumento = SetTipoDocumento(s.TipoOrden),
                VendedorId = x.VendedorId,
                AplicaPuntos = x.AplicaPuntos,
                CanalId = x.CanalId == 0 ? null : (short?)x.CanalId,
                ListaId = x.ListaId == 0 ? null : (short?)x.ListaId,
                EventoId = x.EventoId == 0 ? null : (int?)x.EventoId,
                IvaVentaId = x.IvaVentaId,
                ValorIvaVenta = x.ValorIvaVenta,
                PrefijoIvaVenta = x.PrefijoIvaVenta,
                IvaCompraId = x.IvaCompraId,
                ValorIvaCompra = x.ValorIvaCompra,
                PrefijoIvaCompra = x.PrefijoIvaCompra,
                PrecioVenta = x.PrecioVenta,
                //PrecioVenta = SetPrecioPorCondicion(x),
                MargenProducto = x.MargenProducto,
                MargenVenta = x.MargenVenta,
                MargenLiquidacion = x.MargenLiquidacion,
                CantidadDpc = x.CantidadDpc,
                DescuentoProducto = x.DescuentoProducto,
                EsConjunto = x.EsCombo,
                UsuarioId = x.UsuarioId,
                EquipoId = x.EquipoId,
                TipoLiquidacionId = x.TipoLiquidacionId,
                EsAncheta = x.EsAncheta,
                EsBolsa = x.EsBolsa,
                EsConcesion = x.EsConcesion,
                EsObsequio = x.EsObsequio,
                EsProduccion = x.EsProduccion,
                EsServicio = x.EsServicio,
                Interno = x.Interno,
                NoManejaInventario = x.NoManejaInventario,
                PerteneceAsociacion = x.PerteneceAsociacion,
                Productoweb = x.ProductoWeb,
                TieneLote = x.TieneLote,
                TieneSerial = x.TieneSerial,
                VenderXFraccion = x.VenderXFraccion,
                VenderXPeso = x.VenderXPeso,
                SalidasDeMercanciaComboes = x.ProductosCombo.Any() ? EntidadPedidoComboServidor(x.ProductosCombo.Where(y => y.ProductoId == x.IdProducto).ToList()) : new List<SalidasDeMercanciaCombo>()
            }).ToList();
        }

        private static double SetPrecioPorCondicion(PedidoDetalleMovil producto)
        {
            if (producto.CanalId != 0 || producto.ListaId != 0 || producto.EventoId != 0)
                return producto.PrecioPublicoReal;

            return producto.PrecioVenta;
        }

        private static string SetTipoDocumento(TipoDeOrden tipoOrden)
        {
            switch (tipoOrden)
            {
                case TipoDeOrden.Pedido:
                    return "PE";

                case TipoDeOrden.Factura:
                    return "FV";

                case TipoDeOrden.Remision:
                    return "R";

                default:
                    throw new ArgumentOutOfRangeException("Opcion de tipo de orden no válida!");
            }
        }

        public static List<SalidasDeMercanciaCombo> EntidadPedidoComboServidor(List<PedidoComboDb> productosCombo)
        {
            return productosCombo.Select(x => new SalidasDeMercanciaCombo
            {
                NoDocumento = x.NoPedido,
                Id = x.Id,
                ProductoId = x.ProductoId,
                PrecioCosto = x.PrecioCosto,
                PrecioCostoPromedio = x.PrecioCostoPromedio,
                PrecioPublico = x.PrecioPublico,
                Cantidad = x.Cantidad,
                ValorIvaVenta = x.ValorIvaVenta,
                PrefijoIvaVenta = x.PrefijoIvaVenta,
                ValorIvaCompra = x.ValorIvaCompra,
                PrefijoIvaCompra = x.PrefijoIvaCompra,
                ProductoComboId = x.ProductoComboId
            }).ToList();
        }

        public static ClientesNuevo EntidadClienteServidor(ClienteMovil cliente, int id, int vendedorId, short rutaId, short equipoId)
        {
            var clienteServidor = new ClientesNuevo
            {
                Id = id,
                NoDocumento = "",
                Procesada = false,
                TipoDeDocumentoId = cliente.TipoDocumento,
                NoIdentificacion = cliente.NoIdentificacion,
                NombreCompleto = cliente.NombreCompleto,
                PrimerNombre = cliente.PrimerNombre,
                PrimerApellido = cliente.PrimerApellido,
                SegundoNombre = cliente.SegundoNombre,
                SegundoApellido = cliente.SegundoApellido,
                Direccion = cliente.Direccion,
                Telefono = cliente.Telefono,
                Email = cliente.Email,
                Genero = 0,
                FechaNacimiento = cliente.FechaNacimiento,
                PaisId = cliente.PaisId,
                DepartamentoId = cliente.DepartamentoId,
                CiudadId = cliente.CiudadId,
                BarrioId = cliente.BarrioId != 0 ? cliente.BarrioId : null,
                TipoPersona = cliente.TipoPersonaId,
                RegimenId = cliente.RegimenId,
                TipoDeContribuyenteId = cliente.TipoContribuyenteId,
                CiudadDeExpedicionId = cliente.CiudadExpedicionId,
                RutaId = rutaId,
                Alias = cliente.Alias,
                EquipoId = equipoId,
                UsuarioId = vendedorId
            };

            return clienteServidor;
        }

        public static ClientesNuevo EntidadClienteNuevo(ClientesNuevosDb cliente, int id, int vendedorId, short rutaId, short equipoId)
        {
            var clienteNuevo = new ClientesNuevo
            {
                Id = id,
                NoDocumento = "",
                Procesada = false,
                TipoDeDocumentoId = cliente.TipoDocumento,
                NoIdentificacion = cliente.NoIdentificacion,
                NombreCompleto = cliente.NombreCompleto,
                PrimerNombre = cliente.PrimerNombre,
                PrimerApellido = cliente.PrimerApellido,
                SegundoNombre = cliente.SegundoNombre,
                SegundoApellido = cliente.SegundoApellido,
                Direccion = cliente.Direccion,
                Telefono = cliente.Telefono,
                Email = cliente.Email,
                Genero = 0,
                FechaNacimiento = cliente.FechaNacimiento ?? null,
                PaisId = cliente.PaisId,
                DepartamentoId = cliente.DepartamentoId,
                CiudadId = cliente.CiudadId,
                BarrioId = cliente.BarrioId != 0 ? cliente.BarrioId : null,
                TipoPersona = cliente.TipoPersonaId,
                RegimenId = cliente.RegimenId,
                TipoDeContribuyenteId = cliente.TipoContribuyenteId,
                CiudadDeExpedicionId = cliente.CiudadExpedicionId,
                RutaId = rutaId,
                Alias = cliente.Alias,
                EquipoId = equipoId,
                UsuarioId = vendedorId
            };

            return clienteNuevo;
        }

        public static List<ClienteMovil> ListaClienteMovil(List<Cliente> clientes)
        {
            return clientes.Select(cliente => new ClienteMovil
            {
                ClienteId = cliente.PersonaId,
                TipoDocumento = cliente.Persona.TipoDeDocumentoId,
                NoIdentificacion = cliente.Persona.NoIdentificacion,
                NombreCompleto = cliente.Persona.NombreCompleto,
                PrimerNombre = cliente.Persona.PrimerNombre,
                PrimerApellido = cliente.Persona.PrimerApellido,
                SegundoNombre = cliente.Persona.SegundoNombre,
                SegundoApellido = cliente.Persona.SegundoApellido,
                Direccion = cliente.Persona.Direccion,
                Telefono = cliente.Persona.Direccion,
                Email = cliente.Persona.Email,
                PaisId = cliente.Persona.PaisId,
                DepartamentoId = cliente.Persona.DepartamentoId,
                CiudadId = cliente.Persona.CiudadId,
                BarrioId = cliente.Persona.BarrioId ?? 0,
                CiudadExpedicionId = cliente.Persona.CiudadDeExpedicionId,
                FechaNacimiento = cliente.Persona.FechaNacimiento,
                TipoPersonaId = cliente.Persona.TipoPersona,
                RegimenId = cliente.Persona.RegimenId,
                TipoContribuyenteId = cliente.Persona.TipoDeContribuyenteId,
                FechaSistema = cliente.Persona.FechaDeSistema,
                AplicaDpc = cliente.AplicaDpc,
                UsaDatos = cliente.PermiteUsoDeDatos,
                CanalId = cliente.CanalId,
                TipoClienteId = cliente.ClienteTipoId,
                Alias = cliente.Persona.Alias
            }).ToList();
        }

        public static SalidasDeMercancia EntidadSalidaMercancia(
            PedidoMovil pedido
            )
        {
            var salidaMercancia = new SalidasDeMercancia
            {
                NoDocumento = pedido.PedidoId,
                Procesada = false,
                EmpresaId = pedido.ParamsEmpresa.EmpresaId,
                BodegaId = pedido.ParamsEmpresa.BodegaId,
                CentroDeCostoId = pedido.ParamsEmpresa.CentroDeCostoId,
                VendedorId = pedido.VendedorId,
                FechaDeSalida = pedido.FechaPedido,
                HoraDeSalida = pedido.FechaPedido.TimeOfDay,
                TotalSalida = pedido.TotalPedido,
                TotalUtilidad = pedido.TotalUtilidad,
                Observacion = pedido.Observacion,
                EquipoId = pedido.IdEquipo,
                UsuarioId = pedido.UsuarioId,
                FechaDeSistema = DateTime.Now,
                TipoDocumento = "PE",
                Consecutivo = pedido.Consecutivo,
                EstadoPedido = 1,
                RutaPedidoId = pedido.RutaId == 0 ? null : (short?)pedido.RutaId,
                TotalIva = pedido.TotalIva,
                NoIdentificacionNuevo = (pedido.IdCliente == 0 || pedido.IdCliente == null) ? pedido.NoIdentificacionCliente : null,
                SucursalId = pedido.ParamsEmpresa.SucursalId,
                FechaFin = null,
                ClienteId = (pedido.IdCliente == 0 || pedido.IdCliente == null) ? null : pedido.IdCliente
            };

            return salidaMercancia;
        }

        public static SalidasDeMercancia EntidadSalidaMercanciaFactura(
            PedidoMovil factura
            )
        {
            var salidaMercancia = new SalidasDeMercancia
            {
                NoDocumento = factura.PedidoId,
                Procesada = false,
                EmpresaId = factura.ParamsEmpresa.EmpresaId,
                BodegaId = factura.ParamsEmpresa.BodegaId,
                CentroDeCostoId = factura.ParamsEmpresa.CentroDeCostoId,
                VendedorId = factura.VendedorId,
                FechaDeSalida = factura.FechaPedido,
                HoraDeSalida = factura.FechaPedido.TimeOfDay,
                TotalSalida = factura.TotalPedido,
                TotalUtilidad = factura.TotalUtilidad,
                Observacion = factura.Observacion,
                EquipoId = factura.IdEquipo,
                UsuarioId = factura.UsuarioId,
                FechaDeSistema = DateTime.Now,
                TipoDocumento = "FV",
                Consecutivo = factura.Consecutivo,
                EstadoPedido = null,
                RutaPedidoId = null,
                RutaFacturaId = null,
                Resolucion = factura.Resolucion,
                TotalIva = factura.TotalIva,
                NoIdentificacionNuevo = null,
                SucursalId = factura.ParamsEmpresa.SucursalId,
                FechaFin = null,
                ClienteId = (factura.IdCliente == 0 || factura.IdCliente == null) ? null : factura.IdCliente,
                TotalPuntos = factura.TotalPuntos,
                TotalDescuento = 0,
                TotalAbono = 0,
                TotalAhorro = 0,
                TotalCancelo = factura.TotalCancelado,
                TotalCredito = factura.TotalCredito,
                Domicilio = false,
                ChequePosFechado = false,
                Cartera = factura.TotalCredito > 0 ? true : false,
                PropinaFactura = 0,
                FechaDePedidoFactura = factura.FechaPedido,
            };

            return salidaMercancia;
        }

        public static SalidasDeMercancia EntidadSalidaMercanciaRemision(
            PedidoMovil pedido
            )
        {
            var salidaMercancia = new SalidasDeMercancia
            {
                NoDocumento = pedido.PedidoId,
                Procesada = false,
                EmpresaId = pedido.ParamsEmpresa.EmpresaId,
                BodegaId = pedido.ParamsEmpresa.BodegaId,
                CentroDeCostoId = pedido.ParamsEmpresa.CentroDeCostoId,
                VendedorId = pedido.VendedorId,
                FechaDeSalida = pedido.FechaPedido,
                HoraDeSalida = pedido.FechaPedido.TimeOfDay,
                TotalSalida = pedido.TotalPedido,
                FechaDePedidoRemision = pedido.FechaPedido,
                TotalUtilidad = pedido.TotalUtilidad,
                Observacion = pedido.Observacion,
                EquipoId = pedido.IdEquipo,
                UsuarioId = pedido.UsuarioId,
                FechaDeSistema = DateTime.Now,
                TipoDocumento = "R",
                Consecutivo = pedido.Consecutivo,
                EstadoRemision = 1,
                RutaPedidoId = null,
                NoPedido = null,
                TotalIva = pedido.TotalIva,
                NoIdentificacionNuevo = null,
                SucursalId = pedido.ParamsEmpresa.SucursalId,
                FechaFin = null,
                ClienteId = (pedido.IdCliente == 0 || pedido.IdCliente == null) ? null : pedido.IdCliente
            };

            return salidaMercancia;
        }

        public static List<Tesoreria> EntidadTipoDePagoServidor(PedidoMovil factura)
        {
            if (!factura.TiposDePago.Any())
                throw new Exception("La factura no trae tipos de pago");

            return factura.TiposDePago.Select((x, index) => new Tesoreria
            {
                TipoDocumento = 1,
                NoDocumento = factura.PedidoId,
                FechaDocumento = factura.FechaPedido,
                PersonaId = factura.VendedorId,
                TipoDePago = (byte)x.TipoPagoId,
                Valor = x.Valor,
                TipoNaturaleza = 1,
                EmpresaId = factura.ParamsEmpresa.EmpresaId,
                EquipoId = factura.ParamsEmpresa.EquipoId,
                UsuarioId = factura.ParamsEmpresa.VendedorId,
                FechaDeSistema = DateTime.Now,
                Id = (short)(index + 1),
                Iva = 0,
                BaseDevIva = 0,
                Porcentaje = 0,
                MotivoValorId = null,
                Autorizacion = null,
                EntidadId = null
            }).ToList();
        }

        public static RutasCliente EntidadClienteRuta(ClientesRutasMovil rClienteMovil)
        {
            return new RutasCliente
            {
                ClienteId = rClienteMovil.ClienteId,
                RutaId = (short)rClienteMovil.RutaId,
                OrdenId = (short)rClienteMovil.Orden
            };
        }

        public static ClientesVisitado EntidadClientesVisitados(ClientesVisitadosMovil cVisitadoMovil, int idVisitado)
        {
            return new ClientesVisitado
            {
                ClienteVisitadoId = idVisitado,
                ClienteId = (cVisitadoMovil.IdCliente == 0 || cVisitadoMovil.IdCliente == null) ?
                            null : cVisitadoMovil.IdCliente,
                RutaId = cVisitadoMovil.IdRuta,
                NoDocumentoPedido = cVisitadoMovil.IdPedido,
                VendedorId = cVisitadoMovil.IdVendedor,
                MotivoId = cVisitadoMovil.IdMotivo,
                FechaVisita = cVisitadoMovil.FechaVisita,
                Observacion = cVisitadoMovil.Observacion,
                NoIdentificacionNuevo = (cVisitadoMovil.IdCliente == 0 || cVisitadoMovil.IdCliente == null) ?
                                        cVisitadoMovil.NoIdentificacionCliente :
                                        null,
                Latitud = cVisitadoMovil.Latitud,
                Longitud = cVisitadoMovil.Longitud
            };
        }

        public static List<SalidasDeMercanciaCombo> PComboMoviltoPComboServidor(List<PedidoComboDb> listaPCombo)
        {
            return listaPCombo.Select(x => new SalidasDeMercanciaCombo
            {
                Id = x.Id,
                Cantidad = x.Cantidad,
                ProductoId = x.ProductoId,
                PrecioCosto = x.PrecioCosto,
                PrecioCostoPromedio = x.PrecioCostoPromedio,
                PrefijoIvaCompra = x.PrefijoIvaCompra,
                ValorIvaCompra = x.ValorIvaCompra,
                ValorIvaVenta = x.ValorIvaVenta,
                PrefijoIvaVenta = x.PrefijoIvaVenta,
                PrecioPublico = x.PrecioPublico,
                ProductoComboId = x.ProductoComboId,
                NoDocumento = x.NoPedido
            }).ToList();
        }

        public static MovimientosxProcesar EntidadMovimiento(SalidasDeMercancia pedido, ParamsEmpresa parametros, short equipoId)
        {
            return new MovimientosxProcesar
            {
                Id = 0,
                SucursalId = parametros.SucursalId,
                BodegaId = parametros.BodegaId,
                EmpresaId = parametros.EmpresaId,
                NoDocumento = pedido.NoDocumento,
                UsuarioId = pedido.VendedorId ?? 0,
                Procesada = false,
                Contabilizada = false,
                TipoProceso = 15,
                FechaDeSistema = DateTime.Now,
                FechaDeProceso = DateTime.Now,
                FechaDocumento = pedido.FechaDeSalida,
                EquipoId = equipoId
            };
        }

        public static MovimientosxProcesar EntidadMovimiento(CambioDeMercanciaMovil cambio, long id)
        {
            return new MovimientosxProcesar
            {
                Id = id,
                SucursalId = cambio.DatosEmpresariales.SucursalId,
                BodegaId = cambio.DatosEmpresariales.BodegaId,
                EmpresaId = cambio.DatosEmpresariales.EmpresaId,
                NoDocumento = cambio.CambioId,
                UsuarioId = cambio.DatosEmpresariales.VendedorId,
                Procesada = false,
                Contabilizada = false,
                TipoProceso = 41,
                FechaDeSistema = DateTime.Now,
                FechaDeProceso = DateTime.Now,
                FechaDocumento = cambio.FechaCambio,
                EquipoId = cambio.DatosEmpresariales.EquipoId
            };
        }

        public static MovimientosxProcesar EntidadMovimiento(PedidoMovil pedido, long id)
        {
            return new MovimientosxProcesar
            {
                Id = id,
                SucursalId = pedido.ParamsEmpresa.SucursalId,
                BodegaId = pedido.ParamsEmpresa.BodegaId,
                EmpresaId = pedido.ParamsEmpresa.EmpresaId,
                NoDocumento = pedido.PedidoId,
                UsuarioId = pedido.VendedorId,
                Procesada = false,
                Contabilizada = false,
                TipoProceso = 15,
                FechaDeSistema = DateTime.Now,
                FechaDeProceso = DateTime.Now,
                FechaDocumento = pedido.FechaPedido,
                EquipoId = pedido.IdEquipo
            };
        }

        public static MovimientosxProcesar EntidadMovimientoFactura(PedidoMovil pedido, long id)
        {
            return new MovimientosxProcesar
            {
                Id = id,
                SucursalId = pedido.ParamsEmpresa.SucursalId,
                BodegaId = pedido.ParamsEmpresa.BodegaId,
                EmpresaId = pedido.ParamsEmpresa.EmpresaId,
                NoDocumento = pedido.PedidoId,
                UsuarioId = pedido.VendedorId,
                Procesada = false,
                Contabilizada = false,
                TipoProceso = 6,
                FechaDeSistema = DateTime.Now,
                FechaDeProceso = DateTime.Now,
                FechaDocumento = pedido.FechaPedido,
                EquipoId = pedido.IdEquipo
            };
        }

        public static MovimientosxProcesar EntidadMovimientoRemision(PedidoMovil pedido, long id)
        {
            return new MovimientosxProcesar
            {
                Id = id,
                SucursalId = pedido.ParamsEmpresa.SucursalId,
                BodegaId = pedido.ParamsEmpresa.BodegaId,
                EmpresaId = pedido.ParamsEmpresa.EmpresaId,
                NoDocumento = pedido.PedidoId,
                UsuarioId = pedido.VendedorId,
                Procesada = false,
                Contabilizada = false,
                TipoProceso = 9,
                FechaDeSistema = DateTime.Now,
                FechaDeProceso = DateTime.Now,
                FechaDocumento = pedido.FechaPedido,
                EquipoId = pedido.IdEquipo
            };
        }

        public static MovimientosxProcesar EntidadMovimientoInventario(InventarioDb inventario, long id)
        {
            return new MovimientosxProcesar
            {
                Id = id,
                SucursalId = inventario.ParametrosEmpresa.SucursalId,
                BodegaId = inventario.ParametrosEmpresa.BodegaId,
                EmpresaId = inventario.ParametrosEmpresa.EmpresaId,
                NoDocumento = inventario.InventarioId.ToString(),
                UsuarioId = inventario.UsuarioId,
                Procesada = false,
                Contabilizada = false,
                TipoProceso = 9,
                FechaDeSistema = DateTime.Now,
                FechaDeProceso = DateTime.Now,
                FechaDocumento = inventario.FechaInventario,
                EquipoId = inventario.EquipoId
            };
        }

        public static List<LocalizacionVendedor> LocalLocationtoToServerLocation(List<UbicacionGeograficaDb> locationList)
        {
            return locationList.Select(x => new LocalizacionVendedor
            {
                VendedorId = x.VendedorId,
                Fecha = x.FechaRegistro,
                Longitud = x.Longitud,
                Latitud = x.Latitud,
                EquipoId = x.EquipoId
            }).ToList();
        }

        public static LocalizacionVendedor LocalLocationtoToServerLocation(UbicacionGeograficaDb ll, int id)
        {
            return new LocalizacionVendedor
            {
                Id = id,
                VendedorId = ll.VendedorId,
                Fecha = ll.FechaRegistro,
                Longitud = ll.Longitud,
                Latitud = ll.Latitud,
                EquipoId = ll.EquipoId
            };
        }

        public static List<EstadoGpsVendedor> LocalGpsToServerGps(List<GpsVendedor> estadosGps)
        {
            return estadosGps.Select(x => new EstadoGpsVendedor
            {
                VendedorId = x.VendedorId,
                EquipoId = x.EquipoId,
                Encendido = x.GpsEncendido,
                Fecha = x.FechaRegistro
            }).ToList();
        }

        public static EstadoGpsVendedor LocalGpsToServerGps(GpsVendedor gpsState, int id)
        {
            return new EstadoGpsVendedor
            {
                Id = id,
                VendedorId = gpsState.VendedorId,
                EquipoId = gpsState.EquipoId,
                Encendido = gpsState.GpsEncendido,
                Fecha = gpsState.FechaRegistro
            };
        }

        public static LocalizacionVendedorActual LocalPositionToServerPosition(UbicacionGeograficaDb lastLocation)
        {
            return new LocalizacionVendedorActual
            {
                EquipoId = lastLocation.EquipoId,
                VendedorId = lastLocation.VendedorId,
                Latitud = lastLocation.Latitud,
                Longitud = lastLocation.Longitud,
                FechaUltimaLocalizacion = lastLocation.FechaRegistro,
                NoDocumentoUltimoPedido = null,
                FechaUltimoPedido = null
            };
        }

        public static LocalizacionVendedorActual LocalPositionToServerPosition(UltimaPosicionDb lastLocation)
        {
            return new LocalizacionVendedorActual
            {
                EquipoId = lastLocation.EquipoId,
                VendedorId = lastLocation.VendedorId,
                Latitud = lastLocation.Latitud,
                Longitud = lastLocation.Longitud,
                FechaUltimaLocalizacion = lastLocation.Fecha,
                NoDocumentoUltimoPedido = lastLocation.NoDocumentoUltimoPedido,
                FechaUltimoPedido = lastLocation.FechaUltimoPedido
            };
        }

        public static CambioDeMercancia CambioMovilToCambioServidor(string noDocumento, CambioDeMercanciaMovil cambioMovil)
        {
            return new CambioDeMercancia
            {
                NoDocumento = noDocumento,
                ClienteId = (short)cambioMovil.ClienteId,
                Consecutivo = cambioMovil.Consecutivo,
                BodegaId = cambioMovil.DatosEmpresariales.BodegaId,
                CentroCostoId = cambioMovil.DatosEmpresariales.CentroDeCostoId,
                EquipoId = cambioMovil.DatosEmpresariales.EquipoId,
                MotivoId = 41,
                FechaDeSistema = DateTime.Now,
                Fecha = cambioMovil.FechaCambio,
                Observacion = cambioMovil.Observacion,
                UsuarioId = cambioMovil.DatosEmpresariales.VendedorId,
                Procesada = false,
                CambioDeMercanciaDetalles = cambioMovil.EntradasSalidas.Select(x => new CambioDeMercanciaDetalle
                {
                    Id = x.CambioDetalleId,
                    NoDocumento = x.CambioId,
                    CodigoAlterno = x.CodigoAlterno,
                    DescripcionLarga = x.DescripcionLarga,
                    Embalaje = x.Embalaje,
                    PrecioCosto = x.PrecioCosto,
                    PrecioCostoPromedio = x.PrecioCostoPromedio,
                    PrecioPublico = x.PrecioPublico,
                    ProductoId = x.ProductoId,
                    TipoCambio = (byte)x.TipoCambio,
                    Unidades = x.Unidades
                }).ToList()
            };
        }

        public static Inventario EntidadInventarioServidor(InventarioDb inventarioApp, int id)
        {
            return new Inventario
            {
                InventarioId = id,
                BodegaId = inventarioApp.BodegaId,
                EquipoId = inventarioApp.EquipoId,
                MotivoId = inventarioApp.MotivoId,
                UsuarioId = inventarioApp.UsuarioId,
                Observacion = inventarioApp.Observacion,
                TipoInventario = (byte)inventarioApp.TipoInventario,
                FechaDeAjuste = inventarioApp.FechaInventario,
                FechaDeSistema = DateTime.Now,
                InventarioDetalles = inventarioApp.Detalle.Select(x => new InventarioDetalle
                {
                    Id = x.InventarioDetalleId,
                    InventarioId = x.InventarioId,
                    ProductoId = x.ProductoId,
                    IvaId = (byte)x.IvaId,
                    DescripcionLarga = x.DescripcionProducto,
                    CodigoAlterno = x.CodigoAlterno,
                    PrecioCosto = x.PrecioCosto,
                    PrecioCostoPromedio = x.PrecioCostoPromedio,
                    PrecioPublico = x.PrecioPublico,
                    Existencias = x.Existencias,
                    Conteo = x.Conteo,
                    Reconteo = x.ReConteo,
                    ConteoFinal = x.ConteoFinal,
                    Ajuste = (x.Existencias - x.Conteo)
                }).ToList(),
                Procesada = false
            };
        }

        public static List<ProductoMovilResumido> EntidadProductoResumido(List<ProductoMovil> productos)
        {
            return productos.Select(x => new ProductoMovilResumido
            {
                IdProducto = x.IdProducto,
                DescripcionLarga = x.DescripcionLarga,
                Existencias = x.Existencias,
                NombreProveedor = x.NombreProveedor,
                PrecioPublico1 = x.PrecioPublico1
            }).ToList();
        }
    }
}