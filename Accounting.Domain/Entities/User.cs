using Accounting.DomainAcc.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.DomainAcc.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public PasswordHash PasswordHash { get; set; }
        public Role Role { get; set; }
        public User(string username,PasswordHash passwordhash,Role role)
        {
            Username = username;
            PasswordHash = passwordhash;
            Role = role;
        }
    }
}
