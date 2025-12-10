using Accounting.ApplicationAcc.DTOs;
using Accounting.DomainAcc.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.ApplicationAcc.Common.Models
{
    public class LoginResult
    {
        public bool Success { get; set; }
        public UserDto? UserDto { get; set; }
        public string ErrorMessage { get; set; } = "";
    }
}
