using Microsoft.Win32;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Lab12_Fish
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DrawFish();
        }

        private void DrawFish()
        {
            // Тіло рибки
            Ellipse body = new Ellipse();

            body.Width = 250;
            body.Height = 120;

            body.Fill = Brushes.Orange;
            body.Stroke = Brushes.DarkOrange;
            body.StrokeThickness = 4;

            Canvas.SetLeft(body, 220);
            Canvas.SetTop(body, 170);

            MyCanvas.Children.Add(body);

            // Хвіст
            Polygon tail = new Polygon();

            tail.Points = new PointCollection()
            {
                new Point(200,230),
                new Point(120,170),
                new Point(120,290)
            };

            tail.Fill = Brushes.OrangeRed;
            tail.Stroke = Brushes.DarkRed;
            tail.StrokeThickness = 3;

            MyCanvas.Children.Add(tail);

            // Верхній плавник
            Polygon finTop = new Polygon();

            finTop.Points = new PointCollection()
            {
                new Point(300,170),
                new Point(350,110),
                new Point(390,170)
            };

            finTop.Fill = Brushes.Gold;
            finTop.Stroke = Brushes.DarkGoldenrod;
            finTop.StrokeThickness = 3;

            MyCanvas.Children.Add(finTop);

            // Нижній плавник
            Polygon finBottom = new Polygon();

            finBottom.Points = new PointCollection()
            {
                new Point(300,290),
                new Point(350,340),
                new Point(390,290)
            };

            finBottom.Fill = Brushes.Gold;
            finBottom.Stroke = Brushes.DarkGoldenrod;
            finBottom.StrokeThickness = 3;

            MyCanvas.Children.Add(finBottom);

            // Око
            Ellipse eye = new Ellipse();

            eye.Width = 20;
            eye.Height = 20;

            eye.Fill = Brushes.White;
            eye.Stroke = Brushes.Black;
            eye.StrokeThickness = 2;

            Canvas.SetLeft(eye, 420);
            Canvas.SetTop(eye, 205);

            MyCanvas.Children.Add(eye);

            // Зіниця
            Ellipse pupil = new Ellipse();

            pupil.Width = 8;
            pupil.Height = 8;

            pupil.Fill = Brushes.Black;

            Canvas.SetLeft(pupil, 426);
            Canvas.SetTop(pupil, 211);

            MyCanvas.Children.Add(pupil);

            // Рот
            Line mouth = new Line();

            mouth.X1 = 455;
            mouth.Y1 = 245;

            mouth.X2 = 485;
            mouth.Y2 = 235;

            mouth.Stroke = Brushes.Black;
            mouth.StrokeThickness = 3;

            MyCanvas.Children.Add(mouth);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            RenderTargetBitmap renderBitmap =
                new RenderTargetBitmap(
                    (int)MyCanvas.ActualWidth,
                    (int)MyCanvas.ActualHeight,
                    96d,
                    96d,
                    PixelFormats.Pbgra32);

            renderBitmap.Render(MyCanvas);

            PngBitmapEncoder pngEncoder =
                new PngBitmapEncoder();

            pngEncoder.Frames.Add(
                BitmapFrame.Create(renderBitmap));

            SaveFileDialog saveFileDialog =
                new SaveFileDialog();

            saveFileDialog.Filter =
                "PNG Image|*.png";

            saveFileDialog.FileName =
                "fish.png";

            if (saveFileDialog.ShowDialog() == true)
            {
                using (FileStream stream =
                    new FileStream(
                        saveFileDialog.FileName,
                        FileMode.Create))
                {
                    pngEncoder.Save(stream);
                }

                MessageBox.Show(
                    "Файл успішно збережено!");
            }
        }
    }
}