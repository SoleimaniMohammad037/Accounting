namespace Accounting.UIAcc.UsersAndLogin
{
    partial class frmUsers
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
            UsersTool = new ToolStrip();
            btnAddUser = new ToolStripButton();
            btnEditUser = new ToolStripButton();
            btnDeleteUser = new ToolStripButton();
            btnUpdateUsers = new ToolStripButton();
            dgvUsers = new DataGridView();
            UserID = new DataGridViewTextBoxColumn();
            Username = new DataGridViewTextBoxColumn();
            RoleName = new DataGridViewTextBoxColumn();
            UsersTool.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // UsersTool
            // 
            UsersTool.ImageScalingSize = new Size(20, 20);
            UsersTool.Items.AddRange(new ToolStripItem[] { btnAddUser, btnEditUser, btnDeleteUser, btnUpdateUsers });
            UsersTool.Location = new Point(0, 0);
            UsersTool.Name = "UsersTool";
            UsersTool.Size = new Size(582, 65);
            UsersTool.TabIndex = 0;
            UsersTool.Text = "toolStrip1";
            // 
            // btnAddUser
            // 
            btnAddUser.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAddUser.Image = Properties.Resources.Users;
            btnAddUser.ImageScaling = ToolStripItemImageScaling.None;
            btnAddUser.ImageTransparentColor = Color.Magenta;
            btnAddUser.Name = "btnAddUser";
            btnAddUser.Size = new Size(82, 62);
            btnAddUser.Text = "افزودن کاربر";
            btnAddUser.TextImageRelation = TextImageRelation.ImageAboveText;
            btnAddUser.Click += btnAddUser_Click;
            // 
            // btnEditUser
            // 
            btnEditUser.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEditUser.Image = Properties.Resources.editdocument;
            btnEditUser.ImageScaling = ToolStripItemImageScaling.None;
            btnEditUser.ImageTransparentColor = Color.Magenta;
            btnEditUser.Name = "btnEditUser";
            btnEditUser.Size = new Size(86, 62);
            btnEditUser.Text = "ویرایش کاربر";
            btnEditUser.TextImageRelation = TextImageRelation.ImageAboveText;
            btnEditUser.Click += btnEditUser_Click;
            // 
            // btnDeleteUser
            // 
            btnDeleteUser.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDeleteUser.Image = Properties.Resources.closeBoxRed;
            btnDeleteUser.ImageScaling = ToolStripItemImageScaling.None;
            btnDeleteUser.ImageTransparentColor = Color.Magenta;
            btnDeleteUser.Name = "btnDeleteUser";
            btnDeleteUser.Size = new Size(74, 62);
            btnDeleteUser.Text = "حذف کاربر";
            btnDeleteUser.TextImageRelation = TextImageRelation.ImageAboveText;
            btnDeleteUser.Click += btnDeleteUser_Click;
            // 
            // btnUpdateUsers
            // 
            btnUpdateUsers.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdateUsers.Image = Properties.Resources.Refresh;
            btnUpdateUsers.ImageScaling = ToolStripItemImageScaling.None;
            btnUpdateUsers.ImageTransparentColor = Color.Magenta;
            btnUpdateUsers.Name = "btnUpdateUsers";
            btnUpdateUsers.Size = new Size(94, 62);
            btnUpdateUsers.Text = "به روز رسانی";
            btnUpdateUsers.TextImageRelation = TextImageRelation.ImageAboveText;
            btnUpdateUsers.Click += btnUpdateUsers_Click;
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Columns.AddRange(new DataGridViewColumn[] { UserID, Username, RoleName });
            dgvUsers.Location = new Point(12, 68);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersWidth = 51;
            dgvUsers.Size = new Size(558, 273);
            dgvUsers.TabIndex = 1;
            dgvUsers.CellContentClick += dgvUsers_CellContentClick;
            // 
            // UserID
            // 
            UserID.DataPropertyName = "UserId";
            UserID.HeaderText = "Column1";
            UserID.MinimumWidth = 6;
            UserID.Name = "UserID";
            UserID.ReadOnly = true;
            UserID.Visible = false;
            // 
            // Username
            // 
            Username.DataPropertyName = "Username";
            Username.HeaderText = "نام کاربری";
            Username.MinimumWidth = 6;
            Username.Name = "Username";
            Username.ReadOnly = true;
            // 
            // RoleName
            // 
            RoleName.DataPropertyName = "RoleName";
            RoleName.HeaderText = "سطح دسترسی";
            RoleName.MinimumWidth = 6;
            RoleName.Name = "RoleName";
            RoleName.ReadOnly = true;
            // 
            // frmUsers
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 353);
            Controls.Add(dgvUsers);
            Controls.Add(UsersTool);
            Name = "frmUsers";
            RightToLeft = RightToLeft.Yes;
            StartPosition = FormStartPosition.CenterParent;
            Text = "frmUsers";
            Load += frmUsers_Load;
            UsersTool.ResumeLayout(false);
            UsersTool.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip UsersTool;
        private ToolStripButton btnAddUser;
        private ToolStripButton btnEditUser;
        private ToolStripButton btnDeleteUser;
        private ToolStripButton btnUpdateUsers;
        private DataGridView dgvUsers;
        private DataGridViewTextBoxColumn UserID;
        private DataGridViewTextBoxColumn Username;
        private DataGridViewTextBoxColumn RoleName;
    }
}