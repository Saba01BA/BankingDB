using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BankingDB
{
    public class CardDetails
    {
        [Key]
        public int CardID { get; set; }
        public string CardNumber { get; set; } = string.Empty;
        public int Cvc { get; set; }
        public DateOnly ExpDate { get; set; }
        public int AccountID { get; set; }
    }
}
