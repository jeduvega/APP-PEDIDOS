using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Helpers.Herramientas;
using Pedidos.Model.AppModels;
using Pedidos.Model.AppModels.Enums;
using Pedidos.Model.DBMovil;
using Pedidos.Model.DBMovil.Temporal;
using Pedidos.Sqlite;

namespace Pedidos.Tools
{
    public class EntityConverterMovil
    {
        public static PedidoDb PedidoMovilToPedidoDb(PedidoMovil pedidoMovil)
        {
            return new PedidoDb
            {
                Consecutivo = pedidoMovil.Consecutivo,
                PedidoId = pedidoMovil.PedidoId,
                RutaId = pedidoMovil.RutaId,
                IdCliente = pedidoMovil.IdCliente,
                NombreCliente = pedidoMovil.NombreCliente,
                Observacion = pedidoMovil.Observacion,
                MotivoId = 0,
                Procesado = pedidoMovil.Procesado,
                FechaPedido = pedidoMovil.FechaPedido,
                TotalPedido = pedidoMovil.TotalPedido,
                TotalIva = pedidoMovil.TotalIva,
                UsuarioId = pedidoMovil.UsuarioId,
                TotalUtilidad = pedidoMovil.TotalUtilidad,
                BodegaId = pedidoMovil.BodegaId,
                CentroDeCostoId = pedidoMovil.CentroDeCostoId,
                EmpresaId = pedidoMovil.EmpresaId,
                IdEquipo = pedidoMovil.IdEquipo,
                NoIdentificacionCliente = pedidoMovil.NoIdentificacionCliente
            };
        }

        public static List<PedidoMovil> ListaPedidoDbToListaPedidoMovil(List<PedidoDb> pDb)
        {
            return pDb.Select(x => new PedidoMovil
            {
                Consecutivo = x.Consecutivo,
                PedidoId = x.PedidoId,
                RutaId = x.RutaId,
                IdCliente = x.IdCliente,
                NombreCliente = x.NombreCliente,
                Observacion = x.Observacion,
                MotivoId = x.MotivoId,
                Procesado = x.Procesado,
                FechaPedido = x.FechaPedido,
                TotalPedido = x.TotalPedido,
                TotalIva = x.TotalIva,
                UsuarioId = x.UsuarioId,
                TotalUtilidad = x.TotalUtilidad,
                BodegaId = x.BodegaId,
                CentroDeCostoId = x.CentroDeCostoId,
                EmpresaId = x.EmpresaId,
                IdEquipo = x.IdEquipo,
                NoIdentificacionCliente = x.NoIdentificacionCliente,
                VendedorId = x.UsuarioId
            }).ToList();
        }

        public static PedidoMovil PedidoZToPedidoMovil(ZPedidoDb zPedido, List<PedidoDetalleMovil> detalle)
        {
            return new PedidoMovil
            {
                PedidoDetalle = detalle,
                RutaId = zPedido.RutaId,
                IdCliente = zPedido.IdCliente,
                MotivoId = zPedido.MotivoId,
                Observacion = zPedido.Observacion,
                FechaPedido = zPedido.FechaPedido,
                UsuarioId = zPedido.UsuarioId,
                BodegaId = zPedido.BodegaId,
                CentroDeCostoId = zPedido.CentroDeCostoId,
                EmpresaId = zPedido.EmpresaId,
                IdEquipo = zPedido.IdEquipo
            };
        }

