using Pedidos.Model.AppModels;
using Pedidos.View.CustomCellsTemplate.Productos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Pedidos.View.CustomCellsTemplate
{
    public class NoStockListTemplateSelector : DataTemplateSelector
    {
        public DataTemplate NoComboTemplate { get; set; }
        public DataTemplate ComboTemplate { get; set; }

        public NoStockListTemplateSelector()
        {
            NoComboTemplate = new DataTemplate(typeof(ProductoSinExistenciaSinComboListCell));
            ComboTemplate = new DataTemplate(typeof(ProductoSinExistenciaConComboListCell));
        }

        protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
        {
            return ((ProductosSinExistencia)item).ProductoId > 0 ? ComboTemplate : NoComboTemplate;
        }
    }
}
