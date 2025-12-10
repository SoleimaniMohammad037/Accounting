using Accounting.ApplicationAcc.DTOs;
using Accounting.ApplicationAcc.Interfaces;
using Accounting.ApplicationAcc.UseCases;
using Accounting.DomainAcc.Exceptions;
using Accounting.InfrastructureAcc.Implementations;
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

namespace Accounting.UIAcc.UsersAndLogin
{
    public partial class frmAddUser : BaseForm
    {
        private List<RoleDto> _masterList = new List<RoleDto>();
        private readonly IUserService _userService;
        private readonly UserUseCase _userUseCase;
        public int userediting { get; set; } = 0;
        public frmAddUser(IUserService userService,UserUseCase userUseCase, UserSession userSession) : base(userSession)
        {
            _userService = userService;
            _userUseCase = userUseCase;
            InitializeComponent();
        }

        private async void frmAddUser_Load(object sender, EventArgs e)
        {
            if (_userSession.CurrentUser == null)
            {
                MessageBox.Show("ورود ناموفق کاربر");
                Close();
                return;
            }

            cbRole.Items.Clear();
            _masterList.Add(new RoleDto()
            {
                RoleId = 0,
                RoleName = "انتخاب کنید"
            });

            _masterList.AddRange(await _userService.GetAllRolesAsync());
            if (_masterList.Any())
            {
                cbRole.DataSource = _masterList;
                cbRole.DisplayMember = "RoleName";
                cbRole.ValueMember = "RoleId";
            }

            if(userediting != 0)
            {
                this.Text = "ویرایش کاربر ";
                btnAddUser.Text = "ویرایش کاربر";
                var userdto = await _userService.GetUserByUserId(userediting);
                txtNewUsername.Text = userdto.Username;
                cbRole.SelectedValue = userdto.RoleDto.RoleId;
                cbRole.Text = userdto.RoleDto.RoleName;
                cbRole.Enabled = false;
                txtNewUsername.Enabled = false;
            }
        }

        private async void btnAddUser_Click(object sender, EventArgs e)
        {
            if (BaseValidator.IsFormValid(this.components))
            {
                if((int)cbRole.SelectedValue == 0)
                {
                    RtlMessageBox.Show("نقش کاربری را انتخاب کنید");
                    return;
                }

                if(txtPassword.Text != txtRepeatPassword.Text)
                {
                    RtlMessageBox.Show("رمزعبور های واردشده یکی نیستند");
                    return;
                }

                var newuser = _userUseCase.CreateUser(txtNewUsername.Text, txtPassword.Text, (int)cbRole.SelectedValue, cbRole.Text);

                if (userediting != 0)
                {

                    var edituserDto = await _userService.UpdateUser(newuser);
                    if (!edituserDto.Success)
                    {
                        RtlMessageBox.Show("لطفا دوباره تلاش کنید", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    RtlMessageBox.Show("رمزعبور با موفقیت ویرایش شد");
                    DialogResult = DialogResult.OK;
                    this.Close();

                }
                else
                {
                    try
                    {
                        var newuserDto = await _userService.CreateUser(newuser);
                        if (!newuserDto.Success)
                        {
                            RtlMessageBox.Show(newuserDto.ErrorMessage, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                            return;
                        }
                        RtlMessageBox.Show("کاربر با موفقیت ثبت شد");
                        DialogResult = DialogResult.OK;
                        this.Close();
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
    }
}
