using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;
using Prism.Navigation;
using Prism.Services;

namespace Pedidos.ViewModel
{
    public class LoadingPageViewModel : ViewModelBase
    {
        #region Variables Locales

        private INavigationService navigationService = null;
        private IPageDialogService pageDialogService = null;

        #endregion

        public LoadingPageViewModel(INavigationService navService, IPageDialogService dialogService)
        {
            this.navigationService = navService;
            this.pageDialogService = dialogService;
        }
    }
}
