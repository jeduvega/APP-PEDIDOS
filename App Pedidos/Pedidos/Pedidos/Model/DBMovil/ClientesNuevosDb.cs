using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Tools;
using SQLite;

namespace Pedidos.Model.DBMovil
{
    public class ClientesNuevosDb
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public byte TipoDocumento { get; set; }
        public string NoIdentificacion { get; set; }
        public string NombreCompleto { get; set; }
        public string PrimerNombre { get; set; }
        public string SegundoNombre { get; set; }
        public string PrimerApellido { get; set; }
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
        public DateTime FechaSistema { get; set; }
        public short RutaId { get; set; }

        public bool AplicaDpc { get; set; }
        public bool UsaDatos { get; set; }
        public short? CanalId { get; set; }
        public DateTime? FechaInicioCanal { get; set; }
        public DateTime? FechaFinCanal { get; set; }
        public short? ListaId { get; set; }
        public DateTime? FechaInicioLista { get; set; }
        public DateTime? FechaFinLista { get; set; }
        public byte? TipoClienteId { get; set; }
        public byte Jornada { get; set; }
        public string Alias { get; set; }
        public bool Procesado { get; set; }

        [Ignore]
        public ParamsEmpresa Params { get; set; }
    }
}
