using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.DomainAcc.ValueObjects;

namespace Accounting.ApplicationAcc.DTOs
{
    public class TransactionsListDto
    {
        public int TransactionId { get; set; }
        public int CustomerId { get; set; }
        public int TypeID { get; set; }
        public string TypeName { get; set; }
        public string CustomerName { get; set; }
        public string? CreatedDate { get; set; }
        public Money Amount { get; set; }
        public Money? Tax { get; set; }
        public Money? Discount { get; set; }
        public Money Total {  get; set; }
        public string? Description { get; set; }
    }
}
