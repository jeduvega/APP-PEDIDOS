using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Pedidos.Helpers.Animaciones;
using Pedidos.Helpers.Validaciones;
using Pedidos.Interface.Android;
using Pedidos.Interface.Portable.Clientes;
using Pedidos.Interface.Portable.Conexion.Clientes;
using Pedidos.LocalServices;
using Pedidos.Model.AppModels;
using Pedidos.Model.AppModels.Combos;
using Pedidos.Model.AppModels.Enums;
using Pedidos.Model.DBMovil;
using Pedidos.Model.DBMovil.Temporal;
using Pedidos.Services;
using Pedidos.ServidorServices;
using Pedidos.Sqlite;
using Plugin.Connectivity;
using Xamarin.Forms;
using Pedidos.Tools;
using Pedidos.Helpers.Herramientas;

namespace Pedidos.View.Cliente
{
    public partial class NuevoClientePage : ContentPage
    {
        #region Variables

        
        private RutaClientesLocalService _rutaClientesLocalService;
        private ZClienteLocalService _zClienteService;
        private ComboService _comboService;
        private RegistrosParaServidorLocalService _registroXProcesarService;
        private ClienteService _cService;

        private readonly IClientes _iClientes;

        #endregion

        #region Constructor

        public NuevoClientePage(IClientes iClientes)
        {
            InitializeComponent();

            _iClientes = iClientes;
            //InicializarValores();
            CargarDatos();
        }

        #endregion

        #region Propiedades

        //Datos para los combos de cliente 
        private AppCombos _combosData;
        public AppCombos CombosData
        {
            get { return _combosData; }
            set
            {
                if (Equals(_combosData, value)) return;
                _combosData = value;

                Device.BeginInvokeOnMainThread(() =>
                {
                    ListaDocumentos = value.ComboDocumento;
                    ListaDepartamentos = value.ComboDepartamento;
                    ListaCiudades = value.ComboCiudad;
                    ListaBarrios = value.ComboBarrio;
                    ListaRegimenes = value.ComboRegimen;
                    ListaTContribuyentes = value.ComboContribuyente;
                    ListaRutas = value.ComboRuta;
                    ListaCiudadesExpedicion = value.ComboCiudad;
                });
            }
        }

        //Listas de opciones para los combos de cliente
        private IEnumerable<TipoDocumentoMovil> _listaDocumentos;
        public IEnumerable<TipoDocumentoMovil> ListaDocumentos
        {
            get { return _listaDocumentos; }
            set
            {
                if (Equals(_listaDocumentos, value)) return;

                _listaDocumentos = value;

                CargarTipoDocumento();
            }
        }

        private IEnumerable<DepartamentoMovil> _listaDepartamentos;
        public IEnumerable<DepartamentoMovil> ListaDepartamentos
        {
            get { return _listaDepartamentos; }
            set
            {
                if (Equals(_listaDepartamentos, value)) return;

                _listaDepartamentos = value;

                CargarDepartamento();
            }
        }

        private IEnumerable<CiudadMovil> _listaCiudades;
        public IEnumerable<CiudadMovil> ListaCiudades
        {
            get { return _listaCiudades; }
            set
            {
                if (Equals(_listaCiudades, value)) return;

                _listaCiudades = value;
            }
        }

        private IEnumerable<CiudadMovil> _listaCiudadesExpedicion;
        public IEnumerable<CiudadMovil> ListaCiudadesExpedicion
        {
            get { return _listaCiudadesExpedicion; }
            set
            {
                if (Equals(_listaCiudadesExpedicion, value)) return;

                _listaCiudadesExpedicion = value;
                CargarCiudadExpedicion();
            }
        }

        private IEnumerable<BarrioMovil> _listaBarrios;
        public IEnumerable<BarrioMovil> ListaBarrios
        {
            get { return _listaBarrios; }
            set
            {
                if (Equals(_listaBarrios, value)) return;

                _listaBarrios = value;

                //CargarBarrio();
            }
        }

        private IEnumerable<RegimenMovil> _listaRegimenes;
        public IEnumerable<RegimenMovil> ListaRegimenes
        {
            get { return _listaRegimenes; }
            set
            {
                if (Equals(_listaRegimenes, value)) return;

                _listaRegimenes = value;

                CargarRegimen();
            }
        }

        private IEnumerable<ContribuyenteMovil> _listaTContribuyentes;
        public IEnumerable<ContribuyenteMovil> ListaTContribuyentes
        {
            get { return _listaTContribuyentes; }
            set
            {
                if (Equals(_listaTContribuyentes, value)) return;

                _listaTContribuyentes = value;

                CargarTipoContibuyente();
            }
        }

