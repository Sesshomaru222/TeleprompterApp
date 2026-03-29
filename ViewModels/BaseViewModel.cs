using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace TeleprompterApp
{
    public class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private bool isChanged;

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

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            if (propertyName != nameof(IsChanged))
            {
                IsChanged = true;
            }


            PropertyChanged?.Invoke(this,
              new PropertyChangedEventArgs(propertyName));
        }

        
    }
}