        public static PedidoMovil PedidoZPedidoMovil(ZPedidoDb zPedido, List<ZPedidoDetalleDb> detalle, List<ZPedidoComboDb> pCombos, bool subido)
        {
            return new PedidoMovil
            {
                PedidoId = zPedido.PedidoId,
                RutaId = zPedido.RutaId,
                IdCliente = zPedido.IdCliente,
                MotivoId = zPedido.MotivoId,
                Observacion = zPedido.Observacion,
                FechaPedido = zPedido.FechaPedido.Add(DateTime.Now.TimeOfDay),
                TotalPedido = detalle.Sum(y => y.Total),
                Consecutivo = zPedido.Consecutivo,
                Procesado = subido,
                VendedorId = App.LocalData.IdVendedor,
                IdEquipo = App.LocalData.IdEquipo,
                UsuarioId = zPedido.UsuarioId,
                BodegaId = zPedido.BodegaId,
                CentroDeCostoId = zPedido.CentroDeCostoId,
                EmpresaId = zPedido.EmpresaId,
                NoIdentificacionCliente = zPedido.NoIdentificacionCliente,
                TotalUtilidad = detalle.Sum(tu => tu.Cantidad * (tu.PrecioVenta - tu.PrecioCosto)),
                TotalIva = detalle.Sum(d => d.Total) - detalle.Sum(d => (d.Total - (d.ImpoConsumo * d.Cantidad)) / (1 + (d.ValorIvaVenta / 100.0))),                
                ParamsEmpresa = ParamsEmpresa.GetParams(),
                TipoOrden = TipoDeOrden.Pedido,
                PedidoDetalle = detalle.Select(x => new PedidoDetalleMovil
                {
                    PedidoId = x.PedidoId,
                    IdProducto = x.IdProducto,
                    PedidoDetalleId = x.PedidoDetalleId,
                    Descripcion = x.Descripcion,
                    Cantidad = x.Cantidad,
                    Precio = x.Precio,
                    Total = x.Total,
                    EsCombo = x.EsCombo,
                    UsuarioId = x.UsuarioId,
                    VendedorId = x.VendedorId,
                    EquipoId = x.EquipoId,
                    CanalId = x.CanalId,
                    ListaId = x.ListaId,
                    EventoId = x.EventoId,
                    PrecioVenta = x.PrecioVenta,
                    CodigoAlterno = x.CodigoAlterno,
                    PrecioCosto = x.PrecioCosto,
                    PrecioCostoPromedio = x.PrecioCostoPromedio,
                    DescuentoProducto = x.DescuentoProducto,
                    CantidadDpc = x.CantidadDpc,
                    AplicaPuntos = x.AplicaPuntos,
                    DescripcionCorta = x.DescripcionCorta,
                    Df1 = x.Df1,
                    Df2 = x.Df2,
                    Df3 = x.Df3,
                    Df4 = x.Df4,
                    Df5 = x.Df5,
                    Dc1 = x.Dc1,
                    Dc2 = x.Dc2,
                    Dc3 = x.Dc3,
                    Dc4 = x.Dc4,
                    Dc5 = x.Dc5,
                    MargenVenta = x.MargenVenta,
                    MargenProducto = x.MargenProducto,
                    MargenLiquidacion = x.MargenLiquidacion,
                    ImpoConsumo = x.ImpoConsumo,
                    IvaCompraId = x.IvaCompraId,
                    PrefijoIvaCompra = x.PrefijoIvaCompra,
                    ValorIvaCompra = x.ValorIvaCompra,
                    IvaVentaId = x.IvaVentaId,
                    ValorIvaVenta = x.ValorIvaVenta,
                    PrefijoIvaVenta = x.PrefijoIvaVenta,
                    PrecioPublicoReal = x.PrecioPublicoReal,
                    TipoLiquidacionId = x.TipoLiquidacionId,
                    Embalaje = x.Embalaje,
                    EsAlterno = x.EsAlterno,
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
                    TieneSerial = x.TieneSerial,
                    VenderXFraccion = x.VenderXFraccion,
                    VenderXPeso = x.VenderXPeso,
                    ProductosCombo = pCombos.Where(y => y.Id == x.PedidoDetalleId && y.NoPedido == x.PedidoId).Select(pc => new PedidoComboDb
                    {
                        Id = pc.Id,
                        Cantidad = pc.Cantidad,
                        ProductoId = pc.ProductoId,
                        PrecioCosto = pc.PrecioCosto,
                        PrecioCostoPromedio =pc.PrecioCostoPromedio,
                        PrefijoIvaCompra = pc.PrefijoIvaCompra,
                        ValorIvaCompra = pc.ValorIvaCompra,
                        ValorIvaVenta = pc.ValorIvaVenta,
                        PrefijoIvaVenta = pc.PrefijoIvaVenta,
                        PrecioPublico = pc.PrecioPublico,
                        ProductoComboId = pc.ProductoComboId,
                        NoPedido = pc.NoPedido
                    }).ToList()
                }).ToList()
            };
        }

        public static List<PedidoDetalleDb> DetalleMovilToDetalleDb(List<PedidoDetalleMovil> detalleMovil)
        {
            return detalleMovil.Select(x => new PedidoDetalleDb
            {
                Key = x.PedidoId + "-" + x.PedidoDetalleId,
                PedidoId = x.PedidoId,
                IdProducto = x.IdProducto,
                PedidoDetalleId = x.PedidoDetalleId,
                Descripcion = x.Descripcion,
                Cantidad = x.Cantidad,
                Precio = x.Precio,
                Total = x.Total,
                EsCombo = x.EsCombo,
                UsuarioId = x.UsuarioId,
                VendedorId = x.VendedorId,
                EquipoId = x.EquipoId,
                CanalId = x.CanalId,
                ListaId = x.ListaId,
                EventoId = x.EventoId,
                PrecioVenta = x.PrecioVenta,
                CodigoAlterno = x.CodigoAlterno,
                PrecioCosto = x.PrecioCosto,
                PrecioCostoPromedio = x.PrecioCostoPromedio,
                DescuentoProducto = x.DescuentoProducto,
                CantidadDpc = x.CantidadDpc,
                AplicaPuntos = x.AplicaPuntos,
                DescripcionCorta = x.DescripcionCorta,
                Df1 = x.Df1,
                Df2 = x.Df2,
                Df3 = x.Df3,
                Df4 = x.Df4,
                Df5 = x.Df5,
                Dc1 = x.Dc1,
                Dc2 = x.Dc2,
                Dc3 = x.Dc3,
                Dc4 = x.Dc4,
                Dc5 = x.Dc5,
                MargenVenta = x.MargenVenta,
                MargenProducto = x.MargenProducto,
                MargenLiquidacion = x.MargenLiquidacion,
                ImpoConsumo = x.ImpoConsumo,
                PrefijoIvaCompra = x.PrefijoIvaCompra,
                ValorIvaCompra = x.ValorIvaCompra,
                ValorIvaVenta = x.ValorIvaVenta,
                PrefijoIvaVenta = x.PrefijoIvaVenta,
                PrecioPublicoReal = x.PrecioPublicoReal,
                TipoLiquidacionId = x.TipoLiquidacionId,
                IvaVentaId = x.IvaVentaId,
                IvaCompraId = x.IvaCompraId
            }).ToList();
        }

