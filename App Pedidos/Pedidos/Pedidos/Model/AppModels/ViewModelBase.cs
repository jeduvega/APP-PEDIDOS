using Prism.Mvvm;
using Prism.Navigation;

namespace Pedidos.Model.AppModels
{
    public class ViewModelBase : BindableBase, INavigatedAware
    {
        #region Metodos Virtuales para la Navegacion con Prism

        public virtual void OnNavigatedFrom(NavigationParameters parametros)
        {

        }

        public virtual void OnNavigatedTo(NavigationParameters parametros)
        {

        }

        public virtual void OnNavigatingTo(NavigationParameters parametros)
        {

        }

        #endregion
    }
}
