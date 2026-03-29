using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace TeleprompterApp.Dialogues
{
    /// <summary>
    /// Interaction logic for PromptWindow.xaml
    /// </summary>
    public partial class PromptWindow : Window, INotifyPropertyChanged
    {

        private bool isDarkMode = false;
        public bool IsDarkMode
        {
            get => isDarkMode;
            set
            {
                isDarkMode = value;

                OnPropertyChanged(nameof(TextColor));
                OnPropertyChanged(nameof(BackgroundColor));
            }
        }

        public SolidColorBrush TextColor
        {
            get => isDarkMode ? new SolidColorBrush(Colors.White) : new SolidColorBrush(Colors.Black);
        }

        public SolidColorBrush BackgroundColor
        {
            get => isDarkMode ? new SolidColorBrush(Colors.Black) : new SolidColorBrush(Colors.White);
        }

        private readonly Stopwatch stopwatch = new();
        private TimeSpan lastFrame;
        private double offset;

        private double speed = 40;
        public double Speed
        {
            get => speed;
            set
            {
                SetProperty(ref speed, value);
                OnPropertyChanged(nameof(SpeedView));
            }

            
        }

        public double SpeedView
        {
            get => Math.Round(speed, 1);
        }
        private bool isScrolling;



        private bool isChanged;

        public event PropertyChangedEventHandler? PropertyChanged;

        public bool IsChanged
        {
            get => isChanged;
            protected set
            {
                if (value == isChanged) return;
                isChanged = value;
                OnPropertyChanged(nameof(IsChanged));
            }
        }



        public PromptWindow()
        {
            InitializeComponent();
            DataContext = this;
            Loaded += Teleprompter_Loaded;
            Unloaded += Teleprompter_Unloaded;

        }

        private void Teleprompter_Loaded(object sender, RoutedEventArgs e)
        {
            //MessageBox.Show(PrompterText.LineHeight.ToString());
            StartScrolling();

        }

        private void Teleprompter_Unloaded(object sender, RoutedEventArgs e)
        {
            StopScrolling();
        }

        private void StartScrolling()
        {
            if (isScrolling)
                return;
            isScrolling = true;
            lastFrame = TimeSpan.Zero;
            stopwatch.Restart();
            CompositionTarget.Rendering += OnRendering;
        }

        private void StopScrolling()
        {
            if (!isScrolling)
                return;

            isScrolling = false;
            CompositionTarget.Rendering -= OnRendering;
            stopwatch.Stop();
        }

        private void Play_OnClick(object sender, RoutedEventArgs e)
        {
            if(!isScrolling)
            {
                StartScrolling();
                btnPlayPause.Content = "Pause";
            }
            else
            {
                StopScrolling();
                btnPlayPause.Content = "Play";
            }
                

        }

        private void Pause_OnClick(object sender, RoutedEventArgs e)
        {
            StopScrolling();
        }

        private void Restart_OnClick(object sender, RoutedEventArgs e)
        {
            Restart();
        }

        private void Restart()
        {
            StopScrolling();
            offset = 0;
            StartScrolling();
        }

        

        private void OnRendering(Object?  sender, EventArgs e)
        {
            var now = stopwatch.Elapsed;
            var delta = now - lastFrame;
            lastFrame = now;

            if (delta.TotalSeconds <= 0)
                return;

            offset += speed * delta.TotalSeconds;

            double maxOffset = Math.Max(0, PrompterScroll.ExtentHeight - PrompterScroll.ViewportHeight);
            if(offset >= maxOffset)
            {
                offset = maxOffset;
                StopScrolling();
            }
            PrompterScroll.ScrollToVerticalOffset(offset);
        }


       

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            if (propertyName != nameof(IsChanged))
            {
                IsChanged = true;
            }


              PropertyChanged?.Invoke(this,
              new PropertyChangedEventArgs(propertyName));
        }




        private void SetProperty<T>(ref T property, T value, [CallerMemberName] string propertyName = null)
        {
            property = value;
            OnPropertyChanged(propertyName);
        }



















    }
}
