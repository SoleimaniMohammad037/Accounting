using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.ApplicationAcc.DTOs
{
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public required string Fullname { get; set; }
        public required string PhoneNumber { get; set; }
        public string? Email { get; set; } = "";
        public string? Address { get; set; } = "";
        public required string CustomerImage { get; set; }
    }
}
