using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Accounting.ApplicationAcc.DTOs
{
    public class CustomersIDsAndNamesDto
    {
        public int CustomerID { get; set; }
        public string Fullname { get; set; }

        public override string ToString() => Fullname;
    }
}
