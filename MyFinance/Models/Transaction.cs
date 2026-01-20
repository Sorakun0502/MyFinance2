using System;

namespace MyFinance.Models
{
	public class Transaction
	{
		public int TransactionId { get; set; }
		public int UserId { get; set; }
		public string ReceiverSender { get; set; }
		public decimal Amount { get; set; }
		public string Notes { get; set; }
		public bool IsIncome { get { return Amount > 0; } }
		public DateTime Date { get; set; }
		public string Currency { get { return "€"; }  }
		public string ColorCode { get { return IsIncome ? "#193c0b" : "#4f0707"; } }
    }
}
