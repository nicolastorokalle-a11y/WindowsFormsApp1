using System;
using System.ComponentModel;

namespace WindowsFormsApp1
{
    public class Cliente : INotifyPropertyChanged
    {
        private string _nombre;
        private string _sede;

        public string Nombre
        {
            get => _nombre;
            set
            {
                if (_nombre != value)
                {
                    _nombre = value;
                    OnPropertyChanged(nameof(Nombre));
                }
            }
        }

        public string Sede
        {
            get => _sede;
            set
            {
                if (_sede != value)
                {
                    _sede = value;
                    OnPropertyChanged(nameof(Sede));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}