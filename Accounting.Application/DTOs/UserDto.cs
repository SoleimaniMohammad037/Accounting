using Accounting.DomainAcc.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.ApplicationAcc.DTOs
{
    public class UserDto
    {
        public bool Success { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public PasswordHash PasswordHash { get; set; }
        public RoleDto RoleDto { get; set; }
    }
}
