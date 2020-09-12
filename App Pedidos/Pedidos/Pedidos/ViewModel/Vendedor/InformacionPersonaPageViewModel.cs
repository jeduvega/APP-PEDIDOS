using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Model.AppModels;
using Pedidos.Sqlite;

namespace Pedidos.ViewModel.Vendedor
{
    public class InformacionPersonaPageViewModel : ChangesNotification
    {
        #region Constructor

        public InformacionPersonaPageViewModel()
        {
            CargarDatos();
        }

        #endregion

        #region Variables

        private string nombreCompleto;
        private string userName;
        private string password;

        #endregion

        #region Variables par binding

        public string NombreCompleto
        {
            get { return nombreCompleto; }
            set
            {
                nombreCompleto = value;
                OnPropertyChanged();
            }
        }

        public string Username
        {
            get { return userName; }
            set
            {
                userName = value;
                OnPropertyChanged();
            }
        }

        public string Password
        {
            get { return password; }
            set
            {
                password = value;
                OnPropertyChanged();
            }
        }

        #endregion

        #region Metodos

        public void CargarDatos()
        {
            //var vendedorData = GetDatos();

            //if (vendedorData == null) return;

            //nombreCompleto = vendedorData[0].NombreCompleto;
            //userName = vendedorData[0].Usuario;
            //password = vendedorData[0].Password;
        }

        #endregion
    }
}
