using Accounting.ApplicationAcc;
using Accounting.ApplicationAcc.Interfaces;
using Accounting.UIAcc.Controls;
using Accounting.UIAcc.Customers;
using Accounting.UIAcc.FormBases;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using Accounting.ApplicationAcc.DTOs;

namespace Accounting.UIAcc
{
    public partial class frmCustomers : BaseForm
    {
        private readonly ICustomerService _customerService;
        private IServiceProvider _serviceProvider;
        public frmCustomers(IServiceProvider serviceProvider, ICustomerService customerService, UserSession userSession) : base(userSession)
        {
            InitializeComponent();
            _customerService = customerService;
            _serviceProvider = serviceProvider;
        }

        private async void frmCustomers_Load(object sender, EventArgs e)
        {
            if (_userSession.CurrentUser == null)
            {
                MessageBox.Show("ورود ناموفق کاربر");
                Close();
                return;
            }

            await LoadCustomersAsync();
        }

        private async Task LoadCustomersAsync()
        {
            dgvCustomers.AutoGenerateColumns = false;
            var allCustomers = await _customerService.GetAllCustomersAsync();
            dgvCustomers.DataSource = allCustomers;
            
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvCustomers.DataSource = _customerService.GetCustomersBySearch(txtSearch.Text);
        }

        private async void btnDeleteCustomer_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow != null)
            {
                string name = dgvCustomers.CurrentRow.Cells[1].Value.ToString();
                if (RtlMessageBox.Show($"آیا از حذف {name} مطمئن هستید؟", "توجه", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    int customerId = int.Parse(dgvCustomers.CurrentRow.Cells[0].Value.ToString());
                    CustomerDto chosenCustomer = await _customerService.GetCustomerByIdAsync(customerId);
                    string imageFile = chosenCustomer.CustomerImage;
                    if (!string.IsNullOrEmpty(imageFile))
                    {
                        string directoryPath = Path.Combine(Application.StartupPath, "Images");
                        string imagePath = Path.Combine(directoryPath, imageFile);
                        if (File.Exists(imagePath))
                        {
                            try
                            {
                                File.Delete(imagePath);
                            }
                            catch (Exception ex)
                            {
                                // Critical: file locked or permissions
                                MessageBox.Show("حذف تصویر ناموفق بود " + ex.Message);
                            }
                        }
                    }
                    var result = await _customerService.DeleteCustomerAsync(customerId);

                    if (!result.Success)
                    {
                        RtlMessageBox.Show(result.ErrorMessage, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        return;
                    }
                    RtlMessageBox.Show($"کاربر {result.Data.Fullname} با موفقیت حذف شد");

                }
            }
            else
            {
                RtlMessageBox.Show("لطفا شخصی را انتخاب کنید");
            }
        }

        private async void btnAddNewCustomer_Click(object sender, EventArgs e)
        {
            frmAddOrEditCustomer frmAddOrEditCustomer = _serviceProvider.GetRequiredService<frmAddOrEditCustomer>();
            if (frmAddOrEditCustomer.ShowDialog() == DialogResult.OK)
            {
                await LoadCustomersAsync();
            }
        }

        private async void btnEditCustomer_Click(object sender, EventArgs e)
        {
            if(dgvCustomers.CurrentRow != null)
            {
                int customerId = int.Parse(dgvCustomers.CurrentRow.Cells[0].Value.ToString());
                frmAddOrEditCustomer frmAddOrEditCustomer = _serviceProvider.GetRequiredService<frmAddOrEditCustomer>();
                frmAddOrEditCustomer.customerId = customerId;
                if (frmAddOrEditCustomer.ShowDialog() == DialogResult.OK)
                {
                    await LoadCustomersAsync();
                }
            }
            else
            {
                RtlMessageBox.Show("لطفا شخصی را انتخاب کنید");
            }
        }
    }
}
