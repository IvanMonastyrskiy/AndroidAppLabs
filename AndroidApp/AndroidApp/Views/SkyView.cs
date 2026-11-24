using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Threading;
using System;

namespace AndroidApp.Views
{
    public class SkyView : Control
    {
        private double _time = 0;
        private DispatcherTimer? _timer;
        private Bitmap? _ship;
        private const int StarCount = 80;
        private readonly double[] _starX = new double[StarCount];
        private readonly double[] _starY = new double[StarCount];
        private readonly double[] _starPhase = new double[StarCount];

        private readonly IBrush _skyBrush = new SolidColorBrush(Color.Parse("#0B1030"));

        public SkyView()
        {
            var rnd = new Random();
            for (int i = 0; i < StarCount; i++)
            {
                _starX[i] = rnd.NextDouble();
                _starY[i] = rnd.NextDouble();
                _starPhase[i] = rnd.NextDouble() * 6.28;
            }
            try
            {
                var uri = new Uri("avares://AndroidApp/Assets/ship.png");
                _ship = new Bitmap(AssetLoader.Open(uri));
            }
            catch
            {
                _ship = null;
            }
        }

        protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
        {
            base.OnAttachedToVisualTree(e);

            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(30) };
            _timer.Tick += (s, args) =>
            {
                _time += 0.03;
                InvalidateVisual();
            };
            _timer.Start();
        }

        protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
        {
            _timer?.Stop();
            base.OnDetachedFromVisualTree(e);
        }

        public override void Render(DrawingContext ctx)
        {
            double w = Bounds.Width;
            double h = Bounds.Height;

            ctx.DrawRectangle(_skyBrush, null, new Rect(0, 0, w, h));

            double moonR = Math.Min(w, h) * 0.08;
            double moonX = w * 0.2;
            double moonY = h * 0.18;

            for (int i = 0; i < StarCount; i++)
            {
                double x = _starX[i] * w;
                double y = _starY[i] * h;

                if (Math.Abs(x - moonX) < moonR * 3.5 && Math.Abs(y - moonY) < moonR * 2.5)
                    continue;

                double opacity = 0.3 + 0.7 * Math.Abs(Math.Sin(_time * 2 + _starPhase[i]));
                using (ctx.PushOpacity(opacity))
                {
                    ctx.DrawEllipse(Brushes.White, null, new Point(x, y), 2, 2);
                }
            }

            double p = (_time % 20) / 10;
            if (p > 1) p = 2 - p;
            double shift = p * moonR * 2;

            ctx.DrawEllipse(Brushes.LightYellow, null, new Point(moonX, moonY), moonR, moonR);
            ctx.DrawEllipse(_skyBrush, null, new Point(moonX + shift, moonY), moonR, moonR);

            double angle = _time * 0.6;
            double shipX = w * 0.5 + w * 0.3 * Math.Cos(angle);
            double shipY = h * 0.5 + h * 0.15 * Math.Sin(angle);
            double shipW = Math.Min(w, h) * 0.15;

            if (_ship != null)
            {
                double shipH = shipW * _ship.Size.Height / _ship.Size.Width;
                ctx.DrawImage(_ship,
                    new Rect(shipX - shipW / 2, shipY - shipH / 2, shipW, shipH));
            }
            else
            {
                ctx.DrawEllipse(Brushes.LightGray, null, new Point(shipX, shipY), shipW / 2, shipW / 5);
                ctx.DrawEllipse(Brushes.SkyBlue, null, new Point(shipX, shipY - shipW / 8), shipW / 6, shipW / 8);
            }

            DrawClock(ctx, w, h);
        }

        private void DrawClock(DrawingContext ctx, double w, double h)
        {
            double r = Math.Min(w, h) * 0.12;
            double cx = w - r - 20;
            double cy = h - r - 20;

            double t = _time % 10;
            double part = t / 10;

            bool cuckooVisible = t > 5 && t < 8;

            double houseW = r * 0.8;
            double houseH = r * 0.6;
            double houseLeft = cx - houseW / 2;
            double houseTop = cy - r - houseH;
            ctx.DrawRectangle(Brushes.SaddleBrown, null, new Rect(houseLeft, houseTop, houseW, houseH));

            if (cuckooVisible)
            {
                double bx = cx;
                double by = houseTop + houseH / 2;
                ctx.DrawEllipse(Brushes.Gold, null, new Point(bx, by), r * 0.22, r * 0.22);
                ctx.DrawEllipse(Brushes.OrangeRed, null, new Point(bx - r * 0.25, by), r * 0.08, r * 0.05);
                ctx.DrawEllipse(Brushes.Black, null, new Point(bx - r * 0.07, by - r * 0.06), 2, 2);
            }
            else
            {
                ctx.DrawRectangle(Brushes.Black, null,
                    new Rect(houseLeft + houseW * 0.25, houseTop + houseH * 0.2, houseW * 0.5, houseH * 0.6));
            }

            ctx.DrawEllipse(Brushes.White, new Pen(Brushes.Black, 2), new Point(cx, cy), r, r);

            DrawHand(ctx, cx, cy, r * 0.85, 720 * part, 3);

            DrawHand(ctx, cx, cy, r * 0.5, 180 + 60 * part, 5);
        }

        private void DrawHand(DrawingContext ctx, double cx, double cy, double length, double degrees, double thickness)
        {
            double a = degrees * Math.PI / 180;
            var end = new Point(cx + length * Math.Sin(a), cy - length * Math.Cos(a));
            ctx.DrawLine(new Pen(Brushes.Black, thickness), new Point(cx, cy), end);
        }
    }
}