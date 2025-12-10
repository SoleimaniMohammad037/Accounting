using Accounting.ApplicationAcc.DTOs;
using Accounting.DomainAcc.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Accounting.DomainAcc.Entities;
using System.Reflection.Metadata.Ecma335;

namespace Accounting.ApplicationAcc.UseCases
{
    public class TransactionUseCase
    {
        public TransactionDto CreateTransaction(CustomerDto customerdto,TransactionTypeDto transactionTypeDto,string description,decimal amount,decimal tax,decimal discount)
        {
            Customer customer = new Customer(customerdto.Fullname, customerdto.PhoneNumber, customerdto.CustomerImage, customerdto.Email, customerdto.Address);
            TransactionType transactionType = new TransactionType(transactionTypeDto.TypeID,transactionTypeDto.TypeName);
            var TransactionCreated = new Transaction(customer,transactionType,description,new Money(amount),new Money(tax),new Money(discount));
            return new TransactionDto()
            {
                CustomerDto = customerdto,
                TransactionTypeDto = transactionTypeDto,
                Description = description,
                Amount = TransactionCreated.Amount,
                Tax = TransactionCreated.Tax,
                Discount = TransactionCreated.Discount,
                CreatedTime = TransactionCreated.CreatedTime
            };
        }
    }
}
