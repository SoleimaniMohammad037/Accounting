using Accounting.ApplicationAcc.DTOs;
using Accounting.ApplicationAcc.Interfaces;
using Accounting.ApplicationAcc.UseCases;
using Accounting.UI;
using Accounting.UIAcc.Controls;
using Accounting.UIAcc.FormBases;
using Accounting.UIAcc.MainForm;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Accounting.UIAcc.UsersAndLogin
{
    public partial class frmLogin : BaseForm
    {
        private readonly IAuthService _authService;
        private readonly ICustomerService _customerService;
        private readonly ITransactionService _transactionService;
        private readonly TransactionUseCase _transactionUseCase;
        private readonly IServiceProvider _serviceProvider;
        
        public frmLogin(IAuthService authService,ICustomerService customerService,ITransactionService transactionService,TransactionUseCase transactionUseCase, IServiceProvider serviceProvider, UserSession userSession) : base(userSession)
        {
            _customerService = customerService;
            _transactionService = transactionService;
            _transactionUseCase = transactionUseCase;
            _authService = authService;
            _serviceProvider = serviceProvider;
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            var user = _authService.Login(txtUsername.Text, txtPassword.Text);
            if (user.Success)
            {
                _userSession.CurrentUser = user.UserDto;

                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show(user.ErrorMessage);
            }
        }
    }
}
