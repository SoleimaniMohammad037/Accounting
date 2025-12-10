using Accounting.ApplicationAcc.DTOs;
using Accounting.ApplicationAcc.Interfaces;
using Accounting.ApplicationAcc.UseCases;
using Accounting.SharedAcc.Utilities;
using Accounting.UIAcc.Controls;
using Accounting.UIAcc.FormBases;
using Microsoft.Extensions.DependencyInjection;
using Stimulsoft.Report.Viewer;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Stimulsoft.Report;

namespace Accounting.UIAcc.Transactions
{
    public partial class frmReport : BaseForm
    {
        public int TypeID;
        private ICustomerService _customerService;
        private ITransactionService _transactionService;
        private TransactionUseCase _transactionUseCase;
        private IServiceProvider _serviceProvider;
        private List<CustomersIDsAndNamesDto> _masterList = new List<CustomersIDsAndNamesDto>();
        private DateTime? startDate;
        private DateTime? endDate;
        private StiViewerControl _stiViewerControl;
        public frmReport(IServiceProvider serviceProvider, ITransactionService transactionService, ICustomerService customerService, TransactionUseCase transactionUseCase, UserSession userSession) : base(userSession)
        {
            _serviceProvider = serviceProvider;
            _transactionService = transactionService;
            _transactionUseCase = transactionUseCase;
            _customerService = customerService;

            InitializeComponent();
            InitializeStiViewer();
            cbCustomer.TextUpdate += cbCustomer_TextUpdate;
            cbCustomer.Validating += cbCustomer_Validating;


        }

        private void InitializeStiViewer()
        {
            // Why: Must add viewer manually (no designer support in .NET Core)
            _stiViewerControl = new StiViewerControl
            {
                Dock = DockStyle.Fill,
                ShowToolbar = true
            };

            Controls.Add(_stiViewerControl);
        }

        private void frmReport_Load(object sender, EventArgs e)
        {
            if (_userSession.CurrentUser == null)
            {
                MessageBox.Show("ورود ناموفق کاربر");
                Close();
                return;
            }

            cbCustomer.Items.Clear();
            _masterList.Add(new CustomersIDsAndNamesDto()
            {
                CustomerID = 0,
                Fullname = "تمامی طرف حساب ها"
            });

            if (TypeID == 1)
            {
                this.Text = "گزارش دریافتی ها";
                _masterList.AddRange(_customerService.GetAllCustomersIDsAndNames(1));
                if (_masterList.Any())
                {
                    cbCustomer.DataSource = _masterList;
                    cbCustomer.DisplayMember = "Fullname";
                    cbCustomer.ValueMember = "CustomerID";
                }
            }
            else
            {
                this.Text = "گزارش پرداختی ها";
                _masterList.AddRange(_customerService.GetAllCustomersIDsAndNames(2));
                if (_masterList.Any())
                {
                    cbCustomer.DataSource = _masterList;
                    cbCustomer.DisplayMember = "Fullname";
                    cbCustomer.ValueMember = "CustomerID";
                }
            }
        }

        private DataTable DataGridViewToDataTable(DataGridView dgv)
        {
            var dt = new DataTable();

            // Create columns
            foreach (DataGridViewColumn col in dgv.Columns)
                dt.Columns.Add(col.Name, typeof(string)); // or detect type

            // Insert rows
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (!row.IsNewRow)
                {
                    var values = new object[dgv.Columns.Count];
                    for (int i = 0; i < dgv.Columns.Count; i++)
                        values[i] = row.Cells[i].Value ?? DBNull.Value;

                    dt.Rows.Add(values);
                }
            }

            return dt;
        }

        private void cbCustomer_Validating(object? sender, CancelEventArgs e)
        {

            string selectedText = cbCustomer.Text.Trim();

            // Check if the current text matches any Name in the master list of objects
            if (string.IsNullOrEmpty(selectedText) ||
                !_masterList.Any(item => item.Fullname.Equals(selectedText, StringComparison.OrdinalIgnoreCase)))
            {
                e.Cancel = true;
                RtlMessageBox.Show("لطفا یکی از افراد موجود را انتخاب کنید", "توجه",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);

                cbCustomer.Text = string.Empty;

                // Important: Reset the DataSource to the full list after validation fails
                cbCustomer.DataSource = _masterList;
                cbCustomer.DisplayMember = "Fullname";
                cbCustomer.ValueMember = "CustomerID";
            }
        }

