namespace Accounting.UIAcc.UsersAndLogin
{
    partial class frmAddUser
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddUser));
            LabelNewUsername = new Label();
            LabelPassword = new Label();
            LabelRepeatPassword = new Label();
            txtNewUsername = new TextBox();
            txtPassword = new TextBox();
            txtRepeatPassword = new TextBox();
            btnAddUser = new Button();
            LabelRole = new Label();
            cbRole = new ComboBox();
            UsernameValidator = new ValidationComponents.RequiredFieldValidator(components);
            PasswordValidator = new ValidationComponents.RequiredFieldValidator(components);
            RepeatPasswordValidator = new ValidationComponents.RequiredFieldValidator(components);
            SuspendLayout();
            // 
            // LabelNewUsername
            // 
            LabelNewUsername.AutoSize = true;
            LabelNewUsername.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LabelNewUsername.Location = new Point(12, 29);
            LabelNewUsername.Name = "LabelNewUsername";
            LabelNewUsername.RightToLeft = RightToLeft.Yes;
            LabelNewUsername.Size = new Size(79, 18);
            LabelNewUsername.TabIndex = 0;
            LabelNewUsername.Text = "نام کاربری :";
            // 
            // LabelPassword
            // 
            LabelPassword.AutoSize = true;
            LabelPassword.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LabelPassword.Location = new Point(12, 83);
            LabelPassword.Name = "LabelPassword";
            LabelPassword.RightToLeft = RightToLeft.Yes;
            LabelPassword.Size = new Size(68, 18);
            LabelPassword.TabIndex = 1;
            LabelPassword.Text = "رمز عبور :";
            // 
            // LabelRepeatPassword
            // 
            LabelRepeatPassword.AutoSize = true;
            LabelRepeatPassword.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LabelRepeatPassword.Location = new Point(12, 138);
            LabelRepeatPassword.Name = "LabelRepeatPassword";
            LabelRepeatPassword.RightToLeft = RightToLeft.Yes;
            LabelRepeatPassword.Size = new Size(100, 18);
            LabelRepeatPassword.TabIndex = 2;
            LabelRepeatPassword.Text = "تکرار رمز عبور :";
            // 
            // txtNewUsername
            // 
            txtNewUsername.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNewUsername.Location = new Point(117, 26);
            txtNewUsername.Multiline = true;
            txtNewUsername.Name = "txtNewUsername";
            txtNewUsername.RightToLeft = RightToLeft.Yes;
            txtNewUsername.Size = new Size(303, 35);
            txtNewUsername.TabIndex = 3;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPassword.Location = new Point(118, 80);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.RightToLeft = RightToLeft.Yes;
            txtPassword.Size = new Size(303, 35);
            txtPassword.TabIndex = 4;
            // 
            // txtRepeatPassword
            // 
            txtRepeatPassword.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRepeatPassword.Location = new Point(117, 135);
            txtRepeatPassword.Multiline = true;
            txtRepeatPassword.Name = "txtRepeatPassword";
            txtRepeatPassword.RightToLeft = RightToLeft.Yes;
            txtRepeatPassword.Size = new Size(303, 35);
            txtRepeatPassword.TabIndex = 5;
            // 
            // btnAddUser
            // 
            btnAddUser.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddUser.Location = new Point(18, 240);
            btnAddUser.Name = "btnAddUser";
            btnAddUser.RightToLeft = RightToLeft.Yes;
            btnAddUser.Size = new Size(94, 29);
            btnAddUser.TabIndex = 6;
            btnAddUser.Text = "ثبت کاربر ";
            btnAddUser.UseVisualStyleBackColor = true;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // LabelRole
            // 
            LabelRole.AutoSize = true;
            LabelRole.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            LabelRole.Location = new Point(12, 192);
            LabelRole.Name = "LabelRole";
            LabelRole.RightToLeft = RightToLeft.Yes;
            LabelRole.Size = new Size(123, 18);
            LabelRole.TabIndex = 7;
            LabelRole.Text = "سطح دسترسی :";
            // 
            // cbRole
            // 
            cbRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cbRole.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbRole.FormattingEnabled = true;
            cbRole.Location = new Point(141, 189);
            cbRole.Name = "cbRole";
            cbRole.RightToLeft = RightToLeft.Yes;
            cbRole.Size = new Size(151, 26);
            cbRole.TabIndex = 8;
            // 
            // UsernameValidator
            // 
            UsernameValidator.CancelFocusChangeWhenInvalid = false;
            UsernameValidator.ControlToValidate = txtNewUsername;
            UsernameValidator.ErrorMessage = "نام کاربری الزامی است";
            UsernameValidator.Icon = (Icon)resources.GetObject("UsernameValidator.Icon");
            // 
            // PasswordValidator
            // 
            PasswordValidator.CancelFocusChangeWhenInvalid = false;
            PasswordValidator.ControlToValidate = txtPassword;
            PasswordValidator.ErrorMessage = "رمز عبور الزامی است";
            PasswordValidator.Icon = (Icon)resources.GetObject("PasswordValidator.Icon");
            // 
            // RepeatPasswordValidator
            // 
            RepeatPasswordValidator.CancelFocusChangeWhenInvalid = false;
            RepeatPasswordValidator.ControlToValidate = txtRepeatPassword;
            RepeatPasswordValidator.ErrorMessage = "رمز عبور را دوباره وارد کنید";
            RepeatPasswordValidator.Icon = (Icon)resources.GetObject("RepeatPasswordValidator.Icon");
            // 
            // frmAddUser
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(432, 303);
            Controls.Add(cbRole);
            Controls.Add(LabelRole);
            Controls.Add(btnAddUser);
            Controls.Add(txtRepeatPassword);
            Controls.Add(txtPassword);
            Controls.Add(txtNewUsername);
            Controls.Add(LabelRepeatPassword);
            Controls.Add(LabelPassword);
            Controls.Add(LabelNewUsername);
            Name = "frmAddUser";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "ایجاد کاربر جدید";
            Load += frmAddUser_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LabelNewUsername;
        private Label LabelPassword;
        private Label LabelRepeatPassword;
        private TextBox txtNewUsername;
        private TextBox txtPassword;
        private TextBox txtRepeatPassword;
        private Button btnAddUser;
        private Label LabelRole;
        private ComboBox cbRole;
        private ValidationComponents.RequiredFieldValidator UsernameValidator;
        private ValidationComponents.RequiredFieldValidator PasswordValidator;
        private ValidationComponents.RequiredFieldValidator RepeatPasswordValidator;
    }
}