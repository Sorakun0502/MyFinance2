using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinance.Models
{
    public class BuchungSparziel
    {
        public long B_ID { get; set; } 
        public DateTime Datum {  get; set; } 
        public string Sparziel {  get; set; } 
        public decimal Betrag { get; set; } 
        public string Typ { get; set; } 
        public string Notiz {  get; set; } 
    }
}
