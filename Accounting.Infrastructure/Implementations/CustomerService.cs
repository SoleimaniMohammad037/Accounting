using Accounting.ApplicationAcc.Common.Models;
using Accounting.ApplicationAcc.DTOs;
using Accounting.ApplicationAcc.Interfaces;
using Accounting.DomainAcc.Entities;
using Accounting.InfrastructureAcc.Data;
using Accounting.InfrastructureAcc.DBModels;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;


namespace Accounting.InfrastructureAcc.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly IDbContextFactory<AccountingDBContext> _dbContextFactory;
        public CustomerService(IDbContextFactory<AccountingDBContext> dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }

        public async Task<OperationResult<CustomerDto>> AddCustomerAsync(CustomerDto customerdto)
        {
            try
            {
                using var _db = _dbContextFactory.CreateDbContext();

                var customer = new TblCustomer()
                {
                    Fullname = customerdto.Fullname,
                    PhoneNumber = customerdto.PhoneNumber,
                    Email = customerdto.Email,
                    Address = customerdto.Address,
                    CustomerImage = customerdto.CustomerImage
                };
                _db.TblCustomers.Add(customer);
                await _db.SaveChangesAsync();
                return OperationResult<CustomerDto>.Ok(customerdto);

            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is SqlException sqlEx)
                {
                    // Error codes 2627 or 2601 indicate a unique constraint violation
                    if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                    {

                        string exceptionMessage = sqlEx.Message;

                        // --- Check the Email Constraint ---
                        if (exceptionMessage.Contains("UQ_tblCustomerEmail"))
                        {
                            return OperationResult<CustomerDto>.Fail($"ایمیل وارد شده : {customerdto.Email} موجود است . لطفا ایمیل دیگری وارد کنید");

                        }

                        // --- Check the Phone Constraint ---
                        else if (exceptionMessage.Contains("UQ_tblCustomerPhone"))
                        {
                            return OperationResult<CustomerDto>.Fail($"تلفن همراه وارد شده : {customerdto.PhoneNumber} موجود است . لطفا شماره دیگری وارد کنید");

                        }
                    }
                }
                return OperationResult<CustomerDto>.Fail("خطای ناخواسته ! لطفا دوباره تلاش کنید");
            }

        }

        public async Task<OperationResult<CustomersIDsAndNamesDto>> DeleteCustomerAsync(int id)
        {
            using var _db = _dbContextFactory.CreateDbContext();
            var selectedCustomer = await _db.TblCustomers.FirstOrDefaultAsync(x => x.CustomerId == id);
            var customerNameDto = new CustomersIDsAndNamesDto
            {
                CustomerID = selectedCustomer.CustomerId,
                Fullname = selectedCustomer.Fullname
            };
            try
            {

                _db.TblCustomers.Remove(selectedCustomer);
                await _db.SaveChangesAsync();
                return OperationResult<CustomersIDsAndNamesDto>.Ok(customerNameDto);
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is SqlException sqlEx)
                {
                    if (sqlEx.Number == 547)
                    {
                        return OperationResult<CustomersIDsAndNamesDto>.Fail($"برای حذف طرف حساب باید ابتدا تمامی تراکنش های {customerNameDto.Fullname} را حذف کنید");
                    }

                }

                return OperationResult<CustomersIDsAndNamesDto>.Fail("خطای ناخواسته ! لطفا دوباره تلاش کنید");
            }
        }

        public async Task<List<CustomerDto>> GetAllCustomersAsync()
        {
            using var _db = _dbContextFactory.CreateDbContext();
            return await _db.TblCustomers.AsNoTracking().Select(a => new CustomerDto { CustomerId = a.CustomerId, Fullname = a.Fullname, PhoneNumber = a.PhoneNumber, Email = a.Email, CustomerImage = a.CustomerImage }).ToListAsync();

        }

        public List<CustomerDto> GetAllCustomersNames(string search = "")
        {
            using var _db = _dbContextFactory.CreateDbContext();
            if (search == "")
            {
                return _db.TblCustomers.Select(a => new CustomerDto { CustomerId = a.CustomerId, Fullname = a.Fullname, PhoneNumber = a.PhoneNumber, CustomerImage = a.CustomerImage }).ToList();
            }
            return _db.TblCustomers.Where(x => x.Fullname.Contains(search)).Select(a => new CustomerDto { CustomerId = a.CustomerId, Fullname = a.Fullname, PhoneNumber = a.PhoneNumber, CustomerImage = a.CustomerImage }).ToList();
        }
        public List<CustomersIDsAndNamesDto> GetAllCustomersIDsAndNames(int TypeID)
        {
            using var _db = _dbContextFactory.CreateDbContext();

            return _db.ViewTransactions
                .Where(x => x.FktransactionTypeId == TypeID)
                .Select(x => new { x.FkcustomerId, x.Fullname })
                .Distinct()
                .Select(a => new CustomersIDsAndNamesDto { CustomerID = a.FkcustomerId, Fullname = a.Fullname })
                .ToList();
        }

        public async Task<CustomerDto> GetCustomerByIdAsync(int id)
        {
            using var _db = _dbContextFactory.CreateDbContext();
            var selectedCustomer = await _db.TblCustomers.AsNoTracking().FirstOrDefaultAsync(x => x.CustomerId == id);
            return new CustomerDto()
            {
                CustomerId = selectedCustomer.CustomerId,
                Fullname = selectedCustomer.Fullname,
                PhoneNumber = selectedCustomer.PhoneNumber,
                CustomerImage = selectedCustomer.CustomerImage,
                Email = selectedCustomer.Email,
                Address = selectedCustomer.Address
            };
        }

        public IEnumerable<CustomerDto> GetCustomersBySearch(string parameter)
        {
            using var _db = _dbContextFactory.CreateDbContext();
            return _db.TblCustomers.Where(x => x.Fullname.Contains(parameter) || x.PhoneNumber.Contains(parameter) || x.Email.Contains(parameter)).Select(a => new CustomerDto { CustomerId = a.CustomerId, Fullname = a.Fullname, PhoneNumber = a.PhoneNumber, Email = a.Email, CustomerImage = a.CustomerImage }).ToList();
        }


        public async Task<OperationResult<CustomerDto>> UpdateCustomerAsync(CustomerDto customerdto)
        {
            try
            {
                using var _db = _dbContextFactory.CreateDbContext();
                var selectedCustomer = await _db.TblCustomers.FirstOrDefaultAsync(x => x.CustomerId == customerdto.CustomerId);
                selectedCustomer.Fullname = customerdto.Fullname;
                selectedCustomer.PhoneNumber = customerdto.PhoneNumber;
                selectedCustomer.Email = customerdto.Email;
                selectedCustomer.Address = customerdto.Address;
                selectedCustomer.CustomerImage = customerdto.CustomerImage;
                await _db.SaveChangesAsync();
                return OperationResult<CustomerDto>.Ok(customerdto);
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is SqlException sqlEx)
                {
                    // Error codes 2627 or 2601 indicate a unique constraint violation
                    if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                    {

                        string exceptionMessage = sqlEx.Message;

                        // --- Check the Email Constraint ---
                        if (exceptionMessage.Contains("UQ_tblCustomerEmail"))
                        {
                            return OperationResult<CustomerDto>.Fail($"ایمیل وارد شده : {customerdto.Email} موجود است . لطفا ایمیل دیگری وارد کنید");

                        }

                        // --- Check the Phone Constraint ---
                        else if (exceptionMessage.Contains("UQ_tblCustomerPhone"))
                        {
                            return OperationResult<CustomerDto>.Fail($"تلفن همراه وارد شده : {customerdto.PhoneNumber} موجود است . لطفا شماره دیگری وارد کنید");

                        }
                    }
                }
                return OperationResult<CustomerDto>.Fail("خطای ناخواسته ! لطفا دوباره تلاش کنید");
            }
        }
    }
}
