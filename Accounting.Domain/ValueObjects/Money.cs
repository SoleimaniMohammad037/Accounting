using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Accounting.DomainAcc.ValueObjects
{
    public record Money : IComparable<Money>
    {
        private static string ToPersianDigits(string input)
        {
            return input
                .Replace('0', '۰')
                .Replace('1', '۱')
                .Replace('2', '۲')
                .Replace('3', '۳')
                .Replace('4', '۴')
                .Replace('5', '۵')
                .Replace('6', '۶')
                .Replace('7', '۷')
                .Replace('8', '۸')
                .Replace('9', '۹');
        }

        public decimal Value { get; }
        public Money(decimal value) => Value = value;
        public int CompareTo(Money? other)
        {
            return Value.CompareTo(other.Value);
        }

        public static Money operator +(Money a, Money b) => new Money(a.Value + b.Value);
        public static Money operator -(Money a, Money b) => new Money(a.Value - b.Value);
        public static bool operator >(Money a, Money b) => a.Value > b.Value;
        public static bool operator <(Money a, Money b) => a.Value < b.Value;

        /*public override string ToString() => string.Format(PersianCulture, "{0:N0}", Value);*/ /*Value.ToString("N0");*/

        public override string ToString()
        {
            string formatted = Value.ToString("#,0", new CultureInfo("en-US"));
            return ToPersianDigits(formatted);
        }
    }
}