        public static List<PedidoDetalleMovil> DetalleDbToDetalleMovil(List<PedidoDetalleDb> detalleMovil)
        {
            return detalleMovil.Select(x => new PedidoDetalleMovil
            {
                PedidoId = x.PedidoId,
                IdProducto = x.IdProducto,
                PedidoDetalleId = x.PedidoDetalleId,
                Descripcion = x.Descripcion,
                Cantidad = x.Cantidad,
                Precio = x.Precio,
                Total = x.Total,
                EsCombo = x.EsCombo,
                UsuarioId = x.UsuarioId,
                VendedorId = x.VendedorId,
                EquipoId = x.EquipoId,
                CanalId = x.CanalId,
                ListaId = x.ListaId,
                EventoId = x.EventoId,
                PrecioVenta = x.PrecioVenta,
                CodigoAlterno = x.CodigoAlterno,
                PrecioCosto = x.PrecioCosto,
                PrecioCostoPromedio = x.PrecioCostoPromedio,
                DescuentoProducto = x.DescuentoProducto,
                CantidadDpc = x.CantidadDpc,
                AplicaPuntos = x.AplicaPuntos,
                DescripcionCorta = x.DescripcionCorta,
                Df1 = x.Df1,
                Df2 = x.Df2,
                Df3 = x.Df3,
                Df4 = x.Df4,
                Df5 = x.Df5,
                Dc1 = x.Dc1,
                Dc2 = x.Dc2,
                Dc3 = x.Dc3,
                Dc4 = x.Dc4,
                Dc5 = x.Dc5,
                MargenVenta = x.MargenVenta,
                MargenProducto = x.MargenProducto,
                MargenLiquidacion = x.MargenLiquidacion,
                ImpoConsumo = x.ImpoConsumo,
                PrefijoIvaCompra = x.PrefijoIvaCompra,
                ValorIvaCompra = x.ValorIvaCompra,
                ValorIvaVenta = x.ValorIvaVenta,
                PrefijoIvaVenta = x.PrefijoIvaVenta,
                PrecioPublicoReal = x.PrecioPublicoReal,
                TipoLiquidacionId = x.TipoLiquidacionId,
                IvaVentaId = x.IvaVentaId,
                IvaCompraId = x.IvaCompraId
            }).ToList();
        }

        public static ZPedidoDetalleDb DetalleMovilToZDetalleDb(PedidoDetalleMovil dm)
        {
            return new ZPedidoDetalleDb
            {
                PedidoId = dm.PedidoId,
                IdProducto = dm.IdProducto,
                PedidoDetalleId = dm.PedidoDetalleId,
                Descripcion = dm.Descripcion,
                Cantidad = dm.Cantidad,
                Precio = dm.Precio,
                Total = dm.Total,
                EsCombo = dm.EsCombo,
                UsuarioId = dm.UsuarioId,
                VendedorId = dm.VendedorId,
                EquipoId = dm.EquipoId,
                CanalId = dm.CanalId,
                ListaId = dm.ListaId,
                EventoId = dm.EventoId,
                PrecioVenta = dm.PrecioVenta,
                CodigoAlterno = dm.CodigoAlterno,
                PrecioCosto = dm.PrecioCosto,
                PrecioCostoPromedio = dm.PrecioCostoPromedio,
                DescuentoProducto = dm.DescuentoProducto,
                CantidadDpc = dm.CantidadDpc,
                AplicaPuntos = dm.AplicaPuntos,
                DescripcionCorta = dm.DescripcionCorta,
                Df1 = dm.Df1,
                Df2 = dm.Df2,
                Df3 = dm.Df3,
                Df4 = dm.Df4,
                Df5 = dm.Df5,
                Dc1 = dm.Dc1,
                Dc2 = dm.Dc2,
                Dc3 = dm.Dc3,
                Dc4 = dm.Dc4,
                Dc5 = dm.Dc5,
                MargenVenta = dm.MargenVenta,
                MargenProducto = dm.MargenProducto,
                MargenLiquidacion = dm.MargenLiquidacion,
                ImpoConsumo = dm.ImpoConsumo,
                PrefijoIvaCompra = dm.PrefijoIvaCompra,
                ValorIvaCompra = dm.ValorIvaCompra,
                ValorIvaVenta = dm.ValorIvaVenta,
                PrefijoIvaVenta = dm.PrefijoIvaVenta,
                PrecioPublicoReal = dm.PrecioPublicoReal,
                TipoLiquidacionId = dm.TipoLiquidacionId,
                IvaVentaId = dm.IvaVentaId,
                IvaCompraId = dm.IvaCompraId
            };
        }

        public static ZClienteDb ClienteMovilToClienteZ(ClienteMovil cliente)
        {
            return new ZClienteDb
            {
                ClienteId = 1,
                NoIdentificacion = cliente.NoIdentificacion,
                NombreCompleto = cliente.NombreCompleto,
                PrimerNombre = cliente.PrimerNombre,
                PrimerApellido = cliente.PrimerApellido,
                SegundoNombre = cliente.SegundoNombre,
                SegundoApellido = cliente.SegundoApellido,
                TipoDocumentoId = cliente.TipoDocumento,
                DepartamentoId = cliente.DepartamentoId,
                CiudadId = cliente.CiudadId,
                BarrioId = cliente.BarrioId,
                TipoContribuyenteId = cliente.TipoContribuyenteId,
                RegimenId = cliente.RegimenId,
                CanalId = cliente.CanalId,
                ListaId = cliente.ListaId,
                TipoPersonaId = cliente.TipoPersonaId,
                Alias = cliente.Alias,
                FechaNacimiento = cliente.FechaNacimiento ?? DateTime.MinValue.Date,
                AplicaDpc = cliente.AplicaDpc,
                Direccion = cliente.Direccion,
                Email = cliente.Email,
                Jornada = (byte)cliente.Jornada,
                Telefono = cliente.Telefono,
                UsaDatos = cliente.UsaDatos
            };
        }

