using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.DomainAcc.ValueObjects;

namespace Accounting.ApplicationAcc.DTOs
{
    public class TransactionDto
    {
        public int TransactionID { get; set; }
        public CustomerDto CustomerDto { get; set; }
        public TransactionTypeDto TransactionTypeDto { get; set; } 
        public string Description { get; set; } = "";
        public Money Amount { get; set; }
        public Money? Tax { get; set; }
        public Money? Discount { get; set; }
        public Money Total => new Money(Amount.Value) + new Money(Tax?.Value??0) - new Money(Discount?.Value??0);
        public DateTime CreatedTime { get; set; }
    }
}
