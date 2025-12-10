using Accounting.ApplicationAcc.DTOs;
using Accounting.ApplicationAcc.Interfaces;
using Accounting.InfrastructureAcc.Data;
using Accounting.InfrastructureAcc.DBModels;
using Accounting.SharedAcc.Utilities;
using Microsoft.EntityFrameworkCore;
using Accounting.DomainAcc.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.InfrastructureAcc.Implementations
{
    public class TransactionService : ITransactionService
    {
        private readonly IDbContextFactory<AccountingDBContext> _dbContextFactory;
        public TransactionService(IDbContextFactory<AccountingDBContext> dbContextFactory)
        {
            _dbContextFactory = dbContextFactory;
        }
        public async Task<bool> AddTransactionAsync(TransactionDto transactionDto)
        {
            try
            {
                using var _db = _dbContextFactory.CreateDbContext();
                
                var transaction = new TblTransaction()
                {
                    FkcustomerId = transactionDto.CustomerDto.CustomerId,
                    FktransactionTypeId = transactionDto.TransactionTypeDto.TypeID,
                    Amount = transactionDto.Amount.Value,
                    Tax = transactionDto.Tax?.Value,
                    Discount = transactionDto.Discount?.Value,
                    Description = transactionDto.Description,
                    CreatedTime = transactionDto.CreatedTime,
                    Total = transactionDto.Total?.Value
                };
                _db.TblTransactions.Add(transaction);
                await _db.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }

        }

        public Task<bool> DeleteTransactionAsync(int id)
        {
            try
            {
                using var _db = _dbContextFactory.CreateDbContext();
                
                var selectedReport = _db.TblTransactions.FirstOrDefault(t => t.TransactionId == id);
                _db.TblTransactions.Remove(selectedReport);
                _db.SaveChanges();
                return Task.FromResult(true);
            }
            catch
            {
                return Task.FromResult(false);
            }
        }

        public Task<List<TransactionDto>> GetAllTransactionsAsync()
        {
            throw new NotImplementedException();
        }

        public async Task<TransactionsListDto> GetTransactionByIdAsync(int id)
        {
                using var _db = _dbContextFactory.CreateDbContext();
                var transaction = await _db.ViewTransactions
                    .Where(t => t.TransactionId == id)
                    .Select(t => new TransactionsListDto
                    {
                        TransactionId = t.TransactionId,
                        CustomerId = t.FkcustomerId,
                        CustomerName = t.Fullname,
                        TypeID = t.FktransactionTypeId,
                        TypeName = t.TypeName,
                        Description = t.Description,
                        Amount = new Money(t.Amount),
                        Tax = new Money(t.Tax??0),
                        Discount = new Money(t.Discount??0),
                        Total = new Money(t.Total??0),
                        CreatedDate = DateConvertor.ToShamsi(t.CreatedTime.Value)
                    }).FirstOrDefaultAsync();
                return transaction;
            
        }

        public async Task<List<TransactionsListDto>> GetTransactionsByCustomerIDAndDateRangeAsync(int fkcustomerId, DateTime startDate, DateTime endDate, int TypeId)
        {
            using var _db = _dbContextFactory.CreateDbContext();
            var transactions = await _db.ViewTransactions 
                .Where(t => t.FkcustomerId == fkcustomerId 
                            && t.CreatedTime >= startDate 
                            && t.CreatedTime <= endDate
                            && t.FktransactionTypeId == TypeId)
                .Select(t => new TransactionsListDto
                {
                    TransactionId = t.TransactionId,
                    CustomerId = t.FkcustomerId,
                    CustomerName = t.Fullname,
                    TypeID = t.FktransactionTypeId,
                    TypeName = t.TypeName,
                    Description = t.Description,
                    Amount = new Money(t.Amount), 
                    Tax = new Money(t.Tax ?? 0),
                    Discount = new Money(t.Discount ?? 0),
                    Total = new Money(t.Total ?? 0),
                    CreatedDate = DateConvertor.ToShamsi(t.CreatedTime.Value)
                }).ToListAsync();
            return transactions;
        }

        public async Task<List<TransactionsListDto>> GetTransactionsByDateRangeAsync(DateTime startDate, DateTime endDate, int TypeId)
        {
            using var _db = _dbContextFactory.CreateDbContext();
            var transactions = await _db.ViewTransactions
                .Where(t => 
                             t.CreatedTime >= startDate
                            && t.CreatedTime <= endDate
                            && t.FktransactionTypeId == TypeId)
                .Select(t => new TransactionsListDto
                {
                    TransactionId = t.TransactionId,
                    CustomerId = t.FkcustomerId,
                    CustomerName = t.Fullname,
                    TypeID = t.FktransactionTypeId,
                    TypeName = t.TypeName,
                    Description = t.Description,
                    Amount = new Money(t.Amount),
                    Tax = new Money(t.Tax ?? 0),
                    Discount = new Money(t.Discount ?? 0),
                    Total = new Money(t.Total ?? 0),
                    CreatedDate = DateConvertor.ToShamsi(t.CreatedTime.Value)
                }).ToListAsync();
            return transactions;
        }

        public IEnumerable<TransactionDto> GetTransactionsBySearch(string parameter)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateTransactionAsync(TransactionDto transactionDto)
        {
            try
            {
                using var _db = _dbContextFactory.CreateDbContext();
                
                var editedTransaction = _db.TblTransactions.Where(x=>x.TransactionId == transactionDto.TransactionID).FirstOrDefault();
                editedTransaction.FkcustomerId = transactionDto.CustomerDto.CustomerId;
                editedTransaction.FktransactionTypeId = transactionDto.TransactionTypeDto.TypeID;
                editedTransaction.Amount = transactionDto.Amount.Value;
                editedTransaction.Tax = transactionDto.Tax?.Value;
                editedTransaction.Discount = transactionDto.Discount?.Value;
                editedTransaction.Description = transactionDto.Description;
                editedTransaction.Total = transactionDto.Total?.Value;
                editedTransaction.CreatedTime = transactionDto.CreatedTime;
                await _db.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