        public static ClienteMovil ClienteNuevoToClienteMovil(ClientesNuevosDb cliente)
        {
            return new ClienteMovil
            {
                ClienteId = 0,
                TipoDocumento = cliente.TipoDocumento,
                NoIdentificacion = cliente.NoIdentificacion,
                NombreCompleto = cliente.NombreCompleto,
                PrimerNombre = cliente.PrimerNombre,
                PrimerApellido = cliente.PrimerApellido,
                SegundoNombre = cliente.SegundoNombre,
                SegundoApellido = cliente.SegundoApellido,
                Direccion = cliente.Direccion,
                Telefono = cliente.Telefono,
                Email = cliente.Email,
                PaisId = 1,
                DepartamentoId = cliente.DepartamentoId,
                CiudadId = cliente.CiudadId,
                BarrioId = cliente.BarrioId,
                FechaNacimiento = cliente.FechaNacimiento,
                TipoPersonaId = cliente.TipoPersonaId,
                RegimenId = cliente.RegimenId,
                TipoContribuyenteId = cliente.TipoContribuyenteId,
                FechaSistema = DateTime.Now,
                AplicaDpc = cliente.AplicaDpc,
                UsaDatos = cliente.UsaDatos,
                TipoClienteId = cliente.TipoClienteId,
                Jornada = cliente.Jornada,
                Alias = cliente.Alias,
                Procesado = cliente.Procesado,
                RutaId = cliente.RutaId,
                ListaId = cliente.ListaId,
                CiudadExpedicionId = cliente.CiudadExpedicionId,
                CanalId = cliente.CanalId,
                FechaInicioLista = cliente.FechaInicioLista,
                FechaFinLista = cliente.FechaFinLista,
                FechaFinCanal = cliente.FechaFinCanal,
                FechaInicioCanal = cliente.FechaInicioCanal,
                ParametrosEmpresariales = ParamsEmpresa.GetParams()
            };
        }

        public static ClienteMovil ClienteZToClienteMovil(List<ZClienteDb> clienteZ)
        {
            return clienteZ.Select(x => new ClienteMovil
            {
                ClienteId = x.ClienteId,
                NoIdentificacion = x.NoIdentificacion,
                NombreCompleto = x.NombreCompleto,
                PrimerNombre = x.PrimerNombre,
                PrimerApellido = x.PrimerApellido,
                SegundoNombre = x.SegundoNombre,
                SegundoApellido = x.SegundoApellido,
                TipoDocumento = x.TipoDocumentoId,
                DepartamentoId = x.DepartamentoId,
                CiudadId = x.CiudadId,
                BarrioId = x.BarrioId,
                TipoContribuyenteId = x.TipoContribuyenteId,
                RegimenId = x.RegimenId,
                CanalId = x.CanalId,
                ListaId = x.ListaId,
                TipoPersonaId = x.TipoPersonaId,
                Alias = x.Alias,
                FechaNacimiento = x.FechaNacimiento,
                AplicaDpc = x.AplicaDpc,
                Direccion = x.Direccion,
                Email = x.Email,
                Jornada = x.Jornada,
                Telefono = x.Telefono,
                UsaDatos = x.UsaDatos
            }).FirstOrDefault();
        }

        public static List<UsuarioMovil> ListClienteDbToClienteMovil(List<UsuarioDb> uDb)
        {
            return uDb.Select(x => new UsuarioMovil
            {
                UsuarioId = x.UsuarioId,
                Contrasena = x.Contrasena,
                NombreUsuario = x.NombreUsuario
            }).ToList();
        }

        public static ClienteDb ClienteMovilToClienteDb(ClienteMovil cm)
        {
            return new ClienteDb
            {
                ClienteId = cm.ClienteId ?? 0,
                TipoDocumento = cm.TipoDocumento,
                NoIdentificacion = cm.NoIdentificacion,
                NombreCompleto = cm.NombreCompleto,
                PrimerNombre = cm.PrimerNombre,
                PrimerApellido = cm.PrimerApellido,
                SegundoNombre = cm.SegundoNombre,
                SegundoApellido = cm.SegundoApellido,
                Direccion = cm.Direccion,
                Telefono = cm.Telefono,
                Email = cm.Email,
                PaisId = 1,
                DepartamentoId = cm.DepartamentoId,
                CiudadId = cm.CiudadId,
                BarrioId = cm.BarrioId,
                FechaNacimiento = cm.FechaNacimiento,
                TipoPersonaId = cm.TipoPersonaId,
                RegimenId = cm.RegimenId,
                TipoContribuyenteId = cm.TipoContribuyenteId,
                FechaSistema = DateTime.Now,
                AplicaDpc = cm.AplicaDpc,
                UsaDatos = cm.UsaDatos,
                TipoClienteId = cm.TipoClienteId,
                Jornada = cm.Jornada,
                Alias = cm.Alias,
                Procesado = cm.Procesado,
                RutaId = cm.RutaId,
                ListaId = cm.ListaId,
                CiudadExpedicionId = cm.CiudadExpedicionId,
                CanalId = cm.CanalId,
                FechaInicioLista = cm.FechaInicioLista,
                FechaFinLista = cm.FechaFinLista,
                FechaFinCanal = cm.FechaFinCanal,
                FechaInicioCanal = cm.FechaInicioCanal
            };
        }

        public static ClienteMovil ClienteZToClienteMovil(ZClienteDb clienteZ, int idCliente)
        {
            return new ClienteMovil
            {
                ClienteId = idCliente,
                TipoDocumento = clienteZ.TipoDocumentoId,
                NoIdentificacion = clienteZ.NoIdentificacion,
                NombreCompleto = clienteZ.NombreCompleto,
                PrimerNombre = clienteZ.PrimerNombre,
                PrimerApellido = clienteZ.PrimerApellido,
                SegundoNombre = clienteZ.SegundoNombre,
                SegundoApellido = clienteZ.SegundoApellido,
                Direccion = clienteZ.Direccion,
                Telefono = clienteZ.Telefono,
                Email = clienteZ.Email,
                PaisId = 1,
                DepartamentoId = clienteZ.DepartamentoId,
                CiudadId = clienteZ.CiudadId,
                BarrioId = clienteZ.BarrioId,
                FechaNacimiento = clienteZ.FechaNacimiento,
                TipoPersonaId = clienteZ.TipoPersonaId,
                RegimenId = clienteZ.RegimenId,
                TipoContribuyenteId = clienteZ.TipoContribuyenteId,
                FechaSistema = DateTime.Now,
                AplicaDpc = clienteZ.AplicaDpc,
                UsaDatos = clienteZ.UsaDatos,
                TipoClienteId = clienteZ.TipoClienteId,
                Jornada = clienteZ.Jornada,
                Alias = clienteZ.Alias,
                Procesado = false,
                RutaId = clienteZ.IdRuta,
                ListaId = null,
                CanalId = null,
                CiudadExpedicionId = clienteZ.CiudadExpedicionId,
                FechaInicioCanal = null,
                FechaFinCanal = null,
                FechaInicioLista = null,
                FechaFinLista = null,
                ParametrosEmpresariales = ParamsEmpresa.GetParams()
            };
        }

