using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinance.Models
{
    public class Sparziel : INotifyPropertyChanged
    {
        private long _szId;
        private string _bezeichnung;
        private decimal _betrag;
        private decimal _aktuell;
        private long _userId;

        public long SZ_ID
        {
            get { return _szId; }
            set
            {
                if (_szId != value)
                {
                    _szId = value;
                    OnPropertyChanged("SZ_ID");
                }
            }
        }
        public string Bezeichnung
        {
            get { return _bezeichnung; }
            set
            {
                if ( _bezeichnung != value)
                {
                    _bezeichnung = value;
                    OnPropertyChanged("Bezeichnung");
                    OnPropertyChanged("FortschrittText");
                }
            }
        }
        public decimal Betrag
        {
            get { return _betrag; }
            set
            {
                if  (_betrag != value) 
                {
                    _betrag = value;
                    OnPropertyChanged("Betrag");
                    OnPropertyChanged("Prozent");
                    OnPropertyChanged("FortschrittText");
                }
            }
        }
        public decimal Aktuell
        {
            get { return _aktuell; }
            set
            {
                if ((_aktuell != value))
                {
                    _aktuell = value;
                    OnPropertyChanged("Aktuell");
                    OnPropertyChanged("Prozent");
                    OnPropertyChanged("FortschrittText");
                }
            }
        }
        public long User_ID
        {
            get { return _userId; }
            set
            {
                if (_userId != value)
                {
                    _userId = value;
                    OnPropertyChanged("User_ID");
                }
            }
        }
        public double Prozent
        {
            get
            {
                if (Betrag == 0)
                {
                    return 0;
                }
                return (double)(Aktuell / Betrag) * 100;
            }
        }
        public string FortschrittText
        {
            get
            {
                return Aktuell + " / " + Betrag + " €";
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
