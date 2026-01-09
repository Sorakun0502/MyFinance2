using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinance.Models
{
	class Transaction
	{
		public int TransactionId { get; set; }
		public int UserId { get; set; }
		public string ReceiverSender { get; set; }
		public decimal Amount { get; set; }
		public string Notes { get; set; }
		public bool IsIncome { get; set { IsIncome => Amount > 0 ? true : false } }
		public DateTime Date { get; set; }
	}
}