        public static ClientesNuevosDb ClienteZToClienteNuevo(ZClienteDb clienteZ)
        {
            return new ClientesNuevosDb
            {
                TipoDocumento = clienteZ.TipoDocumentoId,
                NoIdentificacion = clienteZ.NoIdentificacion,
                NombreCompleto = GetNombreCompleto(clienteZ),
                PrimerNombre = clienteZ.PrimerNombre,
                SegundoNombre = clienteZ.SegundoNombre,
                PrimerApellido = clienteZ.PrimerApellido,
                SegundoApellido = clienteZ.SegundoApellido,
                Direccion = clienteZ.Direccion,
                Telefono = clienteZ.Telefono,
                Email = clienteZ.Email,
                PaisId = 1,
                DepartamentoId = clienteZ.DepartamentoId,
                CiudadId = clienteZ.CiudadId,
                BarrioId = clienteZ.BarrioId,
                FechaNacimiento = clienteZ.FechaNacimiento,
                TipoPersonaId = clienteZ.TipoPersonaId,
                RegimenId = clienteZ.RegimenId,
                TipoContribuyenteId = clienteZ.TipoContribuyenteId,
                FechaSistema = DateTime.Now,
                AplicaDpc = clienteZ.AplicaDpc,
                UsaDatos = clienteZ.UsaDatos,
                TipoClienteId = clienteZ.TipoClienteId,
                Jornada = clienteZ.Jornada,
                Alias = clienteZ.Alias,
                Procesado = false,
                RutaId = clienteZ.IdRuta,
                ListaId = null,
                CanalId = null,
                CiudadExpedicionId = clienteZ.CiudadExpedicionId,
                FechaInicioCanal = null,
                FechaFinCanal = null,
                FechaInicioLista = null,
                FechaFinLista = null
            };
        }

        private static string GetNombreCompleto(ZClienteDb cliente)
        {
            var nombres = cliente.PrimerNombre + " " + cliente.SegundoNombre;
            var apellidos = cliente.PrimerApellido + " " + cliente.SegundoApellido;
            var nombreCompleto = nombres.Trim().ToUpper() + " " + apellidos.Trim().ToUpper();

            return nombreCompleto;
        }

        public static ClienteDb ClienteZToClienteDb(ZClienteDb clienteZ)
        {
            return new ClienteDb
            {
                TipoDocumento = clienteZ.TipoDocumentoId,
                NombreCompleto = clienteZ.NombreCompleto,
                PrimerNombre = clienteZ.PrimerNombre,
                PrimerApellido = clienteZ.PrimerApellido,
                SegundoNombre = clienteZ.SegundoNombre,
                SegundoApellido = clienteZ.SegundoApellido,
                Direccion = clienteZ.Direccion,
                Telefono = clienteZ.Telefono,
                Email = clienteZ.Email,
                PaisId = 1,
                DepartamentoId = clienteZ.DepartamentoId,
                CiudadId = clienteZ.CiudadId,
                BarrioId = clienteZ.BarrioId,
                FechaNacimiento = clienteZ.FechaNacimiento,
                TipoPersonaId = clienteZ.TipoPersonaId,
                RegimenId = clienteZ.RegimenId,
                TipoContribuyenteId = clienteZ.TipoContribuyenteId,
                FechaSistema = DateTime.Now,
                AplicaDpc = clienteZ.AplicaDpc,
                UsaDatos = clienteZ.UsaDatos,
                TipoClienteId = clienteZ.TipoClienteId,
                Jornada = clienteZ.Jornada,
                Alias = clienteZ.Alias,
                Procesado = false
            };
        }

        public static ParametrizarMovil paramsDbToParamsMovil(ParametrizarDb pDb)
        {
            return new ParametrizarMovil
            {
                Id = pDb.Id,
                Servidor = pDb.Servidor,
                IdVendedor = pDb.IdVendedor,
                Host = pDb.HostApl,
                HostLocal = pDb.HostLocal,
                IdEquipo = pDb.IdEquipo,
                Password = pDb.Password,
                RecordarPassword = pDb.RecordarPassword,
                NombreDeUsuario = pDb.NombreUsuario,
                Imei = pDb.Imei,
                SucursalId = pDb.SucursalId,
                CentroDeCostoId = pDb.CentroDeCostoId,
                EmpresaId = pDb.EmpresaId,
                BodegaId = pDb.BodegaId,
                AnimacionClientes = pDb.AnimacionClientes,
                AnimacionConfiguracion = pDb.AnimacionConfiguracion,
                AnimacionHistorico = pDb.AnimacionHistorico,
                AnimacionInformacionVendedor = pDb.AnimacionInformacionVendedor,
                AnimacionMetas = pDb.AnimacionMetas,
                AnimacionPedidos = pDb.AnimacionPedidos,
                AnimacionRutas = pDb.AnimacionRutas,
                GpsServiceStarted = pDb.GpsServiceStarted,
                TiempoActualizacionGps = pDb.TiempoActualizacionGps,
                ExigeOrden = pDb.ExigeOrden,
                ValorMinimoFactura = pDb.ValorMinimoFactura,
                ValorMinimoPedido = pDb.ValorMinimoPedido
            };
        }

