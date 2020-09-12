using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pedidos.Model.AppModels.Combos
{
    public class AppCombos
    {
        public List<RegimenMovil> ComboRegimen { get; set; }
        public List<ContribuyenteMovil> ComboContribuyente { get; set; }
        public List<CiudadMovil> ComboCiudad { get; set; }
        public List<DepartamentoMovil> ComboDepartamento { get; set; }
        public List<BarrioMovil> ComboBarrio { get; set; }
        public List<TipoDocumentoMovil> ComboDocumento { get; set; }
        public List<RutaMovil> ComboRuta { get; set; }
    }
}
