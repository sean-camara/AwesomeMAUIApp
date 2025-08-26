using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Layouts;
using System;
using System.Threading.Tasks;
using CommunityToolkit.Maui.Core.Platform;

namespace AwesomeMAUIApp
{
    public partial class MainPage : ContentPage
    {
        readonly Random _rnd = new Random();

        const int StarCount = 30;
        const double ShineProbability = 0.08;

        readonly Color[] StarPalette = new[]
        {
            Color.FromArgb("#BEE6FF"),
            Color.FromArgb("#D6C6FF"),
            Color.FromArgb("#FFFFFF"),
            Color.FromArgb("#CFE9FF")
        };

        public MainPage()
        {
            InitializeComponent();
            BackgroundColor = Colors.Black;

            SizeChanged += (s, e) =>
            {
                if (Width > 0)
                {
                    DisplayLbl.WidthRequest = Width * 0.9;
                }
            };
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();

            StatusBar.SetColor(Colors.Black);
            StatusBar.SetStyle(CommunityToolkit.Maui.Core.StatusBarStyle.LightContent);

            if (BackgroundLayout.Children.Count == 0)
                SetupStars();
        }

        void SetupStars()
        {
            BackgroundLayout.Background = new LinearGradientBrush(
                new GradientStopCollection
                {
                    new GradientStop { Color = Color.FromArgb("#010114"), Offset = 0.0f },
                    new GradientStop { Color = Color.FromArgb("#071126"), Offset = 1.0f }
                },
                new Point(0, 0),
                new Point(1, 1)
            );

            for (int i = 0; i < StarCount; i++)
            {
                double size = _rnd.Next(2, 6);
                var color = StarPalette[_rnd.Next(StarPalette.Length)];
                var star = new Ellipse
                {
                    WidthRequest = size,
                    HeightRequest = size,
                    Fill = new SolidColorBrush(color),
                    Opacity = 0.12 + _rnd.NextDouble() * 0.6,
                    Scale = 1
                };

                double x = _rnd.NextDouble();
                double y = _rnd.NextDouble();

                AbsoluteLayout.SetLayoutBounds(star, new Rect(x, y, size, size));
                AbsoluteLayout.SetLayoutFlags(star, AbsoluteLayoutFlags.PositionProportional);

                BackgroundLayout.Children.Add(star);

                if (_rnd.NextDouble() < ShineProbability)
                {
                    _ = StartStarShineLoopAsync(star);
                }
            }
        }

        async Task StartStarShineLoopAsync(Ellipse star)
        {
            while (true)
            {
                uint upDur = (uint)_rnd.Next(600, 1400);
                uint downDur = (uint)_rnd.Next(600, 1400);
                double targetScale = 1.3 + _rnd.NextDouble() * 0.7;
                var prevOpacity = star.Opacity;

                var t1 = star.ScaleTo(targetScale, upDur, Easing.CubicInOut);
                var f1 = star.FadeTo(Math.Min(1.0, prevOpacity + 0.22), upDur, Easing.CubicInOut);
                await Task.WhenAll(t1, f1);

                var t2 = star.ScaleTo(1.0, downDur, Easing.CubicInOut);
                var f2 = star.FadeTo(prevOpacity, downDur, Easing.CubicInOut);
                await Task.WhenAll(t2, f2);

                await Task.Delay(_rnd.Next(600, 2200));
            }
        }

        void OnEntryTextChanged(object sender, TextChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(MsgTxt.Text) && MsgTxt.Text.Length > 15)
            {
                MsgTxt.Text = MsgTxt.Text.Substring(0, 15);
            }

            int len = string.IsNullOrEmpty(MsgTxt.Text) ? 0 : MsgTxt.Text.Length;
            CountLbl.Text = $"{len}/15";

            DisplayLbl.Text = MsgTxt.Text;

            if (string.IsNullOrWhiteSpace(MsgTxt.Text))
            {
                DisplayLbl.AbortAnimation("LabelScale");
                DisplayLbl.FadeTo(0, 180);
                DisplayLbl.ScaleTo(1, 180);
            }
            else
            {
                DisplayLbl.Opacity = 1;
                DisplayLbl.Scale = 0.75;

                var t1 = DisplayLbl.ScaleTo(1.8, 200, Easing.CubicOut);
                var t2 = DisplayLbl.ScaleTo(1.25, 300, Easing.SpringOut);

                _ = Task.Run(async () =>
                {
                    await t1;
                    await t2;
                });
            }
        }
    }
}