        private void cbCustomer_TextUpdate(object? sender, EventArgs e)
        {
            string searchText = cbCustomer.Text;

            // Temporarily disable the event to avoid infinite loops during modification
            cbCustomer.TextUpdate -= cbCustomer_TextUpdate;


            // Filter the original list
            var filteredList = _masterList
                .Where(item => item.Fullname.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            // If no results, do not change the bound list (prevents index issues)
            if (filteredList.Count == 0)
            {
                cbCustomer.DroppedDown = false;
                cbCustomer.TextUpdate += cbCustomer_TextUpdate; // re-enable
                return;
            }

            cbCustomer.BeginUpdate();


            cbCustomer.DataSource = null;

            cbCustomer.DataSource = filteredList;
            cbCustomer.DisplayMember = "Fullname";
            cbCustomer.ValueMember = "CustomerID";

            // 3. Preserve user's text and cursor position
            cbCustomer.Text = searchText;
            cbCustomer.SelectionStart = searchText.Length;

            if (filteredList.Count > 0)
            {
                cbCustomer.SelectedIndex = -1;
            }


            cbCustomer.EndUpdate();



            // Defer opening to let the binding/layout finish and avoid internal index access races
            if (filteredList.Count > 0 && cbCustomer.IsHandleCreated && cbCustomer.Items.Count > 0)
            {
                BeginInvoke(new Action(() => cbCustomer.DroppedDown = true));
                cbCustomer.Text = searchText;
                cbCustomer.SelectionStart = searchText.Length;
            }


            // Re-enable the event handler
            cbCustomer.TextUpdate += cbCustomer_TextUpdate;

        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await LoadTransactionsAsync();

        }

        private async Task LoadTransactionsAsync()
        {
            if (!fromDate.MaskCompleted)
            {
                startDate = Convert.ToDateTime("1351/01/01");
                startDate = DateConvertor.ToMiladi(startDate.Value);
            }
            else
            {
                startDate = Convert.ToDateTime(fromDate.Text);
                startDate = DateConvertor.ToMiladi(startDate.Value);
            }
            if (!toDate.MaskCompleted)
            {
                endDate = Convert.ToDateTime("1551/01/01");
                endDate = DateConvertor.ToMiladi(endDate.Value);
            }
            else
            {
                endDate = Convert.ToDateTime(toDate.Text);
                endDate = DateConvertor.ToMiladi(endDate.Value);
            }

            if ((int)cbCustomer.SelectedValue > 0)
            {
                // SelectedValue returns the value of the ValueMember ("Id")
                int selectedId = (int)cbCustomer.SelectedValue;
                var chosenTransactions = await _transactionService.GetTransactionsByCustomerIDAndDateRangeAsync(selectedId, startDate.Value, endDate.Value, TypeID);

                dgvReport.AutoGenerateColumns = false;
                dgvReport.DataSource = chosenTransactions;
            }
            else
            {
                var chosenTransactions = await _transactionService.GetTransactionsByDateRangeAsync(startDate.Value, endDate.Value, TypeID);
                dgvReport.AutoGenerateColumns = false;
                dgvReport.DataSource = chosenTransactions;
            }
        }
        private void cbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void gbSearch_Enter(object sender, EventArgs e)
        {

        }

        private void fromDate_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void fromDate_Validating(object sender, CancelEventArgs e)
        {

            if (fromDate.Text.Replace("_", "").Replace(" ", "").Trim().Length > 0 && !fromDate.MaskCompleted)
            {
                MessageBox.Show("تاریخ به طور کامل وارد نشده است.");
                e.Cancel = true;
                return;
            }
            else if (fromDate.Text.Replace("_", "").Replace(" ", "").Trim().Length == 0 || fromDate.MaskCompleted)
            {
                // 2. Read the text
                string input = fromDate.Text;

                // 3. Validate format and actual date  
                // For Persian calendar use below:
                var persianCalendar = new System.Globalization.PersianCalendar();

                try
                {
                    int year = int.Parse(input.Substring(0, 4));
                    int month = int.Parse(input.Substring(5, 2));
                    int day = int.Parse(input.Substring(8, 2));

                    // Convert → if invalid, exception is thrown
                    DateTime validDate = persianCalendar.ToDateTime(year, month, day, 0, 0, 0, 0);
                }
                catch
                {
                    MessageBox.Show("تاریخ وارد شده معتبر نیست.");
                    e.Cancel = true; // Prevent leaving the control
                }
            }
        }

        private void toDate_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void toDate_Validating(object sender, CancelEventArgs e)
        {
            if (toDate.Text.Replace("_", "").Replace(" ", "").Trim().Length > 0 && !toDate.MaskCompleted)
            {
                MessageBox.Show("تاریخ به طور کامل وارد نشده است.");
                e.Cancel = true;
                return;
            }
            else if (toDate.Text.Replace("_", "").Replace(" ", "").Trim().Length == 0 || toDate.MaskCompleted)
            {
                // 2. Read the text
                string input = toDate.Text;

                // 3. Validate format and actual date  
                // For Persian calendar use below:
                var persianCalendar = new System.Globalization.PersianCalendar();

                try
                {
                    int year = int.Parse(input.Substring(0, 4));
                    int month = int.Parse(input.Substring(5, 2));
                    int day = int.Parse(input.Substring(8, 2));

                    // Convert → if invalid, exception is thrown
                    DateTime validDate = persianCalendar.ToDateTime(year, month, day, 0, 0, 0, 0);
                }
                catch
                {
                    MessageBox.Show("تاریخ وارد شده معتبر نیست.");
                    e.Cancel = true; // Prevent leaving the control
                }
            }
        }

        private void cbCustomer_Leave(object sender, EventArgs e)
        {
            // Why: Prevent backend from receiving a null selection when text doesn't match.
            var cb = cbCustomer;

            // Try finding the typed text in the items
            int index = cb.FindStringExact(cb.Text);

            if (index < 0)
            {
                //MessageBox.Show("Please choose a valid customer from the list.");
                cb.SelectedIndex = -1;
                cb.Text = string.Empty;
            }
        }

        private void btnDeleteReport_Click(object sender, EventArgs e)
        {
            if (dgvReport.CurrentRow != null)
            {
                int TransactionIndex = dgvReport.CurrentRow.Index;
                var list = (List<TransactionsListDto>)dgvReport.DataSource;
                int chosenTransactionID = int.Parse(dgvReport.CurrentRow.Cells[0].Value.ToString());
                if (RtlMessageBox.Show("آیا از حذف این گزارش مطمئن هستید؟", "توجه", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    var result = _transactionService.DeleteTransactionAsync(chosenTransactionID).Result;
                    if (result)
                    {
                        RtlMessageBox.Show("گزارش با موفقیت حذف شد", "موفقیت", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        list.RemoveAt(TransactionIndex);

                        dgvReport.DataSource = null;
                        dgvReport.DataSource = list;
                    }
                    else
                    {
                        RtlMessageBox.Show("خطا در حذف گزارش", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private async void btnUpdateReport_Click(object sender, EventArgs e)
        {
            await LoadTransactionsAsync();
        }

        private async void btnEditReport_Click(object sender, EventArgs e)
        {
            if (dgvReport.CurrentRow != null)
            {
                int chosenTransactionID = int.Parse(dgvReport.CurrentRow.Cells[0].Value.ToString());
                frmNewTransaction frmNewTransaction = _serviceProvider.GetRequiredService<frmNewTransaction>();
                frmNewTransaction.TransactionID = chosenTransactionID;
                if (frmNewTransaction.ShowDialog() == DialogResult.OK)
                {
                    await LoadTransactionsAsync();
                }
            }
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            DataTable dt = DataGridViewToDataTable(dgvReport);
            
            if (dt.Rows.Count == 0)
            {
                RtlMessageBox.Show("هیچ داده ای برای چاپ وجود ندارد.لطغا با زدن دکمه جستجو فهرست گزارش های مدنظر را انتخاب کنید", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var report = new StiReport();
            string directoryPath = Path.Combine(Application.StartupPath, "Reports");
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }
            string fullPath = Path.Combine(directoryPath, "Report.mrt");
            report.Load(fullPath);

            report.RegData("DT", dt);
            report.Compile();
            report.Render();

            _stiViewerControl.Report = report;

            report.Show();
        }
    }
}
