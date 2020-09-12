using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace Pedidos.Model.DBMovil.Temporal
{
    public class ZClienteDb
    {
        [PrimaryKey, AutoIncrement]
        public int ClienteId { get; set; }
        public byte TipoDocumentoId { get; set; }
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
        public DateTime FechaNacimiento { get; set; }
        public byte TipoPersonaId { get; set; }
        public byte RegimenId { get; set; }
        public byte TipoContribuyenteId { get; set; }
        public bool AplicaDpc { get; set; }
        public bool UsaDatos { get; set; }
        public short? CanalId { get; set; }
        public byte Estado { get; set; }
        public byte? TipoClienteId { get; set; }
        public short? ListaId { get; set; }
        public byte Jornada { get; set; }
        public string Alias { get; set; }
        public short IdRuta { get; set; }

        public static ZClienteDb NuevaInstancia()
        {
            return new ZClienteDb
            {
                TipoDocumentoId = 0,
                NoIdentificacion = "",
                NombreCompleto = "",
                PrimerNombre = "",
                PrimerApellido = "",
                SegundoNombre = "",
                SegundoApellido = "",
                Direccion = "",
                Telefono = "",
                Email = "",
                PaisId = 1,
                DepartamentoId = 0,
                CiudadId = 0,
                BarrioId = 0,
                CiudadExpedicionId = 0,
                FechaNacimiento = DateTime.MinValue,
                TipoPersonaId = 1,
                RegimenId = 0,
                TipoContribuyenteId = 0,
                AplicaDpc = true,
                UsaDatos = false,
                CanalId = 0,
                Estado = 1,
                ListaId = 0,
                Jornada = 0,
                Alias = "",
                IdRuta = 0,
                TipoClienteId = 1
            };
        }
    }
}
