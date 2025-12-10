using Accounting.ApplicationAcc.DTOs;
using Accounting.ApplicationAcc.Interfaces;
using Accounting.InfrastructureAcc.Implementations;
using Accounting.UIAcc.Controls;
using Accounting.UIAcc.FormBases;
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
    public partial class frmUsers : BaseForm
    {
        private IServiceProvider _serviceProvider;
        private readonly IUserService _userService;
        public frmUsers(IServiceProvider serviceProvider, IUserService userService, UserSession userSession) : base(userSession)
        {
            _userService = userService;
            _serviceProvider = serviceProvider;
            InitializeComponent();
        }

        private async void frmUsers_Load(object sender, EventArgs e)
        {
            if (_userSession.CurrentUser == null)
            {
                MessageBox.Show("ورود ناموفق کاربر");
                Close();
                return;
            }

            if (_userSession.CurrentUser.RoleDto.RoleId != 1)
            {
                btnAddUser.Enabled = false;
                btnDeleteUser.Enabled = false;
                btnUpdateUsers.Enabled = false;
            }
            else if (_userSession.CurrentUser.RoleDto.RoleId == 1)
            {
                await LoadUsersAsync();
            }
        }

        private async void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAddUser frmAddUser = _serviceProvider.GetRequiredService<frmAddUser>();
            if (frmAddUser.ShowDialog() == DialogResult.OK)
            {
                await LoadUsersAsync();
            }
        }

        private async void dgvUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private async Task LoadUsersAsync()
        {
            dgvUsers.AutoGenerateColumns = false;
            var allUsers = await _userService.GetAllUsersAsync();
            dgvUsers.DataSource = allUsers;

        }

        private async void btnEditUser_Click(object sender, EventArgs e)
        {
            if (_userSession.CurrentUser.RoleDto.RoleId != 1)
            {
                int userId = _userSession.CurrentUser.UserId;
                frmAddUser frmAddUser = _serviceProvider.GetRequiredService<frmAddUser>();
                frmAddUser.userediting = userId;
                if (frmAddUser.ShowDialog() == DialogResult.OK)
                {
                    RtlMessageBox.Show("برای اعمال تغییرات لطفا مجددا وارد شوید");
                    Application.Exit();
                }
            }
            else if (_userSession.CurrentUser.RoleDto.RoleId == 1)
            {
                if (dgvUsers.CurrentRow != null)
                {
                    int userId = int.Parse(dgvUsers.CurrentRow.Cells[0].Value.ToString());
                    frmAddUser frmAddUser = _serviceProvider.GetRequiredService<frmAddUser>();
                    frmAddUser.userediting = userId;
                    if (frmAddUser.ShowDialog() == DialogResult.OK)
                    {
                        await LoadUsersAsync();
                        return;
                    }
                }
                else
                {
                    RtlMessageBox.Show("لطفا شخصی را انتخاب کنید");
                }
            }
        }

        private async void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null)
            {
                string name = dgvUsers.CurrentRow.Cells[1].Value.ToString();
                if (RtlMessageBox.Show($"آیا از حذف {name} مطمئن هستید؟", "توجه", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    int userid = int.Parse(dgvUsers.CurrentRow.Cells[0].Value.ToString());
                    bool result = await _userService.DeleteUser(userid);

                    if (result)
                    {
                        await LoadUsersAsync();
                    }
                    else
                    {
                        RtlMessageBox.Show("خطا در حذف مشتری");
                    }

                }
            }
            else
            {
                RtlMessageBox.Show("لطفا شخصی را انتخاب کنید");
            }
        }

        private async void btnUpdateUsers_Click(object sender, EventArgs e)
        {
            if(_userSession.CurrentUser.RoleDto.RoleId == 1)
            {
                await LoadUsersAsync();
            }
        }
    }
}
