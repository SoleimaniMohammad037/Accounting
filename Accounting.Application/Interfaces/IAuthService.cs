using Accounting.ApplicationAcc.Common.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.ApplicationAcc.Interfaces
{
    public interface IAuthService
    {
        LoginResult Login(string username, string password);
    }
}
