using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Pedidos.Interface.Android;
using Pedidos.Model.AppModels;
using Pedidos.Services;
using Pedidos.Tools.ComandosGlobales;
using Xamarin.Forms;

namespace Pedidos.ViewModel.Rutas
{
    public class RutaPageViewModel :ChangesNotification
    {
        #region Constructor

        public RutaPageViewModel()
        {
            //_rutasService = new RutasService(App.LocalData.Servidor);

            ListaRutas = new ObservableCollection<RutaMovil>();

            SearchCommand = new Command(obj =>
            {
                var result = _rutasList.Where(x => x.Descripcion.ToLower().Contains(obj.ToString().ToLower())).ToList();
                LoadClientes(result);
            });

            //Device.BeginInvokeOnMainThread(async () =>
            //{
            //    await LoadData();
            //});

            CargarLista();
        }
        #endregion

        #region Variables y propiedades

        // Variables
        private bool _isBusy;
        private int _nroItems;
        private List<RutaMovil> _rutasList;

        //Servicios
        private static RutasService _rutasService;

        private readonly RutaMovil _ruta = new RutaMovil();
        #endregion

        #region Variables para Binding

        #region CargarLista
        public ObservableCollection<RutaMovil> ListaRutas { get; set; }
        public bool IsBusy
        {
            get { return _isBusy; }
            set
            {
                _isBusy = value;
                OnPropertyChanged();
            }
        }

        //Mensaje para lista vacia
        private string _mensajeLista;
        private bool _msgVisibility;
        private bool _listVisibility;

        public string MensajeLista
        {
            get { return _mensajeLista; }
            set
            {
                if (_mensajeLista == value) return;

                _mensajeLista = value;
                OnPropertyChanged();
            }
        }

        public bool MsgVisibility
        {
            get { return _msgVisibility; }
            set
            {
                if (_msgVisibility == value) return;

                _msgVisibility = value;
                OnPropertyChanged();
            }
        }
        public bool ListVisibility
        {
            get { return _listVisibility; }
            set
            {
                if (_listVisibility == value) return;

                _listVisibility = value;
                OnPropertyChanged();
            }
        }

        #endregion

        #endregion

        #region Comandos

        // Cargar listas
        private DelegateCommandAsync _loadCommand;
        private DelegateCommandAsync _loadMoreCommand;
        private DelegateCommand _nuevoClienteCommand;

        public ICommand LoadCommand => _loadCommand ?? (_loadCommand = new DelegateCommandAsync(LoadCommandExecute));
        public ICommand LoadMoreItemsCommand => _loadMoreCommand ?? (_loadMoreCommand = new DelegateCommandAsync(LoadMoreCommandExecute));
        public ICommand SearchCommand { get; }

        #endregion

        #region Metodos

        #region Cargar Listas
        private async Task LoadCommandExecute()
        {
            await LoadData();
        }

        private async Task LoadMoreCommandExecute()
        {
            await LoadMoreData();
        }

        private void AddCliente(IEnumerable<RutaMovil> rutas)
        {
            foreach (var ruta in rutas)
            {
                ListaRutas.Add(ruta);
            }
        }

        private void LoadClientes(IEnumerable<RutaMovil> rutas)
        {
            ListaRutas.Clear();
            foreach (var item in rutas)
            {
                ListaRutas.Add(item);
            }
        }

        private async Task LoadData()
        {
            if (IsBusy) return;

            IsBusy = true;

            var rutas = new List<RutaMovil>();

            try
            {
                //if (!App.LocalData.Servidor)
                //{
                //    LoadClientes(rutas);
                //    ActualizarMensaje(rutas, false);
                //    return;
                //}

                rutas = await GetListaRutas(0);

                if (rutas == null)
                {
                    ActualizarMensaje(null);
                    return;
                }

                LoadClientes(rutas);
                _nroItems = rutas.Any() ? rutas.Min(x => x.RutaId) : _nroItems;
            }
            catch (Exception)
            {
                // ignored
            }

            _rutasList = ListaRutas.ToList();

            IsBusy = false;
            ActualizarMensaje(rutas);
        }

        private async Task LoadMoreData()
        {
            if (IsBusy) return;

            IsBusy = true;

            try
            {
                var rutas = await GetListaRutas(_nroItems);
                AddCliente(rutas);
                _nroItems = rutas.Any() ? rutas.Min(x => x.RutaId) : _nroItems;
            }
            catch (Exception)
            {
                // ignored
            }

            _rutasList = ListaRutas.ToList();

            IsBusy = false;
        }
        #endregion

        #region Nuevo Cliente

        #endregion

        #endregion

        #region Consulta a Base de Datos

        private static async Task<List<RutaMovil>> GetListaRutas(int criterio)
        {
            try
            {
                var actualDay = (int) DiasDeSemana.ConvertirDay(DateTime.Now.DayOfWeek);

                //var rutas = await _rutasService.CargarRutas(App.LocalData.IdVendedor, 0, criterio, 0);
                return null;
            }
            catch (Exception ex)
            {
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
                throw new Exception(ex.Message);

            }
        }

        private void ActualizarMensaje(List<RutaMovil> rutas, bool servidor = true)
        {
            if (servidor == false)
            {
                MsgVisibility = true;
                ListVisibility = !MsgVisibility;
                MensajeLista = "No es posible obtener esta informacion porque su modo de trabajo es Local.\n Cambie la configuracion \"Contexto de Trabajo\" de Local a Servidor para visualizar esta información.";
                return;
            }

            if (rutas == null)
            {
                MsgVisibility = true;
                ListVisibility = !MsgVisibility;
                MensajeLista = "No se pueden realizar pedidos el día de hoy porque no hay una ruta asignada.";
                return;
            }

            MsgVisibility = !rutas.Any();
            ListVisibility = !MsgVisibility;

            if (!rutas.Any())
            {
                MensajeLista = "No se ha registrado ningún pedido aún.";
            }
        }

        private async void CargarLista()
        {
            await LoadData();
        }
        #endregion
    }
}
