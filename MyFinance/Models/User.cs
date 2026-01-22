using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFinance.Models
{
	 public class User
	{
		public int UserID { get; set; }
		public string UserName { get; set; }
		public DateTime RegisteredSince { get; set; }
		public DateTime LastLogin	{ get; set; }
		public decimal Balance { get; set; }
		public string ProfilePictureUrl { get; set; }
    }
}
