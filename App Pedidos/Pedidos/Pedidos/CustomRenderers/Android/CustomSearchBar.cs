using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Pedidos.CustomRenderers.Android
{
    public class CustomSearchBar : SearchBar
    {
        public CustomSearchBar()
        {

        }

        private static readonly BindableProperty ControlColorProperty = BindableProperty.Create("ControlColor", typeof(Color), typeof(SearchBar), Color.Black);

        public Color ControlColor
        {
            get { return (Color)GetValue(ControlColorProperty); }
            set { SetValue(ControlColorProperty, value); }
        }
    }
}
