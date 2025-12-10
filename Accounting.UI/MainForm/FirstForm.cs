using Accounting.ApplicationAcc.DTOs;
using Accounting.ApplicationAcc.Interfaces;
using Accounting.ApplicationAcc.UseCases;
using Accounting.SharedAcc.Utilities;
using Accounting.UIAcc.Controls;
using Accounting.UIAcc.FormBases;
using Accounting.UIAcc.Transactions;
using Accounting.UIAcc.UsersAndLogin;
using Microsoft.Extensions.DependencyInjection;
using Stimulsoft.Report.Viewer;
using Stimulsoft.Report;

namespace Accounting.UIAcc.MainForm
{
    public partial class FirstForm : BaseForm
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ICustomerService _customerService;
        private TransactionUseCase _transactionUseCase;
        private ITransactionService _transactionService;
        private IUserService _userService;
        
        public FirstForm(IServiceProvider serviceProvider ,ICustomerService customerService, TransactionUseCase transactionUseCase, ITransactionService transactionService, IUserService userService, UserSession userSession) : base(userSession)
        {
            InitializeComponent();
            
            _serviceProvider = serviceProvider;
            _customerService = customerService;
            _transactionUseCase = transactionUseCase;
            _transactionService = transactionService;
            _userService = userService;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LabelDateShamsi.Text = DateConvertor.ToShamsi(DateTime.Now);
            
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            frmCustomers frmCustomers = _serviceProvider.GetRequiredService<frmCustomers>();
            frmCustomers.ShowDialog();
        }

        private void btnTransaction_Click(object sender, EventArgs e)
        {
            frmNewTransaction frmNewTransaction = _serviceProvider.GetRequiredService<frmNewTransaction>();
            frmNewTransaction.ShowDialog();
        }

        private void btnReportPay_Click(object sender, EventArgs e)
        {
            frmReport frmReport = _serviceProvider.GetRequiredService<frmReport>();
            frmReport.TypeID = 2;
            frmReport.ShowDialog();
        }

        private void btnReportReceive_Click(object sender, EventArgs e)
        {
            frmReport frmReport = _serviceProvider.GetRequiredService<frmReport>();
            frmReport.TypeID = 1;
            frmReport.ShowDialog();
        }

        private void currentTime_Tick(object sender, EventArgs e)
        {
            LabelTime.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void btnUserSettings_Click(object sender, EventArgs e)
        {
            frmUsers frmUsers = _serviceProvider.GetRequiredService<frmUsers>();
            
            frmUsers.ShowDialog();
        }
    }
}
