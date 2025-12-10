using System;
using System.Collections.Generic;

namespace Accounting.InfrastructureAcc.DBModels;

public partial class TblUser
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHashed { get; set; } = null!;

    public int FkroleId { get; set; }

    public virtual TblRole Fkrole { get; set; } = null!;
}
