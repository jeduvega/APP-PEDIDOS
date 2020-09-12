using Pedidos.Model.AppModels.Enums;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Pedidos.Tools;
using Pedidos.LocalServices;

namespace Pedidos.Model.AppModels
{
    public class ClienteMovil
    {
        public bool AplicaDpc { get; set; }
        public bool UsaDatos { get; set; }
        public short? ListaId { get; set; }
        public short? CanalId { get; set; }
        public byte? TipoClienteId { get; set; }
        public byte Jornada { get; set; }
        public string Alias { get; set; }
        public bool Procesado { get; set; }
        public DateTime? FechaInicioCanal { get; set; }
        public DateTime? FechaFinCanal { get; set; }
        public DateTime? FechaInicioLista { get; set; }
        public DateTime? FechaFinLista { get; set; }
        public DateTime FechaSistema { get; set; }

        //Campos de Persona
        public int? ClienteId { get; set; }
        public byte TipoDocumento { get; set; }
        public string NoIdentificacion { get; set; }
        public string NombreCompleto { get; set; }
        public string PrimerNombre { get; set; }
        public string PrimerApellido { get; set; }
        public string SegundoNombre { get; set; }
        public string SegundoApellido { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public short PaisId { get; set; }
        public short DepartamentoId { get; set; }
        public short CiudadId { get; set; }
        public short? BarrioId { get; set; }
        public short CiudadExpedicionId { get; set; }

        public byte TipoPersonaId { get; set; }
        public byte RegimenId { get; set; }
        public byte TipoContribuyenteId { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public short RutaId { get; set; }
        public bool Visitado { get; set; }
        public bool NoParticipaEvento { get; set; }

        //Datos empresariales
        public ParamsEmpresa ParametrosEmpresariales { get; set; }

        //View Data
        public string ShowId => $"DI: {NoIdentificacion}";
        public string ShowVisited => Visitado ? "Visitado" : "Pendiente";

        //private bool ClienteVisitado(string noIdentficacion, int? idC)
        //{
        //    try
        //    {
        //        var repo = new ClientesVisitadosLocalService();
        //        var visitado = repo.GetVisitado(noIdentficacion, idC);
        //        return visitado;
        //    }
        //    catch (Exception ex)
        //    {
        //        return false;
        //        //ignored
        //    }

        //}
    }
}
