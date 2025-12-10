using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Accounting.DomainAcc.Entities
{
    public class Customer
    {
        public int CustomerId { get; private set; }
        public string Fullname { get; private set; }
        public string PhoneNumber { get; private set; }
        public string? Email { get; private set; } = "";
        public string? Address { get; private set; } = "";
        public string CustomerImage { get; private set; }

        public Customer(string fullname, string phoneNumber, string customerImage, string email,string address)
        {
            Fullname = fullname;
            PhoneNumber = phoneNumber;
            CustomerImage = customerImage;
            Email = email;
            Address = address;
        }

    }
}
