using System;
using System.Collections.Generic;

namespace Accounting.InfrastructureAcc.DBModels;

public partial class TblTransactionType
{
    public int TypeId { get; set; }

    public string TypeName { get; set; } = null!;

    public virtual ICollection<TblTransaction> TblTransactions { get; set; } = new List<TblTransaction>();
}
