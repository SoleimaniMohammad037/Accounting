using System;
using System.Collections.Generic;

namespace Accounting.InfrastructureAcc.DBModels;

public partial class ViewTransaction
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

    public string Fullname { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string CustomerImage { get; set; } = null!;

    public string TypeName { get; set; } = null!;
}
