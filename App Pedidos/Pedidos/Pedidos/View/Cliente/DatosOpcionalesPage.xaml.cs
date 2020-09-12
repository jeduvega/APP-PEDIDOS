using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Pedidos.Interface.Portable.Clientes;
using Pedidos.Model.AppModels;
using Xamarin.Forms;

namespace Pedidos.View.Cliente
{
    public partial class DatosOpcionalesPage : ContentPage
    {
        #region Constructor

        public DatosOpcionalesPage(IDatosCliente clienteData)
        {
            InitializeComponent();
            datosCliente = clienteData.NuevoCliente;

            CargaInicial();
        }

        #endregion

        #region Variables

        private ClienteMovil datosCliente;

        #endregion

        #region Eventos

        private void SNombre_Unfocused(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSegundoNombre.Text)) return;
        }

        private void SApellido_Unfocused(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSegundoApellido.Text)) return;
        }

        private void Barrio_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            if (PickerBarrio.SelectedIndex == -1) return;

            datosCliente.BarrioId = (short)PickerBarrio.SelectedIndex;
        }

        private void Fecha_OnDateSelected(object sender, DateChangedEventArgs e)
        {
            if (datePickerFecha.Date <= DateTime.Today)
            {
                datosCliente.FechaNacimiento = datePickerFecha.Date;
                return;
            }

            DisplayAlert("Alerta", "No puede escoger una fecha mayor al dia actual.", "Ok");
            datePickerFecha.Date = DateTime.Today;
        }

        private void Genero_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            if (GeneroPicker.SelectedIndex == -1) return;
        }

        private void Civil_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            if (PickerEdoCivil.SelectedIndex == -1) return;
        }

        private void CExpedicion_OnSelectedIndexChanged(object sender, EventArgs e)
        {
            if (PickerCiudadExp.SelectedIndex == -1) return;
        }

        #endregion

        #region Métodos

        private void CargaInicial()
        {
            if (datosCliente == null) return;

            //PickerBarrio.SelectedIndex = datosCliente.BarrioId != 0 ? datosCliente.BarrioId : -1;
            datePickerFecha.Date = datosCliente.FechaSistema;
        }

        #endregion
    }
}