        private IEnumerable<RutaMovil> _listaRutas;
        public IEnumerable<RutaMovil> ListaRutas
        {
            get { return _listaRutas; }
            set
            {
                if (Equals(_listaRutas, value)) return;

                _listaRutas = value;

                LlenarComboRutas();
            }
        }

        //Muestra la vista de espera mientras se realiza un proceso y bloquea los elementos detras de ella
        private bool _isLoading;
        public bool IsLoading
        {
            get { return _isLoading; }
            set
            {
                if (Equals(value, _isLoading)) return;

                _isLoading = value;

                Device.BeginInvokeOnMainThread(() =>
                {
                    // Habilitar/Deshabilitar Activity Indicator
                    loadingContainer.IsVisible = value;
                    loading.IsRunning = value;

                    // Habilitar/Deshabilitar Contenedores
                    mainRelativeLayout.IsEnabled = !value;
                    //datosOpcionalesModalContainer.IsEnabled = !value;
                    //modalRuta.IsEnabled = !value;
                });

            }
        }

        //Cambia el texto del cuadro de dialogo de espera
        private string _textoDeEspera;
        public string TextoDeEspera
        {
            get { return _textoDeEspera; }
            set
            {
                if (Equals(value, _textoDeEspera)) return;

                _textoDeEspera = value;

                textoEspera.Text = value;
            }
        }

        public bool Activo { get; set; } = true;

        #endregion

        #region Eventos

        #region OnClicked

        private async void btnRegistrar_OnClicked(object sender, EventArgs e)
        {
            try
            {
                if (!Activo)
                    return;

                Activo = false;

                await Guardar();
            }
            catch (Exception ex)
            {
                UnitOfWorkGlobal.RollBackTransaction();
                IniciarServicios();
                Activo = true;
                SeguimientoDeErrores.AddEntry(ex);
                IsLoading = false;
                await DisplayAlert("Error", $"Ha ocurrido un error mientras se guardaba el cliente:\n{ex.Message}", "Ok");
            }
        }

        //private async void tbiAsignarRuta_OnClicked(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        await AnimacionesCliente.AnimarModalRuta(new VisualElement[] { modalRuta, mainRelativeLayout });
        //    }
        //    catch (Exception ex)
        //    {
        //        await DisplayAlert("Error", "Ha ocurrido el siguiente error al cargar la modal de rutas: " + ex.Message, "");
        //    }
        //}

        //private async void CerrarModalRuta_OnClicked(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        await AnimacionesCliente.AnimarModalRuta(new VisualElement[] { modalRuta, mainRelativeLayout }, true);
        //    }
        //    catch (Exception ex)
        //    {
        //        await DisplayAlert("Error", "Ha ocurrido el siguiente error al cerrar la modal de rutas: " + ex.Message, "Ok");
        //    }

        //}

        #endregion

        #region SelectedIndex

        private void TDocumento_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (PickerTDoc.SelectedIndex == -1) return;

                var picker = (Picker)sender;
                var item = (TipoDocumentoMovil)picker.SelectedItem;

                var clienteZ = GetClienteZ();

