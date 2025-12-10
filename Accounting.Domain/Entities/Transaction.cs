using Accounting.DomainAcc.Exceptions;
using Accounting.DomainAcc.ValueObjects;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.DomainAcc.Entities
{
    public class Transaction
    {
        public int TransactionID { get; private set; }
        public Customer Customer { get; private set; }
        public TransactionType TransactionType { get; private set; }
        public string Description { get; private set; } = "";
        public Money Amount { get; private set; } 
        public Money Tax { get; private set; } = new Money(0m);
        public Money Discount { get; private set; } = new Money(0m);
        public Money Total => Amount + Tax - Discount;
        public DateTime CreatedTime {  get; private set; }

        public Transaction(Customer customer,TransactionType transactionType,string description,Money amount,Money tax,Money discount)
        {
            Customer=customer;
            TransactionType=transactionType;
            Description=description;
            Amount=amount;
            Tax=tax;
            Discount=discount;
            CreatedTime = DateTime.Now;
            TaxAndDiscountValidate();
        }
        private void TaxAndDiscountValidate()
        {
            if (Tax > Amount)
                throw new DomainException("مبلغ مالیات باید کمتر از مبلغ اولیه باشد");

            if (Discount > Amount)
                throw new DomainException("مبلغ تخفیف باید کمتر از مبلغ اولیه باشد");

            if (Total < new Money(0m))
                throw new DomainException("مبلغ پرداختی باید بیشتر از صفر باشد");
        }
    }
}
