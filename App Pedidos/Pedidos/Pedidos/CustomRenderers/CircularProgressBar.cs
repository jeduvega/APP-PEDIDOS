using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace Pedidos.CustomRenderers
{
    public class CircularProgressBar :  Xamarin.Forms.View
    {
        public CircularProgressBar()
        {

        }

        public static readonly BindableProperty ProgressColorProperty = 
            BindableProperty.Create<CircularProgressBar,Color>(p => p.ProgressColor, Color.Black);

        public Color ProgressColor
        {
            get { return (Color) GetValue(ProgressColorProperty); }
            set { SetValue(ProgressColorProperty, value);}
        }

        public static readonly BindableProperty IndeterminateProperty =
            BindableProperty.Create<CircularProgressBar, bool>(p => p.Indeterminate, default(bool));

        public bool Indeterminate
        {
            get { return (bool)GetValue(IndeterminateProperty); }
            set { SetValue(IndeterminateProperty, value); }
        }


        public static readonly BindableProperty ProgressProperty = 
            BindableProperty.Create<CircularProgressBar, float>(p => p.Progress, 0);

        /// <summary>
        /// Gets or sets the current progress
        /// </summary>
        /// <value>The progress.</value>
        public float Progress
        {
            get { return (float)GetValue(ProgressProperty); }
            set { SetValue(ProgressProperty, value); }
        }

        public static readonly BindableProperty MaxProperty = 
            BindableProperty.Create<CircularProgressBar, float>(p => p.Max, 100);

        /// <summary>
        /// Gets or sets the max value
        /// </summary>
        /// <value>The max.</value>
        public float Max
        {
            get { return (float)GetValue(MaxProperty); }
            set { SetValue(MaxProperty, value); }
        }


        public static readonly BindableProperty ProgressBackgroundColorProperty = 
            BindableProperty.Create<CircularProgressBar, Color>(p => p.ProgressBackgroundColor, Color.White);

        /// <summary>
        /// Gets or sets the ProgressBackgroundColorProperty
        /// </summary>
        /// <value>The color of the ProgressBackgroundColorProperty.</value>
        public Color ProgressBackgroundColor
        {
            get { return (Color)GetValue(ProgressBackgroundColorProperty); }
            set { SetValue(ProgressBackgroundColorProperty, value); }
        }

        public static readonly BindableProperty IndeterminateSpeedProperty = 
            BindableProperty.Create<CircularProgressBar, int>(p => p.IndeterminateSpeed, 100);

        public int IndeterminateSpeed
        {
            get { return (int)GetValue(IndeterminateSpeedProperty); }
            set { SetValue(IndeterminateSpeedProperty, value); }
        }
    }
}
