using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinance.Models
{
    public class TransactionListItem
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public bool IsIncome { get; set; }
        public DateTime Date { get; set; }

        public string FormattedAmount
        {
            get
            {
                return (IsIncome ? "+" : "-") + Amount.ToString("C2");
            }
        }
        public string BackgroundColor
        {
            get
            {
                return IsIncome ? "#2D5F2D" : "#8B6914";
            }
        }
    }
}
