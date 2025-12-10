namespace Accounting.UIAcc.UsersAndLogin
{
    partial class frmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            LoginGroupBox = new GroupBox();
            txtPassword = new TextBox();
            txtUsername = new TextBox();
            LabelPassword = new Label();
            LabelUsername = new Label();
            btnEnter = new Button();
            UsernameValidator = new ValidationComponents.RequiredFieldValidator(components);
            PasswordValidator = new ValidationComponents.RequiredFieldValidator(components);
            LoginGroupBox.SuspendLayout();
            SuspendLayout();
            // 
            // LoginGroupBox
            // 
            LoginGroupBox.Controls.Add(txtPassword);
            LoginGroupBox.Controls.Add(txtUsername);
            LoginGroupBox.Controls.Add(LabelPassword);
            LoginGroupBox.Controls.Add(LabelUsername);
            LoginGroupBox.Location = new Point(12, 12);
            LoginGroupBox.Name = "LoginGroupBox";
            LoginGroupBox.Size = new Size(358, 123);
            LoginGroupBox.TabIndex = 0;
            LoginGroupBox.TabStop = false;
            LoginGroupBox.Text = "ورود به برنامه ";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(6, 77);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(243, 26);
            txtPassword.TabIndex = 3;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(6, 36);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(243, 26);
            txtUsername.TabIndex = 2;
            // 
            // LabelPassword
            // 
            LabelPassword.AutoSize = true;
            LabelPassword.Location = new Point(266, 80);
            LabelPassword.Name = "LabelPassword";
            LabelPassword.Size = new Size(68, 18);
            LabelPassword.TabIndex = 1;
            LabelPassword.Text = "رمز عبور :";
            // 
            // LabelUsername
            // 
            LabelUsername.AutoSize = true;
            LabelUsername.Location = new Point(255, 39);
            LabelUsername.Name = "LabelUsername";
            LabelUsername.Size = new Size(79, 18);
            LabelUsername.TabIndex = 0;
            LabelUsername.Text = "نام کاربری :";
            // 
            // btnEnter
            // 
            btnEnter.Location = new Point(267, 153);
            btnEnter.Name = "btnEnter";
            btnEnter.Size = new Size(94, 31);
            btnEnter.TabIndex = 1;
            btnEnter.Text = "ورود";
            btnEnter.UseVisualStyleBackColor = true;
            btnEnter.Click += btnEnter_Click;
            // 
            // UsernameValidator
            // 
            UsernameValidator.CancelFocusChangeWhenInvalid = false;
            UsernameValidator.ControlToValidate = txtUsername;
            UsernameValidator.ErrorMessage = "لطفا نام کاربری را وارد کنید";
            UsernameValidator.Icon = (Icon)resources.GetObject("UsernameValidator.Icon");
            // 
            // PasswordValidator
            // 
            PasswordValidator.CancelFocusChangeWhenInvalid = false;
            PasswordValidator.ControlToValidate = txtPassword;
            PasswordValidator.ErrorMessage = "لطفا رمز عبور را وارد کنید";
            PasswordValidator.Icon = (Icon)resources.GetObject("PasswordValidator.Icon");
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 199);
            Controls.Add(btnEnter);
            Controls.Add(LoginGroupBox);
            Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmLogin";
            RightToLeft = RightToLeft.Yes;
            StartPosition = FormStartPosition.CenterParent;
            Text = "ورود به برنامه :";
            Load += frmLogin_Load;
            LoginGroupBox.ResumeLayout(false);
            LoginGroupBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox LoginGroupBox;
        private TextBox txtPassword;
        private TextBox txtUsername;
        private Label LabelPassword;
        private Label LabelUsername;
        private Button btnEnter;
        private ValidationComponents.RequiredFieldValidator UsernameValidator;
        private ValidationComponents.RequiredFieldValidator PasswordValidator;
    }
}