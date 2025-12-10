using System;
using System.Collections.Generic;

namespace Accounting.InfrastructureAcc.DBModels;

public partial class ViewUser
{
    public string Username { get; set; } = null!;

    public string PasswordHashed { get; set; } = null!;

    public int FkroleId { get; set; }

    public string RoleName { get; set; } = null!;

    public int UserId { get; set; }
}
