using Accounting.ApplicationAcc.DTOs;
using Accounting.ApplicationAcc.Interfaces;
using Accounting.ApplicationAcc.UseCases;
using Accounting.DomainAcc.Exceptions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ValidationComponents;
using Accounting.DomainAcc.ValueObjects;
using Accounting.UIAcc.FormBases;
using Accounting.UIAcc.Controls;

namespace Accounting.UIAcc.Transactions
{
    public partial class frmNewTransaction : BaseForm
    {
        private ICustomerService _customerService;
        private TransactionUseCase _transactionUseCase;
        private ITransactionService _transactionService;
        public int TransactionID = 0;
        private int chosenCustomerId;
        public frmNewTransaction(ICustomerService customerService, TransactionUseCase transactionUseCase, ITransactionService transactionService, UserSession userSession) : base(userSession)
        {
            _transactionUseCase = transactionUseCase;
            InitializeComponent();
            _customerService = customerService;
            _transactionService = transactionService;
        }

        private async void frmNewTransaction_Load(object sender, EventArgs e)
        {
            if (_userSession.CurrentUser == null)
            {
                MessageBox.Show("ورود ناموفق کاربر");
                Close();
                return;
            }

            dgvCustomers.AutoGenerateColumns = false;
            dgvCustomers.DataSource = _customerService.GetAllCustomersNames();
            if (TransactionID != 0)
            {
                var selectedtransaction = await _transactionService.GetTransactionByIdAsync(TransactionID);
                InitialAmount.Value = selectedtransaction.Amount.Value;
                Tax.Value = selectedtransaction.Tax?.Value ?? 0;
                Discount.Value = selectedtransaction.Discount?.Value ?? 0;
                txtDescription.Text = selectedtransaction.Description;
                rbPay.Checked = selectedtransaction.TypeID == 2;
                rbReceive.Checked = selectedtransaction.TypeID == 1;
                txtName.Text = selectedtransaction.CustomerName;

                chosenCustomerId = selectedtransaction.CustomerId;
                this.Text = "ویرایش تراکنش";
                btnSave.Text = "ویرایش";
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            dgvCustomers.AutoGenerateColumns = false;
            dgvCustomers.DataSource = _customerService.GetAllCustomersNames(SearchCustomerNames.Text);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtName.Text = dgvCustomers.CurrentRow.Cells[1].Value.ToString();
        }

        private void InitialAmount_ValueChanged(object sender, EventArgs e)
        {

        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (BaseValidator.IsFormValid(this.components))
            {
                if (rbPay.Checked || rbReceive.Checked)
                {
                    try
                    {
                        if (dgvCustomers.CurrentRow != null)
                        {
                            chosenCustomerId = int.Parse(dgvCustomers.CurrentRow.Cells[0].Value.ToString());
                        }
                        
                        var customerdto = await _customerService.GetCustomerByIdAsync(chosenCustomerId);
                        int TypeID = (rbPay.Checked) ? 2 : 1;
                        string TypeName = (rbPay.Checked) ? "هزینه" : "درآمد";
                        var transactiontypedto = new TransactionTypeDto()
                        {
                            TypeID = TypeID,
                            TypeName = TypeName
                        };
                        string description = txtDescription.Text;
                        decimal amount = InitialAmount.Value;
                        decimal tax = Tax.Value;
                        decimal discount = Discount.Value;
                        TransactionDto transactionDto = _transactionUseCase.CreateTransaction(customerdto, transactiontypedto, description, amount, tax, discount);
                        if (TransactionID == 0)
                        {
                            bool result = await _transactionService.AddTransactionAsync(transactionDto);
                            if (result)
                            {
                                RtlMessageBox.Show("تراکنش با موفقیت ثبت شد");
                                this.Close();
                            }
                            else
                            {
                                RtlMessageBox.Show("خطایی در ثبت تراکنش رخ داده است،لطفا مجددا تلاش کنید");
                            }
                        }
                        else
                        {
                            transactionDto.TransactionID = TransactionID;
                            bool result = await _transactionService.UpdateTransactionAsync(transactionDto);
                            if (result)
                            {
                                RtlMessageBox.Show("تراکنش با موفقیت ویرایش شد");
                                this.Close();
                            }
                            else
                            {
                                RtlMessageBox.Show("خطایی در ویرایش تراکنش رخ داده است،لطفا مجددا تلاش کنید");
                            }
                        }
                    }
                    catch (DomainException ex)
                    {
                        RtlMessageBox.Show(ex.Message);
                    }
                    catch (Exception ex)
                    {
                        RtlMessageBox.Show($"خطایی رخ داده است،لطفا مجددا تلاش کنید\n{ex.Message}");
                    }
                }
            }
        }

        private void dgvCustomers_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            dgvCustomers.ClearSelection();
            dgvCustomers.CurrentCell = null;
        }
    }
}
