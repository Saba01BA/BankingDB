using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BankingDB
{
    public class Transactions
    {
        [Key]
        public int TransactionID { get; set; }
        public decimal Amount { get; set; }
        public string Types { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public int AccountID { get; set; }
    }
}
