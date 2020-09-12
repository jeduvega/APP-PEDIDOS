using Xamarin.Forms;

namespace Pedidos.CustomRenderers.Android
{
    public class CustomRoundedFrame : Frame
    {
        private static readonly BindableProperty CornerRaidusProperty = BindableProperty.Create("CornerRadius", typeof(float), typeof(CustomRoundedFrame), 0f);

        public float CornerRadio
        {
            get { return (float)GetValue(CornerRadiusProperty); }
            set { SetValue(CornerRadiusProperty, value); }
        }
    }
}