        public static ParametrizarDb ParamsMovilToParamsDb(ParametrizarMovil pMovil)
        {
            return new ParametrizarDb
            {
                Id = pMovil.Id,
                Servidor = pMovil.Servidor,
                IdVendedor = pMovil.IdVendedor,
                HostApl = pMovil.Host,
                HostLocal = pMovil.HostLocal,
                IdEquipo = pMovil.IdEquipo,
                Password = pMovil.Password,
                RecordarPassword = pMovil.RecordarPassword,
                Imei = pMovil.Imei,
                NombreUsuario = pMovil.NombreDeUsuario,
                SucursalId = pMovil.SucursalId,
                CentroDeCostoId = pMovil.CentroDeCostoId,
                EmpresaId = pMovil.EmpresaId,
                BodegaId = pMovil.BodegaId,
                AnimacionClientes = pMovil.AnimacionClientes,
                AnimacionConfiguracion = pMovil.AnimacionConfiguracion,
                AnimacionHistorico = pMovil.AnimacionHistorico,
                AnimacionInformacionVendedor = pMovil.AnimacionInformacionVendedor,
                AnimacionMetas = pMovil.AnimacionMetas,
                AnimacionPedidos = pMovil.AnimacionPedidos,
                AnimacionRutas = pMovil.AnimacionRutas,
                GpsServiceStarted = pMovil.GpsServiceStarted,
                TiempoActualizacionGps = pMovil.TiempoActualizacionGps,
                ExigeOrden = pMovil.ExigeOrden,
                ValorMinimoFactura = pMovil.ValorMinimoFactura,
                ValorMinimoPedido = pMovil.ValorMinimoPedido
            };
        }

        public static GlobalInfo GInfoDbToGInfoMovil(GlobalInfoDb gInfoDb)
        {
            return new GlobalInfo
            {
                SucursalId = gInfoDb.SucursalId,
                CentroDeCostoId = gInfoDb.CentroDeCostoId,
                EmpresaId = gInfoDb.EmpresaId,
                BodegaId = gInfoDb.BodegaId
            };
        }

        public static List<UsuarioDb> MovilUserToDbUser(List<UsuarioMovil> usuarios)
        {
            var dbUsers = usuarios.Select(x => new UsuarioDb
            {
                UsuarioId = x.UsuarioId,
                Contrasena = x.Contrasena,
                NombreUsuario = x.NombreUsuario
            }).ToList();

            return dbUsers;
        }

        public static UsuarioMovil UserDbToUserMovil(UsuarioDb user)
        {
            var movilUser = new UsuarioMovil
            {
                UsuarioId = user.UsuarioId,
                Contrasena = user.Contrasena,
                NombreUsuario = user.NombreUsuario
            };

            return movilUser;
        }

        public static ParametrizarCajaDb PCajaMovilToPCajaDb(ParametrizarCajaMovil pCajaMovil)
        {
            var dbCajaParams = new ParametrizarCajaDb
            {
                EquipoId = pCajaMovil.EquipoId,
                BodegaId = pCajaMovil.BodegaId,
                SucursalId = pCajaMovil.SucursalId,
                CentroDeCostoId = pCajaMovil.CentroDeCostoId
            };

            return dbCajaParams;
        }

        public static ParametrizarCajaMovil PCajaDbToPCajaMovil(ParametrizarCajaDb pCajaDb)
        {
            var dbCajaParams = new ParametrizarCajaMovil
            {
                Id = pCajaDb.Id,
                EquipoId = pCajaDb.EquipoId,
                BodegaId = pCajaDb.BodegaId,
                SucursalId = pCajaDb.SucursalId,
                CentroDeCostoId = pCajaDb.CentroDeCostoId,
                EmpresaId = pCajaDb.EmpresaId
            };

            return dbCajaParams;
        }

        public static VendedorDb VendedorMovilToVendedorDb(VendedorMovil vMovil)
        {
            return new VendedorDb
            {
                PersonaId = vMovil.VendedorId,
                NombreCompleto = vMovil.NombreCompleto,
                NoIdentificacion = vMovil.NoIdentificacion
            };
        }

        public static ClientesVisitadosDb VisitadosMovilToVisitadosDb(ClientesVisitadosMovil cvm)
        {
            return new ClientesVisitadosDb
            {
                IdCliente = cvm.IdCliente ?? 0,
                IdMotivo = cvm.IdMotivo,
                IdPedido = cvm.IdPedido,
                IdVendedor = cvm.IdVendedor,
                IdRuta = cvm.IdRuta,
                Observacion = cvm.Observacion,
                FechaVisita = cvm.FechaVisita,
                NoIdentificacionCliente = cvm.NoIdentificacionCliente,
                SubidoAServidor = cvm.SubidoAServidor,
                Latitud = cvm.Latitud,
                Longitud = cvm.Longitud
            };
        }

        public static List<ClientesVisitadosDb> ListaVisitadosMovilToVisitadosDb(List<ClientesVisitadosMovil> cvm)
        {
            return cvm.Select(x => new ClientesVisitadosDb
            {
                Id = x.Id,
                NoIdentificacionCliente = x.NoIdentificacionCliente,
                IdCliente = x.IdCliente ?? 0,
                IdMotivo = x.IdMotivo,
                IdPedido = x.IdPedido,
                IdRuta = x.IdRuta,
                Observacion = x.Observacion,
                FechaVisita = x.FechaVisita,
                Latitud = x.Latitud,
                Longitud = x.Longitud
            }).ToList();
        }

