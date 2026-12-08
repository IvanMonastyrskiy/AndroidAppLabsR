using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using System;

namespace AndroidAppRomanova.Views;

public sealed class SkyView : Control
{
    private const int StarsTotal = 72;
    private readonly double[] _x = new double[StarsTotal];
    private readonly double[] _y = new double[StarsTotal];
    private readonly double[] _twinkle = new double[StarsTotal];
    private readonly DispatcherTimer _animation;
    private readonly IBrush _background = new SolidColorBrush(Color.Parse("#080D28"));
    private double _elapsed;

    public SkyView()
    {
        var random = new Random();
        for (int i = 0; i < StarsTotal; i++)
        {
            _x[i] = random.NextDouble();
            _y[i] = random.NextDouble();
            _twinkle[i] = random.NextDouble() * Math.PI * 2;
        }

        _animation = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(35)
        };
        _animation.Tick += (_, _) =>
        {
            _elapsed += 0.035;
            InvalidateVisual();
        };
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _animation.Start();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        _animation.Stop();
        base.OnDetachedFromVisualTree(e);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        double width = Bounds.Width;
        double height = Bounds.Height;
        if (width <= 0 || height <= 0) return;

        context.DrawRectangle(_background, null, new Rect(0, 0, width, height));

        DrawStars(context, width, height);
        DrawMoon(context, width, height);
        DrawSpaceship(context, width, height);
        DrawClock(context, width, height);
    }

    private void DrawStars(DrawingContext context, double width, double height)
    {
        for (int i = 0; i < StarsTotal; i++)
        {
            double x = _x[i] * width;
            double y = _y[i] * height;
            double brightness = 0.25 + 0.75 * (0.5 + 0.5 * Math.Sin(_elapsed * 2.4 + _twinkle[i]));
            double radius = i % 9 == 0 ? 2.4 : 1.5;

            using (context.PushOpacity(brightness))
                context.DrawEllipse(Brushes.White, null, new Point(x, y), radius, radius);
        }
    }

    private void DrawMoon(DrawingContext context, double width, double height)
    {
        double radius = Math.Min(width, height) * 0.075;
        var center = new Point(width * 0.2, height * 0.19);

        // Перемещение тёмного диска создаёт иллюзию постепенной смены фазы Луны.
        double phase = (Math.Sin(_elapsed * 0.16) + 1) / 2;
        double coverOffset = (phase * 2 - 1) * radius * 1.8;

        context.DrawEllipse(new SolidColorBrush(Color.Parse("#FFF0B0")),
            null, center, radius, radius);
        context.DrawEllipse(_background, null,
            new Point(center.X + coverOffset, center.Y), radius, radius);

        context.DrawEllipse(new SolidColorBrush(Color.Parse("#667C9C")),
            null, new Point(center.X - radius * 0.25, center.Y - radius * 0.3),
            radius * 0.12, radius * 0.12);
    }

    private void DrawSpaceship(DrawingContext context, double width, double height)
    {
        double angle = _elapsed * 0.42;
        double x = width * 0.52 + width * 0.29 * Math.Cos(angle);
        double y = height * 0.53 + height * 0.17 * Math.Sin(angle);
        double size = Math.Min(width, height) * 0.055;

        var hull = new Point[]
        {
            new(x, y - size),
            new(x + size * 0.65, y + size * 0.55),
            new(x, y + size * 0.28),
            new(x - size * 0.65, y + size * 0.55)
        };

        var geometry = new StreamGeometry();
        using (var stream = geometry.Open())
        {
            stream.BeginFigure(hull[0], true);
            stream.LineTo(hull[1]);
            stream.LineTo(hull[2]);
            stream.LineTo(hull[3]);
            stream.EndFigure(true);
        }

        context.DrawGeometry(new SolidColorBrush(Color.Parse("#D9E7F5")),
            new Pen(Brushes.LightSkyBlue, 2), geometry);

        context.DrawEllipse(Brushes.DeepSkyBlue, null,
            new Point(x, y), size * 0.19, size * 0.19);

        var flame = new Point(x, y + size * 0.7);
        context.DrawLine(new Pen(Brushes.Orange, 3), flame,
            new Point(x + Math.Sin(angle) * size * 0.25, y + size * 1.35));
    }

    private void DrawClock(DrawingContext context, double width, double height)
    {
        double radius = Math.Min(width, height) * 0.105;
        double cx = width - radius - 18;
        double cy = height - radius - 22;
        double cycle = _elapsed % 12;
        bool showBird = cycle > 7.5 && cycle < 10.5;

        // Корпус часов и небольшая дверца с кукушкой.
        double houseWidth = radius * 0.78;
        double houseHeight = radius * 0.55;
        var house = new Rect(cx - houseWidth / 2, cy - radius - houseHeight,
            houseWidth, houseHeight);
        context.DrawRectangle(new SolidColorBrush(Color.Parse("#79502E")),
            new Pen(Brushes.SaddleBrown, 2), house);

        if (showBird)
        {
            var birdCenter = new Point(cx, house.Y + house.Height * 0.52);
            context.DrawEllipse(Brushes.Gold, null, birdCenter, radius * 0.19, radius * 0.16);
            context.DrawEllipse(Brushes.Gold, null,
                new Point(cx + radius * 0.12, birdCenter.Y - radius * 0.17),
                radius * 0.11, radius * 0.11);
            context.DrawLine(new Pen(Brushes.OrangeRed, 3),
                new Point(cx + radius * 0.2, birdCenter.Y - radius * 0.17),
                new Point(cx + radius * 0.36, birdCenter.Y - radius * 0.12));
        }
        else
        {
            context.DrawRectangle(Brushes.Black, null,
                new Rect(house.X + house.Width * 0.28, house.Y + house.Height * 0.2,
                    house.Width * 0.44, house.Height * 0.6));
        }

        var clockCenter = new Point(cx, cy);
        context.DrawEllipse(Brushes.White, new Pen(Brushes.Black, 2),
            clockCenter, radius, radius);

        for (int i = 0; i < 12; i++)
        {
            double a = i * Math.PI / 6;
            var outer = new Point(cx + Math.Sin(a) * radius * 0.86,
                cy - Math.Cos(a) * radius * 0.86);
            var inner = new Point(cx + Math.Sin(a) * radius * 0.72,
                cy - Math.Cos(a) * radius * 0.72);
            context.DrawLine(new Pen(Brushes.Black, 1.5), inner, outer);
        }

        double minuteAngle = _elapsed * Math.PI / 6;
        double hourAngle = _elapsed * Math.PI / 72;
        DrawClockHand(context, cx, cy, radius * 0.72, minuteAngle, 2.5);
        DrawClockHand(context, cx, cy, radius * 0.48, hourAngle, 4);
        context.DrawEllipse(Brushes.Black, null, clockCenter, 3, 3);
    }

    private static void DrawClockHand(DrawingContext context, double cx, double cy,
        double length, double angle, double thickness)
    {
        var end = new Point(cx + Math.Sin(angle) * length,
            cy - Math.Cos(angle) * length);
        context.DrawLine(new Pen(Brushes.Black, thickness),
            new Point(cx, cy), end);
    }
}