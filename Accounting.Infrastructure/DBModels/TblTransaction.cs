using System;
using System.Collections.Generic;

namespace Accounting.InfrastructureAcc.DBModels;

public partial class TblTransaction
{
    public int TransactionId { get; set; }

    public int FkcustomerId { get; set; }

    public int FktransactionTypeId { get; set; }

    public decimal Amount { get; set; }

    public string? Description { get; set; }

    public DateTime? CreatedTime { get; set; }

    public decimal? Tax { get; set; }

    public decimal? Discount { get; set; }

    public decimal? Total { get; set; }

    public virtual TblCustomer Fkcustomer { get; set; } = null!;

    public virtual TblTransactionType FktransactionType { get; set; } = null!;
}
