using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

using Android.App;
using Android.Content;
using Android.Graphics;
using Android.OS;
using Android.Runtime;
using Android.Views;
using Android.Widget;
using Pedidos.CustomRenderers.Android;
using Pedidos.Droid.Renderers;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;

[assembly: ExportRenderer(typeof(CustomRoundedFrame), typeof(CustomFrameRenderer))]

namespace Pedidos.Droid.Renderers
{
    public class CustomFrameRenderer : FrameRenderer
    {
        private float _cornerRadius;
        protected override void OnElementChanged(ElementChangedEventArgs<Frame> e)
        {
            base.OnElementChanged(e);

            if (e.OldElement == null) return;

            var element = e.NewElement as CustomRoundedFrame;
        }

        protected override void OnElementPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            base.OnElementPropertyChanged(sender, e);

            var r = (CustomRoundedFrame) sender;

            if (e.PropertyName != Frame.CornerRadiusProperty.PropertyName)
            {
                _cornerRadius = r.CornerRadio;
            }
        }

        public override void Draw(Canvas canvas)
        {
            base.Draw(canvas);
            DrawOutline(canvas, canvas.Width, canvas.Height, _cornerRadius);
        }

        void DrawOutline(Canvas canvas, int width, int height, float cornerRadius)
        {
            using (var paint = new Paint { AntiAlias = true})
            using (var path = new Path())
            using (Path.Direction direction = Path.Direction.Cw)
            using (Paint.Style style = Paint.Style.Stroke)
            using (var rect = new RectF(0, 0, width, height))
            {
                float rx = Forms.Context.ToPixels(cornerRadius*3.0);
                float ry = Forms.Context.ToPixels(cornerRadius*3.0);
                path.AddRect(rect, direction);

                paint.StrokeWidth = 0f;
                paint.SetStyle(style);
                paint.Color = Android.Graphics.Color.ParseColor("#003d59");

                canvas.DrawRoundRect(rect, rx, ry, paint);
            }
        }
        
        //public CustomFrameRenderer()
        //{
        //    SetBackgroundDrawable(Resources.GetDrawable(Resource.Drawable.RoundedFrame));
        //}
    }
}