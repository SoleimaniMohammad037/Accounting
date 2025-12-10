using Accounting.ApplicationAcc.Interfaces;
using Accounting.DomainAcc.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BCrypt.Net;

namespace Accounting.ApplicationAcc.UseCases
{
    public class BcryptPasswordHasher : IPasswordHasher
    {
        public PasswordHash Hash(string plainPassword)
        {
            string hashed = BCrypt.Net.BCrypt.HashPassword(plainPassword);
            return new PasswordHash(hashed);
        }

        public bool Verify(string plainPassword, PasswordHash hash)
        {
            return BCrypt.Net.BCrypt.Verify(plainPassword, hash.Value);
        }
    }
}