        public static List<ClienteMovil> ListaVisitadosDbToClienteMovil(List<ClientesVisitadosDb> cv)
        {
            return cv.Select(x => new ClienteMovil
            {
                ClienteId = x.IdCliente,
                NoIdentificacion = x.NoIdentificacionCliente
            }).ToList();
        }

        public static List<ClientesRutasMovil> ListaVisitadosDbToClientesRutaMovil(List<ClientesVisitadosDb> cv)
        {
            return cv.Select(x => new ClientesRutasMovil
            {
                ClienteId = x.IdCliente
            }).ToList();
        }

        public static ClientesVisitadosMovil VisitadosDbToVisitadosMovil(ClientesVisitadosDb cvdb)
        {
            return new ClientesVisitadosMovil
            {
                Id = cvdb.Id,
                NoIdentificacionCliente = cvdb.NoIdentificacionCliente,
                IdCliente = cvdb.IdCliente,
                IdMotivo = cvdb.IdMotivo,
                IdPedido = cvdb.IdPedido,
                IdVendedor = cvdb.IdVendedor,
                IdRuta = cvdb.IdRuta,
                Observacion = cvdb.Observacion,
                FechaVisita = cvdb.FechaVisita,
                Latitud = cvdb.Latitud,
                Longitud = cvdb.Longitud
            };
        }

        public static List<ClientesVisitadosMovil> ListaVisitadosDbToVisitadosMovil(List<ClientesVisitadosDb> cvm)
        {
            return cvm.Select(x => new ClientesVisitadosMovil
            {
                Id = x.Id,
                NoIdentificacionCliente = x.NoIdentificacionCliente,
                IdCliente = x.IdCliente,
                IdMotivo = x.IdMotivo,
                IdPedido = x.IdPedido,
                IdRuta = x.IdRuta,
                IdVendedor = x.IdVendedor,
                Observacion = x.Observacion,
                FechaVisita = x.FechaVisita,
                Latitud = x.Latitud,
                Longitud = x.Longitud
            }).ToList();
        }

        public static ClientesRutasDb CRutaMovilToCRutaDb(ClientesRutasMovil registro)
        {
            return new ClientesRutasDb
            {
                ClienteId = registro.ClienteId,
                RutaId = registro.RutaId,
                Orden = registro.Orden
            };
        }

        public static List<ProductoMovil> ListaProductosDbToProductosMovil(List<ProductoDb> productosDb)
        {
            return productosDb.Select(x => new ProductoMovil
            {
                IdProducto = x.IdProducto,
                DescripcionCorta = x.DescripcionCorta,
                DescripcionLarga = x.DescripcionLarga,
                IdFamilia1 = x.IdFamilia1,
                IdFamilia2 = x.IdFamilia2,
                IdFamilia3 = x.IdFamilia3,
                IdFamilia4 = x.IdFamilia4,
                IdFamilia5 = x.IdFamilia5,
                ProveedorId = x.ProveedorId,
                MarcaId = x.MarcaId,
                CasaComercialId = x.CasaComercialId,
                Existencias = x.Existencias,
                PrecioCosto = x.PrecioCosto,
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
                IvaCompraId = x.IvaCompraId,
                IvaVentaId = x.IvaVentaId,
                EsCombo = x.EsCombo,
                Embalaje = x.Embalaje,
                ImpoConsumo = x.ImpoConsumo,
                VenderXPeso = x.VenderXPeso,
                VenderXFraccion = x.VenderXFraccion,
                NoManejaInventario = x.NoManejaInventario,
                TieneLote = x.TieneLote,
                TieneSerial = x.TieneSerial,
                EsServicio = x.EsServicio,
                EsProduccion = x.EsProduccion,
                EsConcesion = x.EsConcesion,
                EsObsequio = x.EsObsequio,
                PerteneceAsociacion = x.PerteneceAsociacion,
                ProductoWeb = x.ProductoWeb,
                EsBolsa = x.EsBolsa,
                EsAlterno = x.EsAlterno,
                EsAncheta = x.EsAncheta,
                Interno = x.Interno,
                NombreProveedor = x.NombreProveedor
            }).ToList();
        }

