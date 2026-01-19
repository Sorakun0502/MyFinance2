using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinance.Models
{
    public class BuchungSparziel
    {
        public long B_ID { get; set; } // Eindeutige Buchungs-ID
        public DateTime Datum {  get; set; } // Datum der Buchung
        public string Sparziel {  get; set; } // Name des zugehörigen Sparziels
        public decimal Betrag { get; set; } // Betrag der Buchung
        public string Typ { get; set; } // Einzahlen oder Auszahlen
        public string Notiz {  get; set; } // Optionaler Kommentar
    }
}
