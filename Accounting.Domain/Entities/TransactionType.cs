using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.DomainAcc.Entities
{
    public class TransactionType
    {
        public int TypeID { get; set; }
        public string TypeName { get; set; }
        public TransactionType(int  typeID, string typeName)
        {
            TypeID = typeID;
            TypeName = typeName;
        }
    }
}
