using Accounting.DomainAcc.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.ApplicationAcc.Interfaces
{
    public interface IPasswordHasher
    {
        PasswordHash Hash(string plainPassword);
        bool Verify(string plainPassword, PasswordHash hash);
    }
}