        public static ProductoMovil ProductoDbToProductoMovil(ProductoDb productoDb)
        {
            return new ProductoMovil
            {
                IdProducto = productoDb.IdProducto,
                DescripcionCorta = productoDb.DescripcionCorta,
                DescripcionLarga = productoDb.DescripcionLarga,
                IdFamilia1 = productoDb.IdFamilia1,
                IdFamilia2 = productoDb.IdFamilia2,
                IdFamilia3 = productoDb.IdFamilia3,
                IdFamilia4 = productoDb.IdFamilia4,
                IdFamilia5 = productoDb.IdFamilia5,
                ProveedorId = productoDb.ProveedorId,
                MarcaId = productoDb.MarcaId,
                CasaComercialId = productoDb.CasaComercialId,
                Existencias = productoDb.Existencias,
                PrecioCosto = productoDb.PrecioCosto,
                PrecioPublico1 = productoDb.PrecioPublico1,
                PrecioPublico2 = productoDb.PrecioPublico2,
                PrecioPublico3 = productoDb.PrecioPublico3,
                PrecioPublico4 = productoDb.PrecioPublico4,
                Cantidad1 = productoDb.Cantidad1,
                Cantidad2 = productoDb.Cantidad2,
                Cantidad3 = productoDb.Cantidad3,
                Cantidad4 = productoDb.Cantidad4,
                Utilidad1 = productoDb.Utilidad1,
                Utilidad2 = productoDb.Utilidad2,
                Utilidad3 = productoDb.Utilidad3,
                Utilidad4 = productoDb.Utilidad4,
                Dc1 = productoDb.Dc1,
                Dc2 = productoDb.Dc2,
                Dc3 = productoDb.Dc3,
                Dc4 = productoDb.Dc4,
                Dc5 = productoDb.Dc5,
                Df1 = productoDb.Df1,
                Df2 = productoDb.Df2,
                Df3 = productoDb.Df3,
                Df4 = productoDb.Df4,
                Df5 = productoDb.Df5,
                IvaCompraId = productoDb.IvaCompraId,
                IvaVentaId = productoDb.IvaVentaId,
                EsCombo = productoDb.EsCombo,
                Embalaje = productoDb.Embalaje,
                ImpoConsumo = productoDb.ImpoConsumo,
                VenderXPeso = productoDb.VenderXPeso,
                VenderXFraccion = productoDb.VenderXFraccion,
                NoManejaInventario = productoDb.NoManejaInventario,
                TieneLote = productoDb.TieneLote,
                TieneSerial = productoDb.TieneSerial,
                EsServicio = productoDb.EsServicio,
                EsProduccion = productoDb.EsProduccion,
                EsConcesion = productoDb.EsConcesion,
                EsObsequio = productoDb.EsObsequio,
                PerteneceAsociacion = productoDb.PerteneceAsociacion,
                ProductoWeb = productoDb.ProductoWeb,
                EsBolsa = productoDb.EsBolsa,
                EsAlterno = productoDb.EsAlterno,
                EsAncheta = productoDb.EsAncheta,
                Interno = productoDb.Interno,
                NombreProveedor = productoDb.NombreProveedor
            };
        }

        public static List<PedidoComboDb> PComboZtoPComboDb(List<ZPedidoComboDb> listaPCombo)
        {
            return listaPCombo.Select(x => new PedidoComboDb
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
                NoPedido = x.NoPedido
            }).ToList();
        }

        #region Ubicacion

        public static List<CiudadDb> CiudadMovilToCiudadDb(List<CiudadMovil> lc)
        {
            return lc.Select(x => new CiudadDb
            {
                Descripcion = x.Descripcion,
                CiudadId = x.CiudadId,
                DepartamentoId = x.DepartamentoId
            }).ToList();
        }

        public static List<DepartamentoDb> DepartamentoMovilToDepartamentoDb(List<DepartamentoMovil> ld)
        {
            return ld.Select(x => new DepartamentoDb
            {
                Descripcion = x.Descripcion,
                DepartamentoId = x.DepartamentoId,
                PaisId = x.PaisId
            }).ToList();
        }

        public static List<BarrioDb> DepartamentoMovilToDepartamentoDb(List<BarrioMovil> lb)
        {
            return lb.Select(x => new BarrioDb
            {
                Descripcion = x.Descripcion,
                CiudadId = x.CiudadId,
                BarrioId = x.BarrioId
            }).ToList();
        }

        #endregion

        #region Motivos

        public static List<MotivoDb> DepartamentoMovilToDepartamentoDb(List<MotivoMovil> ld)
        {
            return ld.Select(x => new MotivoDb
            {
                Descripcion = x.Descripcion,
                Estado = x.Estado,
                MotivoId = x.MotivoId
            }).ToList();
        }

        public static List<ZPedidoComboDb> PedidoComboDbToZPedidoComboDb(List<PedidoComboDb> pCombo, string noPedido, int idDetalleZ)
        {
            return pCombo.Select(x => new ZPedidoComboDb
            {
                Id = idDetalleZ,
                NoPedido = noPedido,
                ProductoId = x.ProductoId,
                ProductoComboId = x.ProductoComboId,
                ValorIvaVenta = x.ValorIvaVenta,
                PrefijoIvaVenta = x.PrefijoIvaVenta,
                ValorIvaCompra = x.ValorIvaCompra,
                PrefijoIvaCompra = x.PrefijoIvaCompra,
                Cantidad = x.Cantidad,
                PrecioCosto = x.PrecioCosto,
                PrecioCostoPromedio = x.PrecioCosto,
                PrecioPublico = x.PrecioPublico
            }).ToList();
        }

        public static ClienteMovil TransformarCliente(ClientesNuevosDb c)
        {
            return new ClienteMovil
            {
                NoIdentificacion = c.NoIdentificacion,
                TipoDocumento = c.TipoDocumento,
                NombreCompleto = c.NombreCompleto,
                PrimerNombre = c.PrimerNombre,
                PrimerApellido = c.PrimerApellido,
                SegundoNombre = c.SegundoNombre,
                SegundoApellido = c.SegundoApellido,
                Direccion = c.Direccion,
                TipoPersonaId = c.TipoPersonaId,
                RegimenId = c.RegimenId,
                TipoContribuyenteId = c.TipoContribuyenteId,
                Alias = c.Alias,
                RutaId = c.RutaId,
                ListaId = c.ListaId,
                FechaNacimiento = c.FechaNacimiento,
                BarrioId = c.BarrioId,
                CiudadId = c.CiudadId,
                CiudadExpedicionId = c.CiudadExpedicionId,
                DepartamentoId = c.DepartamentoId,
                CanalId = c.CanalId,
                PaisId = c.PaisId,
                Email = c.Email,
                Jornada = c.Jornada,
                UsaDatos = c.UsaDatos,
                AplicaDpc = true,
                Procesado = App.LocalData.Servidor,
                TipoClienteId = c.TipoClienteId,
                Telefono = c.Telefono,
                FechaSistema = c.FechaSistema,
                FechaInicioLista = null,
                FechaFinLista = null,
                FechaInicioCanal = null,
                FechaFinCanal = null,
                NoParticipaEvento = false,
                ParametrosEmpresariales = ParamsEmpresa.GetParams()
            };
        }

        #endregion
    }
}
