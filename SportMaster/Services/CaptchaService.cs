using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace SportMaster.Services;

public static class CaptchaService
{
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
    private static readonly Random Random = new();

    public static string GenerateCaptcha(Canvas canvas)
    {
        var value = new string(Enumerable.Range(0, 4)
            .Select(_ => Alphabet[Random.Next(Alphabet.Length)])
            .ToArray());

        DrawCaptcha(canvas, value);
        return value;
    }

    public static void DrawCaptcha(Canvas canvas, string value)
    {
        canvas.Children.Clear();
        canvas.Background = Brushes.WhiteSmoke;
        canvas.Width = 180;
        canvas.Height = 70;

        for (var i = 0; i < 12; i++)
        {
            canvas.Children.Add(new Line
            {
                X1 = Random.Next(0, 180),
                Y1 = Random.Next(0, 70),
                X2 = Random.Next(0, 180),
                Y2 = Random.Next(0, 70),
                Stroke = new SolidColorBrush(Color.FromArgb(100, 80, 80, 80)),
                StrokeThickness = 1
            });
        }

        for (var i = 0; i < value.Length; i++)
        {
            var text = new TextBlock
            {
                Text = value[i].ToString(),
                FontSize = 28,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Black
            };

            Canvas.SetLeft(text, 20 + i * 34 + Random.Next(-6, 7));
            Canvas.SetTop(text, 8 + Random.Next(-6, 10));
            text.RenderTransform = new RotateTransform(Random.Next(-20, 21));
            canvas.Children.Add(text);
        }

        var strike = new Line
        {
            X1 = 8,
            Y1 = Random.Next(20, 50),
            X2 = 172,
            Y2 = Random.Next(20, 50),
            Stroke = Brushes.DarkRed,
            StrokeThickness = 2
        };
        canvas.Children.Add(strike);

        for (var i = 0; i < 15; i++)
        {
            canvas.Children.Add(new Ellipse
            {
                Width = Random.Next(2, 5),
                Height = Random.Next(2, 5),
                Fill = new SolidColorBrush(Color.FromArgb(120, 120, 120, 120))
            });

            Canvas.SetLeft(canvas.Children[^1], Random.Next(0, 175));
            Canvas.SetTop(canvas.Children[^1], Random.Next(0, 65));
        }
    }
}
