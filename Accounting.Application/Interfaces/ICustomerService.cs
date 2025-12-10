using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.ApplicationAcc.Common.Models;
using Accounting.ApplicationAcc.DTOs;

namespace Accounting.ApplicationAcc.Interfaces
{
    public interface ICustomerService
    {
        Task<List<CustomerDto>> GetAllCustomersAsync();
        List<CustomerDto> GetAllCustomersNames(string search="");
        List<CustomersIDsAndNamesDto> GetAllCustomersIDsAndNames(int TypeID);
        IEnumerable<CustomerDto> GetCustomersBySearch(string parameter);
        Task<CustomerDto> GetCustomerByIdAsync(int id);
        Task<OperationResult<CustomerDto>> AddCustomerAsync(CustomerDto customerdto);
        Task<OperationResult<CustomerDto>> UpdateCustomerAsync(CustomerDto customerdto);
        Task<OperationResult<CustomersIDsAndNamesDto>> DeleteCustomerAsync(int id);
    }
}
