using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace LAboratorna_13
{
    public partial class MainWindow : Window
    {
        private const int FrameWidth = 45;
        private const int FrameHeight = 68;
        private const int Cols = 4;

        private int currentRow = 0;
        private int currentFrame = 0;

        private DispatcherTimer timer;
        private BitmapImage spriteSheet;

        public MainWindow()
        {
            InitializeComponent();
            LoadSprite();
            SetupTimer();
        }

        void LoadSprite()
        {
            spriteSheet = new BitmapImage(
                new Uri("pack://application:,,,/SpriteBoy.jpg"));
            ShowFrame();
        }

        void ShowFrame()
        {
            var cropped = new CroppedBitmap(
                spriteSheet,
                new Int32Rect(
                    currentFrame * FrameWidth,
                    currentRow * FrameHeight,
                    FrameWidth,
                    FrameHeight
                )
            );
            SpriteImage.Source = cropped;
        }

        void SetupTimer()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromMilliseconds(150);
            timer.Tick += (s, e) =>
            {
                currentFrame = (currentFrame + 1) % Cols;
                ShowFrame();
            };
            timer.Start();
        }

        private void BtnDown_Click(object sender, RoutedEventArgs e) => SetDirection(0);
        private void BtnLeft_Click(object sender, RoutedEventArgs e) => SetDirection(1);
        private void BtnRight_Click(object sender, RoutedEventArgs e) => SetDirection(2);
        private void BtnUp_Click(object sender, RoutedEventArgs e) => SetDirection(3);

        void SetDirection(int row)
        {
            currentRow = row;
            currentFrame = 0;
            ShowFrame();
        }

        private void BtnToggle_Click(object sender, RoutedEventArgs e)
        {
            if (timer.IsEnabled)
            {
                timer.Stop();
                BtnToggle.Content = "▶ Старт";
            }
            else
            {
                timer.Start();
                BtnToggle.Content = "⏸ Стоп";
            }
        }
    }
}