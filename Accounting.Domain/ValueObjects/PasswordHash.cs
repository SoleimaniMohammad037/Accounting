using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.DomainAcc.ValueObjects
{
    public class PasswordHash
    {
        public string Value { get; }

        public PasswordHash(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("PasswordHash cannot be empty");

            Value = value;
        }

        public override string ToString() => Value;
    }
}
