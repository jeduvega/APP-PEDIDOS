using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels.Enums
{
    public enum TipoTabla : byte
    {
        Empresa = 1,
        // Empresa*, Sucursal*, Bodegas*, Equipos* - Parametrizar Cajas-perfil de impresion ( es un combo )*, ValoresPermitidos*,  

        Personas = 2,
        // TipoDeDocumento *, Pais*, Departamento*, Ciudades*, Barrios*, profesiones, tipo cliente, frecuencia,  estadocivil

        Contabilidad = 3,
        //  Ivas*, regimen*, tipo contribuyente*, retenciones* , motivos *, centro de costo*, entidades*, resoluciones*

        Productos = 4,
        // Familia1* ,Familia2* ,Familia3* ,Familia4*,Familia5*, CasaComercial*, Marca*, unidad de medida*, color*, talla*, 

        Basicos = 5
        //balanzas*, 
    }
}
