using DocumentFormat.OpenXml.Presentation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace TeleprompterApp
{
    public class Settings : BaseViewModel
    {
        private bool darkMode;
        public bool DarkMode
        {
            get => darkMode;
            set
            {
                if (darkMode != value)
                {
                    darkMode = value;
                    OnPropertyChanged();
                }
            }
        }

        private double preferredSpeed;
        public double PreferredSpeed
        {
            get => preferredSpeed;
            set
            {
                preferredSpeed = value; 
                OnPropertyChanged();
            }
        }

        private int preferredFontSize;
        public int PreferredFontSized
        { 
            get => preferredFontSize;
            set
            {
                preferredFontSize = value;
                OnPropertyChanged();
            }
        }

        private string preferredFont;

        public string PreferredFont
        {
            get => preferredFont;
            set
            {
                if (preferredFont != value)
                {
                    preferredFont = value;
                    OnPropertyChanged();
                }
            }
        }

        


        /// <summary>
        /// Constructs a Settings object with default settings.
        /// </summary>
        /// <returns></returns>
        public static Settings GetDefault()
        {
            return new Settings()
            {
                DarkMode = false,
                PreferredSpeed = 30,
                PreferredFontSized = 40
            };

        }

    }
}
