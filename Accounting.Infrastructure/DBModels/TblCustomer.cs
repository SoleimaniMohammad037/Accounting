using System;
using System.Collections.Generic;

namespace Accounting.InfrastructureAcc.DBModels;

public partial class TblCustomer
{
    public int CustomerId { get; set; }

    public string Fullname { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string CustomerImage { get; set; } = null!;

    public virtual ICollection<TblTransaction> TblTransactions { get; set; } = new List<TblTransaction>();
}
