using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Pedidos.Interface.Android;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Model.AppModels.Metas;
using Pedidos.Services;
using Pedidos.ServidorServices;
using Pedidos.Sqlite;
using Pedidos.Tools;
using Pedidos.Tools.ComandosGlobales;
using Pedidos.View.Pedido;
using Xamarin.Forms;

namespace Pedidos.ViewModel.Metas
{
    class MetaDiariaPageViewModel : ChangesNotification
    {
        #region Constructor

        public MetaDiariaPageViewModel()
        {
            InicializarValores();

            SearchCommand = new Command(obj =>
            {
                var result = _listaMetas.Where(x => x.Descripcion.ToLower().Contains(obj.ToString().ToLower())).ToList();
                LoadMetas(result);
            });

            Device.BeginInvokeOnMainThread(async () =>
            {
                await LoadData();
            });
        }

        #endregion

        #region Variables

        public List<MetaMovil> ListaMetas { get; set; }

        // Variables
        private bool _isBusy;
        private int _nroItems;
        private List<MetaMovil> _listaMetas;
        private List<ItemsMetaMovil> _listaItemsMeta;
        public List<RutaMovil> ListaRutas;
        public MetasDiariasMovil MetasDiarias;

        //Servicios
        private static MetasDiariasServidorService _metasService;
        private static RutasService _rutasService;

        #endregion

        #region Bindings

        public bool IsBusy
        {
            get { return _isBusy; }
            set
            {
                _isBusy = value;
                OnPropertyChanged();
            }
        }

        //Binding para los labels
        private string _dia;

        //Mensaje para lista vacia
        private string _mensajeLista;
        private bool _msgVisibility;
        private bool _listVisibility;

        public string Dia
        {
            get { return _dia; }
            set
            {
                if (_dia == value) return;

                _dia = value;
                OnPropertyChanged();
            }
        }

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

        #region Comandos

        // Cargar listas
        private DelegateCommandAsync _loadCommand;
        private DelegateCommandAsync _loadMoreCommand;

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

        private void AddMeta(IEnumerable<MetaMovil> metas)
        {
            try
            {
                foreach (var meta in metas)
                {
                    ListaMetas.Add(meta);
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            
        }

        private void LoadMetas(IEnumerable<MetaMovil> metas)
        {
            try
            {
                ListaMetas.Clear();
                foreach (var meta in metas)
                {
                    ListaMetas.Add(meta);
                }
            }
            catch (Exception ex)
            {
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
            }

        }

        private async Task LoadData()
        {
            if (IsBusy) return;

            IsBusy = true;

            var metas = new List<MetaMovil>();
            try
            {
                var lstMetas = await GetListaMetas(0);
                metas = lstMetas.MetaDiaria;
                SetTipoMeta(metas);
                AddMeta(metas);
                _nroItems = metas.Any() ? metas.Min(x => x.MetaId) : _nroItems;
            }
            catch (Exception ex)
            {
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
                return;
                // ignored
            }

            _listaMetas = ListaMetas.ToList();

            IsBusy = false;
            ActualizarMensaje(metas);
        }

        private async Task LoadMoreData()
        {
            if (IsBusy) return;

            IsBusy = true;

            try
            {
                var lstMetas = await GetListaMetas(_nroItems);
                var metas = lstMetas.MetaDiaria;
                AddMeta(metas);
                _nroItems = metas.Any() ? metas.Min(x => x.MetaId) : _nroItems;
            }
            catch (Exception)
            {
                // ignored
            }

            _listaMetas = ListaMetas.ToList();

            IsBusy = false;
        }
        #endregion

        private string GetDia(int dia)
        {
            var diaSemana = dia == 1 ? "Lunes" :
                            dia == 2 ? "Martes" :
                            dia == 3 ? "Miercoles" :
                            dia == 4 ? "Jueves" :
                            dia == 5 ? "Viernes" :
                            dia == 6 ? "Sabado" : "Domingo";

            return diaSemana;
        }

        private void ActualizarMensaje(List<MetaMovil> metas)
        {
            if (metas == null)
            {
                MsgVisibility = true;
                ListVisibility = !MsgVisibility;
                MensajeLista = "No hay metas activas para hoy.";
                return;
            }

            MsgVisibility = !metas.Any();
            ListVisibility = !MsgVisibility;

            if (!metas.Any())
            {
                MensajeLista = "No tiene metas activas.";
            }
        }

        public void InicializarValores()
        {
            //_rutasService = new RutasService(App.LocalData.Servidor);
            _metasService = new MetasDiariasServidorService();
            ListaRutas = new List<RutaMovil>();
            ListaMetas = new List<MetaMovil>();
        }

        private void SetTipoMeta(List<MetaMovil> metas)
        {
            try
            {
                if (!metas.Any()) return;

                foreach (var meta in metas)
                {
                    meta.TipoMetaDescripcion = SetMetaDescripcion(meta.TipoMeta);
                }
            }
            catch (Exception ex)
            {
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
            }
        }

        private string SetMetaDescripcion(int tipoMeta)
        {
            return tipoMeta == 1 ? "General" : "Por Item";
        }

        #endregion

        #region Consulta a Base de Datos

        private async void GetRutas()
        {
            try
            {
                var actualDay = (int)DiasDeSemana.ConvertirDay(DateTime.Now.DayOfWeek);

                //var rutas = await Task.Run(() => _rutasService.CargarRutas(App.LocalData.IdVendedor, actualDay, 0, 0));
                //if (!rutas.Any()) return;
                //ListaRutas = rutas;
            }
            catch (Exception ex)
            {
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
                throw new Exception(ex.Message);
            }
        }

        private async Task<MetasDiariasMovil> GetListaMetas(int criterio)
        {
            try
            {
                var metas = await Task.Run(() => _metasService.GetMetasDiarias(App.LocalData.IdVendedor, criterio));
                MetasDiarias = metas;
                return metas;
            }
            catch (Exception ex)
            {
                DependencyService.Get<IAndroidToast>().ShowToast(ex.Message);
                return null;
            }

        }
        
        #endregion
    }
}
