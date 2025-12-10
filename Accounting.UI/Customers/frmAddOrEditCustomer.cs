using Accounting.ApplicationAcc.Common.Models;
using Accounting.ApplicationAcc.DTOs;
using Accounting.ApplicationAcc.Interfaces;
using Accounting.UIAcc.Controls;
using Accounting.UIAcc.FormBases;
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

namespace Accounting.UIAcc.Customers
{
    public partial class frmAddOrEditCustomer : BaseForm
    {
        public int customerId { get; set; } = 0;
        private ICustomerService _customerService;
        private IServiceProvider _serviceProvider;
        public frmAddOrEditCustomer(IServiceProvider serviceProvider, ICustomerService customerService, UserSession userSession) : base(userSession)
        {
            InitializeComponent();
            _customerService = customerService;
            _serviceProvider = serviceProvider;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnImageSelect_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                CustomerImage.ImageLocation = ofd.FileName;
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (BaseValidator.IsFormValid(this.components))
            {
                string imgName = Guid.NewGuid().ToString() + Path.GetExtension(CustomerImage.ImageLocation);
                string directoryPath = Path.Combine(Application.StartupPath, "Images");
                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }
                string fullPath = Path.Combine(directoryPath, imgName);
                CustomerImage.Image.Save(fullPath);
                CustomerDto customerDto = new CustomerDto()
                {
                    Fullname = txtName.Text,
                    PhoneNumber = txtPhoneNumber.Text,
                    Email = txtEmail.Text,
                    Address = txtAddress.Text,
                    CustomerImage = imgName
                };
                if (customerId == 0)
                {
                    
                    var AddingCustomerResult = await _customerService.AddCustomerAsync(customerDto);

                    if (!AddingCustomerResult.Success)
                    {
                        RtlMessageBox.Show(AddingCustomerResult.ErrorMessage, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        
                        return;
                    }

                    RtlMessageBox.Show($"کاربر {AddingCustomerResult.Data.Fullname} با موفقیت اضافه شد");
                    DialogResult = DialogResult.OK;
                }
                else 
                {               
                    customerDto.CustomerId = customerId;
                    OperationResult<CustomerDto> EditingCustomerResult = await _customerService.UpdateCustomerAsync(customerDto);
                    if (!EditingCustomerResult.Success)
                    {
                        RtlMessageBox.Show(EditingCustomerResult.ErrorMessage, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    RtlMessageBox.Show($"کاربر {EditingCustomerResult.Data.Fullname} با موفقیت ویرایش شد");
                }
            }
        }

        private async void frmAddOrEditCustomer_Load(object sender, EventArgs e)
        {
            if(customerId != 0)
            {
               this.Text = "ویرایش مشتری";
                btnSave.Text = "ویرایش";
                var customer = await _customerService.GetCustomerByIdAsync(customerId);
                txtName.Text = customer.Fullname;
                txtPhoneNumber.Text = customer.PhoneNumber;
                txtEmail.Text = customer.Email;
                txtAddress.Text = customer.Address;
                CustomerImage.ImageLocation = Path.Combine(Application.StartupPath, "Images", customer.CustomerImage);
            }
        }
    }
}
