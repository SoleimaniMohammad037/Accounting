using Accounting.ApplicationAcc.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.ApplicationAcc.Interfaces
{
    public interface ITransactionService
    {
        Task<List<TransactionDto>> GetAllTransactionsAsync();
        IEnumerable<TransactionDto> GetTransactionsBySearch(string parameter);
        Task<TransactionsListDto> GetTransactionByIdAsync(int id);
        Task<List<TransactionsListDto>> GetTransactionsByCustomerIDAndDateRangeAsync(int fkcustomerId, DateTime startDate, DateTime endDate, int TypeId);
        Task<List<TransactionsListDto>> GetTransactionsByDateRangeAsync(DateTime startDate, DateTime endDate, int TypeId);
        Task<bool> AddTransactionAsync(TransactionDto transactionDto);
        Task<bool> UpdateTransactionAsync(TransactionDto transactionDto);
        Task<bool> DeleteTransactionAsync(int id);
    }
}
