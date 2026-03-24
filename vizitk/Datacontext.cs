using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.RightsManagement;
using System.Text;

namespace vizitk
{
    class Datacontext:INotifyPropertyChanged
    {
        private string _meno;
        private string _surename;
        private int _age;
        public string Meno
        {
            get => _meno;
            set
            {
                _meno = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Meno)));
            }
                
        }
        public string Surename
        {
            get => _surename;
            set
            {
                _surename = value;
                PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(nameof(Surename)));
            }
        }
        public int Age
        {
            get => _age;
            set
            {
                _age = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Age)));
            }
        }



        public event PropertyChangedEventHandler PropertyChanged;
    }
}