                clienteZ.TipoDocumentoId = (byte)item.TipoDocumentoId;
                VerificaYGuarda(clienteZ);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }

        }

        private void Barrio_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (PickerBarrio.SelectedIndex == -1) return;

                var picker = (Picker)sender;
                var item = (BarrioMovil)picker.SelectedItem;

                var clienteZ = GetClienteZ();

                clienteZ.BarrioId = item.BarrioId;

                VerificaYGuarda(clienteZ);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }
        }

        private void PickerRuta_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (rutaPicker.SelectedIndex == -1) return;

                var picker = (Picker)sender;
                var item = (RutaMovil)picker.SelectedItem;

                var clienteZ = GetClienteZ();

                clienteZ.IdRuta = item.RutaId;

                VerificaYGuarda(clienteZ);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }
        }

        private void CExpedicion_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (PickerCiudadExp.SelectedIndex == -1) return;

                var picker = (Picker)sender;
                var item = (CiudadMovil)picker.SelectedItem;

                var clienteZ = GetClienteZ();

                clienteZ.CiudadExpedicionId = item.CiudadId;

                VerificaYGuarda(clienteZ);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }

        }

        private void Departamento_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (PickerDpto.SelectedIndex == -1) return;

                var picker = (Picker)sender;
                var item = (DepartamentoMovil)picker.SelectedItem;

                var ciudadesDepartamento = CombosData.ComboCiudad
                                           .Where(x => x.DepartamentoId == item.DepartamentoId)
                                           .OrderBy(y => y.Descripcion)
                                           .ToList();
                ListaCiudades = ciudadesDepartamento;
                CargarCiudad();

                var clienteZ = GetClienteZ();
                clienteZ.DepartamentoId = item.DepartamentoId;

                VerificaYGuarda(clienteZ);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }

        }

        private void PickerCiudad_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (PickerCiudad.SelectedIndex == -1) return;

                var picker = (Picker)sender;
                var item = (CiudadMovil)picker.SelectedItem;

                var barriosCiudad = CombosData.ComboBarrio
                                    .Where(x => x.CiudadId == item.CiudadId)
                                    .OrderBy(y => y.Descripcion)
                                    .ToList();
                ListaBarrios = barriosCiudad;
                CargarBarrio();

                var clienteZ = GetClienteZ();
                clienteZ.CiudadId = item.CiudadId;

                VerificaYGuarda(clienteZ);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }

        }

        private void Jornada_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (JornadaPicker.SelectedIndex == -1) return;

                var clienteZ = GetClienteZ();
                clienteZ.Jornada = (byte)(JornadaPicker.SelectedIndex);

                VerificaYGuarda(clienteZ);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }

        }

        private void Regimen_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (PickerRegimen.SelectedIndex == -1) return;

                var picker = (Picker)sender;
                var item = (RegimenMovil)picker.SelectedItem;

                var clienteZ = GetClienteZ();
                clienteZ.RegimenId = (byte)item.RegimenId;

                VerificaYGuarda(clienteZ);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }
        }

        private void TContribuyente_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (PickerTContribuyente.SelectedIndex == -1) return;

                var picker = (Picker)sender;
                var item = (ContribuyenteMovil)picker.SelectedItem;

                var clienteZ = GetClienteZ();
                clienteZ.TipoContribuyenteId = (byte)item.TipoContribuyenteId;

                VerificaYGuarda(clienteZ);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }

        }

        #endregion

        #region Unfocus

        private void NoDocumento_OnUnfocused(object sender, FocusEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtDocumento.Text)) return;

                var clienteZ = GetClienteZ();
                clienteZ.NoIdentificacion = txtDocumento.Text;

                VerificaYGuarda(clienteZ);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }

        }

        private void Nombre_OnUnfocused(object sender, FocusEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPNombre.Text)) return;

                if (!FieldValidation.ValidarSoloTexto(txtPNombre.Text))
                {
                    DisplayAlert("Alerta", "Solo se permiten letras en este campo.", "Ok");
                    txtPNombre.Text = "";
                    txtPNombre.Focus();
                    return;
                };

                var clienteZ = GetClienteZ();
                clienteZ.PrimerNombre = txtPNombre.Text.ToUpper();

                VerificaYGuarda(clienteZ);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }

        }

        private void SNombre_OnUnfocused(object sender, FocusEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSNombre.Text)) return;

                if (!FieldValidation.ValidarSoloTexto(txtSNombre.Text))
                {
                    DisplayAlert("Alerta", "Solo se permiten letras en este campo.", "Ok");
                    txtSNombre.Text = "";
                    txtSNombre.Focus();
                    return;
                };

                var clienteZ = GetClienteZ();
                clienteZ.SegundoNombre = txtSNombre.Text.ToUpper();

                VerificaYGuarda(clienteZ);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }

        }

        private void Apellido_OnUnfocused(object sender, FocusEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtPApellido.Text)) return;

                var clienteZ = GetClienteZ();
                clienteZ.PrimerApellido = txtPApellido.Text.ToUpper();

                VerificaYGuarda(clienteZ);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }
        }

        private void SApellido_OnUnfocused(object sender, FocusEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSApellido.Text)) return;

                var clienteZ = GetClienteZ();
                clienteZ.SegundoApellido = txtSApellido.Text.ToUpper();

                VerificaYGuarda(clienteZ);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }
        }

        private void Telefono_OnUnfocused(object sender, FocusEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtTelefono.Text)) return;

                var clienteZ = GetClienteZ();
                clienteZ.Telefono = txtTelefono.Text;

                VerificaYGuarda(clienteZ);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }

        }

        private void Mail_OnUnfocused(object sender, FocusEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtCorreo.Text)) return;

                var clienteZ = GetClienteZ();
                clienteZ.Email = txtCorreo.Text;

                VerificaYGuarda(clienteZ);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }

        }

        private void Direccion_OnUnfocused(object sender, FocusEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(DirEditor.Text)) return;

                var clienteZ = GetClienteZ();
                clienteZ.Direccion = DirEditor.Text;

                VerificaYGuarda(clienteZ);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }

        }

        private void UsaDatos_OnUnfocused(object sender, FocusEventArgs e)
        {
            try
            {
                var clienteZ = GetClienteZ();
                clienteZ.UsaDatos = chkDatos.Checked;

                VerificaYGuarda(clienteZ);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }
        }

        private void Alias_OnUnfocused(object sender, FocusEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtAlias.Text)) return;

                var clienteZ = GetClienteZ();
                clienteZ.Alias = txtAlias.Text.ToUpper();

                VerificaYGuarda(clienteZ);
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }
        }

        #endregion

        #region TextChanged

        private async void NoDocumento_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (e.NewTextValue.Length > (int)LongitudMaxima.NoIdentificacion)
                {
                    await
                        DisplayAlert("Alerta",
                            "Solo se permiten como máximo 10 números en este campo.",
                            "Ok");
                    txtDocumento.Text = e.OldTextValue;
                    return;
                }

                if (!FieldValidation.ValidarSoloNumero(txtDocumento.Text))
                {
                    await DisplayAlert("Alerta", "Solo se permiten números en este campo.", "Ok");
                    var cadenaSoloLetras = FieldValidation.ValidateOnlyNumbers(e.NewTextValue);
                    txtDocumento.Text = cadenaSoloLetras;
                    txtDocumento.Focus();
                };
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }
        }

        private async void Nombre_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (e.NewTextValue.Length > (int)LongitudMaxima.Nombres)
                {
                    await
                        DisplayAlert("Alerta",
                            "Solo se permiten como máximo 25 letras(A-Z) en este campo.",
                            "Ok");
                    txtPNombre.Text = e.OldTextValue;
                    return;
                }

                if (!FieldValidation.ValidarSoloTexto(e.NewTextValue))
                {
                    await DisplayAlert("Alerta", "Solo se permiten letras en este campo.", "Ok");
                    var cadenaSoloLetras = FieldValidation.ValidateOnlyLetters(e.NewTextValue);
                    txtPNombre.Text = cadenaSoloLetras;
                    txtPNombre.Focus();
                };
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }
        }

        private async void SNombre_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (e.NewTextValue.Length > (int)LongitudMaxima.Nombres)
                {
                    await
                        DisplayAlert("Alerta",
                            "Solo se permiten como máximo 25 letras(A-Z) en este campo.",
                            "Ok");
                    txtSNombre.Text = e.OldTextValue;
                    return;
                }

                if (!FieldValidation.ValidarSoloTexto(e.NewTextValue))
                {
                    await DisplayAlert("Alerta", "Solo se permiten letras en este campo.", "Ok");
                    var cadenaSoloLetras = FieldValidation.ValidateOnlyLetters(e.NewTextValue);
                    txtSNombre.Text = cadenaSoloLetras;
                    txtSNombre.Focus();
                };
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }
        }

        private async void Apellido_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (e.NewTextValue.Length > (int)LongitudMaxima.Apellidos)
                {
                    await
                        DisplayAlert("Alerta",
                            "Solo se permiten como máximo 25 letras(A-Z) en este campo.",
                            "Ok");
                    txtPApellido.Text = e.OldTextValue;
                    return;
                }

                if (!FieldValidation.ValidarSoloTexto(e.NewTextValue))
                {
                    await DisplayAlert("Alerta", "Solo se permiten letras en este campo.", "Ok");
                    var cadenaSoloLetras = FieldValidation.ValidateOnlyLetters(e.NewTextValue);
                    txtPApellido.Text = cadenaSoloLetras;
                    txtPApellido.Focus();
                };
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }
        }

        private async void SApellido_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (e.NewTextValue.Length > (int)LongitudMaxima.Apellidos)
                {
                    await
                        DisplayAlert("Alerta",
                            "Solo se permiten como máximo 25 letras(A-Z) en este campo.",
                            "Ok");
                    txtSApellido.Text = e.OldTextValue;
                    return;
                }

                if (!FieldValidation.ValidarSoloTexto(e.NewTextValue))
                {
                    await DisplayAlert("Alerta", "Solo se permiten letras en este campo.", "Ok");
                    var cadenaSoloLetras = FieldValidation.ValidateOnlyLetters(e.NewTextValue);
                    txtSApellido.Text = cadenaSoloLetras;
                    txtSApellido.Focus();
                };
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }
        }

        private async void Telefono_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (e.NewTextValue.Length > (int)LongitudMaxima.Telefono)
                {
                    await
                        DisplayAlert("Alerta",
                            "Solo se permiten como máximo 10 números en este campo.",
                            "Ok");
                    txtTelefono.Text = e.OldTextValue;
                    return;
                }

                if (!FieldValidation.ValidarSoloNumero(e.NewTextValue))
                {
                    await DisplayAlert("Alerta", "Solo se permiten números en este campo.", "Ok");
                    var cadenaSoloNumeros = FieldValidation.ValidateOnlyNumbers(e.NewTextValue);
                    txtTelefono.Text = cadenaSoloNumeros;
                    txtTelefono.Focus();
                };
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }
        }

        private async void Email_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (e.NewTextValue.Length > (int)LongitudMaxima.Email)
                {
                    await
                        DisplayAlert("Alerta",
                            "Solo se permiten como máximo 30 carácteres(números, letras, carácteres especiales) en este campo.",
                            "Ok");
                    txtCorreo.Text = e.OldTextValue;
                }

                //if (!FieldValidation.ValidarSoloNumero(txtDocumento.Text))
                //{
                //    await DisplayAlert("Alerta", "Solo se permiten números en este campo.", "Ok");
                //    var cadenaSoloLetras = FieldValidation.ValidateOnlyNumbers(e.NewTextValue);
                //    txtDocumento.Text = cadenaSoloLetras;
                //    txtDocumento.Focus();
                //};
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }
        }

        private async void Alias_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (e.NewTextValue.Length > (int)LongitudMaxima.Alias)
                {
                    await
                        DisplayAlert("Alerta",
                            "Solo se permiten 40 caracteres(números, letras, caracteres especiales) máximos en este campo.",
                            "Ok");
                    txtAlias.Text = e.OldTextValue;
                }

                //if (!FieldValidation.ValidarSoloNumero(txtDocumento.Text))
                //{
                //    await DisplayAlert("Alerta", "Solo se permiten números en este campo.", "Ok");
                //    var cadenaSoloLetras = FieldValidation.ValidateOnlyNumbers(e.NewTextValue);
                //    txtDocumento.Text = cadenaSoloLetras;
                //    txtDocumento.Focus();
                //};
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }
        }

        private async void Editor_OnTextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (e.NewTextValue.Length > (int)LongitudMaxima.Direccion)
                {
                    await
                        DisplayAlert("Alerta",
                            "Solo se permiten 80 caracteres(números, letras, caracteres especiales) máximos en este campo.",
                            "Ok");
                    DirEditor.Text = e.OldTextValue;
                }
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", "Ocurrio un error mientras editaba la dirección: " + ex.Message, "Ok");
            }
        }

        #endregion

        private void Fecha_OnDateSelected(object sender, DateChangedEventArgs e)
        {
            try
            {
                var clienteZ = GetClienteZ();

                if (datePickerFecha.Date <= DateTime.Today)
                {
                    clienteZ.FechaNacimiento = datePickerFecha.Date;
                    VerificaYGuarda(clienteZ);
                    return;
                }

                DisplayAlert("Alerta", "No puede escoger una fecha mayor al dia actual.", "Ok");
                datePickerFecha.Date = DateTime.Today;

            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                DisplayAlert("Error", "Ha ocurrido el siguiente error: " + ex.Message, "Ok");
            }

        }

        #endregion

        #region Metodos

        private void InicializarValores()
        {
            IniciarServicios();
            BindingContext = this;
        }

        //Guardar el nuevo cliente
        private async Task Guardar()
        {
            var validacion = FieldsValidation();

            if (!validacion) return;

            IsLoading = true;
            TextoDeEspera = "Guardando cliente. \n Por favor espere...";

            var cliente = GetClienteZ();
            var clienteNuevo = EntityConverterMovil.ClienteZToClienteNuevo(cliente);
            if (clienteNuevo.FechaNacimiento == DateTime.MinValue.Date)
            {
                clienteNuevo.FechaNacimiento = datePickerFecha.Date;
            }

            await GuardarClienteNuevo(clienteNuevo);

            _zClienteService.EliminarTodo();
            await _iClientes.ActualizarListaClientes();

            await Task.Delay(500);
            IsLoading = false;

            await Navigation.PopAsync();
            Activo = true;
            DependencyService.Get<IAndroidToast>().ShowToast("Cliente registrado con exito.");
        }

        private async Task GuardarClienteNuevo(ClientesNuevosDb cliente)
        {
            var clienteLocalService = new ClienteLocalService();

            if (App.LocalData.Servidor)
            {
                if (await _cService.CheckCliente(cliente.NoIdentificacion))
                {
                    Device.BeginInvokeOnMainThread(async () =>
                                                    await DisplayAlert("Error",
                                                                        "Ya existe un cliente registrado con este numero de identificación!\n" +
                                                                        "Contacte con el equipo administrativo para más información de este cliente.",
                                                                        "Ok"));
                    return;
                }
            }
            else
            {
                if (await clienteLocalService.CheckCliente(cliente.NoIdentificacion))
                {
                    Device.BeginInvokeOnMainThread(async () =>
                                                    await DisplayAlert("Error",
                                                                        "Ya existe un cliente registrado con este numero de identificación!\n" +
                                                                        "Contacte con el equipo administrativo para más información de este cliente.",
                                                                        "Ok"));
                    return;
                }
            }            

            UnitOfWorkGlobal.InitTransaction();

            if (!App.LocalData.Servidor)
            {
                GuardarRegistroXProcesarNuevo(cliente.NoIdentificacion, TipoSubida.Cliente);
            }

            await clienteLocalService.InsertCliente(cliente);

            if (App.LocalData.Servidor)
            {
                await _cService.RegistrarCliente(cliente);
            }

            UnitOfWorkGlobal.EndTransaction();
        }

        private void GuardarRegistroXProcesarNuevo(string noRegistro, TipoSubida uploadType)
        {
            var registroXProcesar = new RegistrosParaServidor
            {
                FechaRegistro = DateTime.Now.Date,
                NoRegistro = noRegistro,
                TipoSubida = TipoSubida.Cliente,
                Procesado = App.LocalData.Servidor
            };

            _registroXProcesarService.NuevoRegistro(registroXProcesar);
        }

        //Carga inicial de datos
        private async void CargarDatos()
        {
            try
            {
                InicializarValores();

                //Nueva Logica
                var zCliente = GetClienteZ();

                if (zCliente != null)
                {
                    await CargarCombos(zCliente);
                    SetValues(zCliente);
                    return;
                }

                var nuevoCliente = NuevoClienteZ();
                await CargarCombos();
                await DisplayAlert("Información", "Los campos marcados con \"*\" son obligatorios!", "Ok");
            }
            catch (Exception ex)
            {
                SeguimientoDeErrores.AddEntry(ex);
                await DisplayAlert("Error", $"Ha ocurrido el siguiente error mientras se cargaban los datos:\n\n{ex.Message}", "Ok");
            }
        }

        private void IniciarServicios()
        {
            //Servicios
            _zClienteService = new ZClienteLocalService();
            _comboService = new ComboService(App.LocalData.Servidor);
            _cService = new ClienteService(App.LocalData.Servidor);
            _rutaClientesLocalService = new RutaClientesLocalService();
            _registroXProcesarService = new RegistrosParaServidorLocalService();
        }

        //Setea los valores de los campos si hay un registro de cliente en Z
        private void SetValues(ZClienteDb cliente)
        {
            Device.BeginInvokeOnMainThread(() =>
            {
                PickerTDoc.SelectedIndex = cliente.TipoDocumentoId == 0 ? -1 : ListaDocumentos.Where(x => x.TipoDocumentoId == cliente.TipoDocumentoId).Select((x, index) => index).FirstOrDefault();
                txtDocumento.Text = string.IsNullOrWhiteSpace(cliente.NoIdentificacion) ? string.Empty : cliente.NoIdentificacion;
                txtPNombre.Text = string.IsNullOrWhiteSpace(cliente.PrimerNombre) ? string.Empty : cliente.PrimerNombre;
                txtPApellido.Text = string.IsNullOrWhiteSpace(cliente.PrimerApellido) ? string.Empty : cliente.PrimerApellido;
                txtSNombre.Text = string.IsNullOrWhiteSpace(cliente.SegundoNombre) ? string.Empty : cliente.SegundoNombre;
                txtSApellido.Text = string.IsNullOrWhiteSpace(cliente.SegundoApellido) ? string.Empty : cliente.SegundoApellido;
                txtTelefono.Text = string.IsNullOrWhiteSpace(cliente.Telefono) ? string.Empty : cliente.Telefono;
                txtCorreo.Text = string.IsNullOrWhiteSpace(cliente.Email) ? string.Empty : cliente.Email;
                PickerDpto.SelectedIndex = cliente.DepartamentoId == 0 ? -1 : ListaDepartamentos.Where(x => x.DepartamentoId == cliente.DepartamentoId).Select((x, index) => index).FirstOrDefault();
                PickerCiudad.SelectedIndex = cliente.CiudadId == 0 ? -1 : ListaCiudades.Where(x => x.CiudadId == cliente.CiudadId).Select((x, index) => index).FirstOrDefault();
                DirEditor.Text = string.IsNullOrWhiteSpace(cliente.Direccion) ? string.Empty : cliente.Direccion;
                JornadaPicker.SelectedIndex = cliente.Jornada == 0 ? -1 : (cliente.Jornada - 1);
                chkDatos.Checked = cliente.UsaDatos;
                PickerRegimen.SelectedIndex = cliente.RegimenId == 0 ? -1 : ListaRegimenes.Where(x => x.RegimenId == cliente.RegimenId).Select((x, index) => index).FirstOrDefault(); ;
                PickerTContribuyente.SelectedIndex = cliente.TipoContribuyenteId == 0 ? -1 : ListaTContribuyentes.Where(x => x.TipoContribuyenteId == cliente.TipoContribuyenteId).Select((x, index) => index).FirstOrDefault();
                txtAlias.Text = string.IsNullOrWhiteSpace(cliente.Alias) ? string.Empty : cliente.Alias;
                datePickerFecha.Date = cliente.FechaNacimiento == DateTime.MinValue.Date ? DateTime.Now.Date : cliente.FechaNacimiento;
                PickerBarrio.SelectedIndex = cliente.BarrioId == 0 ? -1 : ListaBarrios.Where(x => x.BarrioId == cliente.BarrioId).Select((x, index) => index).FirstOrDefault();
                PickerCiudadExp.SelectedIndex = cliente.CiudadExpedicionId == 0 ? -1 : ListaCiudadesExpedicion.Where(x => x.CiudadId == cliente.CiudadExpedicionId).Select((x, index) => index).FirstOrDefault();
                rutaPicker.SelectedIndex = cliente.IdRuta == 0 ? -1 : ListaRutas.Where(x => x.RutaId == cliente.IdRuta).Select((x, index) => index).FirstOrDefault();

            });
        }

        private void VerificaYGuarda(ZClienteDb cliente)
        {
            cliente.UsaDatos = chkDatos.Checked;
            _zClienteService.ActualizarZ(cliente);
        }

        //Validacion de campos
        private bool FieldsValidation()
        {
            if (PickerTDoc.SelectedIndex == -1)
            {
                DisplayAlert("Alerta", "Debe escoger un tipo de documento de identificación.", "Ok");
                //PickerTDoc.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPNombre.Text))
            {
                DisplayAlert("Alerta", "Debe escribir el nombre del cliente.", "Ok");
                txtPNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPApellido.Text))
            {
                DisplayAlert("Alerta", "Debe escribir el apellido del cliente.", "Ok");
                txtPApellido.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                DisplayAlert("Alerta", "Debe escribir el teléfono del cliente.", "Ok");
                txtTelefono.Focus();
                return false;
            }

            if (PickerDpto.SelectedIndex == -1)
            {
                DisplayAlert("Alerta", "Debe escoger el departamento del cliente.", "Ok");
                return false;
            }

            if (PickerCiudad.SelectedIndex == -1)
            {
                DisplayAlert("Alerta", "Debe escoger la ciudad donde radica el cliente.", "Ok");
                return false;
            }

            if (string.IsNullOrWhiteSpace(DirEditor.Text))
            {
                DisplayAlert("Alerta", "Debe escribir la dirección del cliente.", "Ok");
                DirEditor.Focus();
                return false;
            }

            if (PickerRegimen.SelectedIndex == -1)
            {
                DisplayAlert("Alerta", "Debe escoger el regimen al que pertenece el cliente.", "Ok");
                return false;
            }

            if (PickerTContribuyente.SelectedIndex == -1)
            {
                DisplayAlert("Alerta", "Debe escoger el tipo de contribuyente al que pertenece cliente.", "Ok");
                return false;
            }

            if (rutaPicker.SelectedIndex == -1)
            {
                DisplayAlert("Alerta", "Debe escoger la ruta para el cliente.", "Ok");
                return false;
            };

            return true;
        }

        #region CargarCombos

        private async Task CargarCombosZCliente(ZClienteDb zCliente)
        {
            await Task.Run(async () =>
            {
                CargarJornada();
                await GetValoresCombos();

                if (zCliente.DepartamentoId != 0)
                {
                    var ciudadesDpto = ListaCiudades.Where(x => x.DepartamentoId == zCliente.DepartamentoId);
                    ListaCiudades = ciudadesDpto;
                    CargarCiudad();
                }

                if (zCliente.DepartamentoId != 0)
                {
                    var barriosCiudad = ListaBarrios.Where(x => x.CiudadId == zCliente.CiudadId);
                    ListaBarrios = barriosCiudad;
                    CargarBarrio();
                }
            });
        }

        private async Task CargarCombos(ZClienteDb zCliente = null)
        {
            CargarJornada();
            await GetValoresCombos();

            if (zCliente != null)
            {
                if (zCliente.DepartamentoId != 0)
                {
                    var ciudadesDpto = ListaCiudades.Where(x => x.DepartamentoId == zCliente.DepartamentoId).ToList();
                    ListaCiudades = ciudadesDpto;
                    CargarCiudad();
                }

                if (zCliente.DepartamentoId != 0)
                {
                    var barriosCiudad = ListaBarrios.Where(x => x.CiudadId == zCliente.CiudadId).ToList();
                    ListaBarrios = barriosCiudad;
                    CargarBarrio();
                }
            }

        }

        private void CargarJornada()
        {
            var jornadas = Tools.Tools.OfByte<TipoJornada>();
            foreach (var jornada in jornadas) JornadaPicker.Items.Add(jornada.Value);
            JornadaPicker.SelectedIndex = -1;
        }

        private void CargarTipoDocumento()
        {
            PickerTDoc.Title = "Escoja un tipo";
            PickerTDoc.SetBinding(Picker.ItemsSourceProperty, "ListaDocumentos");
            PickerTDoc.ItemDisplayBinding = new Binding("Descripcion");
        }

        private void CargarDepartamento()
        {
            PickerDpto.Title = "Escoja un departamento";
            PickerDpto.SetBinding(Picker.ItemsSourceProperty, "ListaDepartamentos");
            PickerDpto.ItemDisplayBinding = new Binding("Descripcion");
        }

        private void CargarCiudad()
        {
            PickerCiudad.Title = "Escoja una ciudad";
            PickerCiudad.SetBinding(Picker.ItemsSourceProperty, "ListaCiudades");
            PickerCiudad.ItemDisplayBinding = new Binding("Descripcion");

            PickerCiudad.SelectedIndex = -1;
        }

        private void CargarCiudadExpedicion()
        {
            PickerCiudadExp.Title = "Escoja una ciudad";
            PickerCiudadExp.SetBinding(Picker.ItemsSourceProperty, "ListaCiudadesExpedicion");
            PickerCiudadExp.ItemDisplayBinding = new Binding("Descripcion");

            PickerCiudadExp.SelectedIndex = -1;
        }

        private void CargarBarrio()
        {
            PickerBarrio.Title = "Escoja un barrio";
            PickerBarrio.SetBinding(Picker.ItemsSourceProperty, "ListaBarrios");
            PickerBarrio.ItemDisplayBinding = new Binding("Descripcion");
            PickerBarrio.SelectedIndex = -1;
        }

        private void CargarTipoContibuyente()
        {
            PickerTContribuyente.Title = "Escoja un tipo";
            PickerTContribuyente.SetBinding(Picker.ItemsSourceProperty, "ListaTContribuyentes");
            PickerTContribuyente.ItemDisplayBinding = new Binding("Descripcion");
        }

        private void CargarRegimen()
        {
            PickerRegimen.Title = "Escoja un regimen";
            PickerRegimen.SetBinding(Picker.ItemsSourceProperty, "ListaRegimenes");
            PickerRegimen.ItemDisplayBinding = new Binding("Descripcion");
        }

        private void LlenarComboRutas()
        {
            rutaPicker.Title = "Escoja una ruta";
            rutaPicker.SetBinding(Picker.ItemsSourceProperty, "ListaRutas");
            rutaPicker.ItemDisplayBinding = new Binding("Descripcion");
        }

        #endregion

        #endregion

        #region Operaciones de Bd

        //Retorna una nueva instancia de clienteZ y lo guarda en Bd
        private ZClienteDb NuevoClienteZ()
        {
            var nuevoClienteZ = ZClienteDb.NuevaInstancia();
            _zClienteService.GuardarZ(nuevoClienteZ);

            return _zClienteService.GetCliente();
        }

        //Retorna el de la Z si hay alguno
        private ZClienteDb GetClienteZ()
        {
            var clienteZ = _zClienteService.GetCliente();
            return clienteZ;
        }

        //Retorna los datos para llenar los combos del registro de usuario
        private async Task GetValoresCombos()
        {
            var combos = await _comboService.GetAppCombos(App.LocalData.IdVendedor) ?? new AppCombos();
            await Task.Run(() => CombosData = combos);
        }

        #endregion
    }
}
