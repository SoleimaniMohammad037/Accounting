namespace Accounting.UIAcc;

partial class frmCustomers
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
        dgvCustomers = new DataGridView();
        CustomerId = new DataGridViewTextBoxColumn();
        Fullname = new DataGridViewTextBoxColumn();
        PhoneNumber = new DataGridViewTextBoxColumn();
        Email = new DataGridViewTextBoxColumn();
        btnAddNewCustomer = new ToolStripButton();
        btnEditCustomer = new ToolStripButton();
        btnDeleteCustomer = new ToolStripButton();
        btnRefresh = new ToolStripButton();
        toolStripLabel1 = new ToolStripLabel();
        txtSearch = new ToolStripTextBox();
        toolStrip1 = new ToolStrip();
        ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
        toolStrip1.SuspendLayout();
        SuspendLayout();
        // 
        // dgvCustomers
        // 
        dgvCustomers.AllowUserToAddRows = false;
        dgvCustomers.AllowUserToDeleteRows = false;
        dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvCustomers.Columns.AddRange(new DataGridViewColumn[] { CustomerId, Fullname, PhoneNumber, Email });
        dgvCustomers.Dock = DockStyle.Fill;
        dgvCustomers.Location = new Point(0, 65);
        dgvCustomers.Name = "dgvCustomers";
        dgvCustomers.ReadOnly = true;
        dgvCustomers.RowHeadersWidth = 51;
        dgvCustomers.Size = new Size(582, 288);
        dgvCustomers.TabIndex = 1;
        // 
        // CustomerId
        // 
        CustomerId.DataPropertyName = "CustomerID";
        CustomerId.HeaderText = "Column1";
        CustomerId.MinimumWidth = 6;
        CustomerId.Name = "CustomerId";
        CustomerId.ReadOnly = true;
        CustomerId.Visible = false;
        // 
        // Fullname
        // 
        Fullname.DataPropertyName = "Fullname";
        Fullname.HeaderText = "نام";
        Fullname.MinimumWidth = 6;
        Fullname.Name = "Fullname";
        Fullname.ReadOnly = true;
        // 
        // PhoneNumber
        // 
        PhoneNumber.DataPropertyName = "PhoneNumber";
        PhoneNumber.HeaderText = "تلفن همراه";
        PhoneNumber.MinimumWidth = 6;
        PhoneNumber.Name = "PhoneNumber";
        PhoneNumber.ReadOnly = true;
        // 
        // Email
        // 
        Email.DataPropertyName = "Email";
        Email.HeaderText = "ایمیل";
        Email.MinimumWidth = 6;
        Email.Name = "Email";
        Email.ReadOnly = true;
        // 
        // btnAddNewCustomer
        // 
        btnAddNewCustomer.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnAddNewCustomer.Image = Properties.Resources.Users;
        btnAddNewCustomer.ImageScaling = ToolStripItemImageScaling.None;
        btnAddNewCustomer.ImageTransparentColor = Color.Magenta;
        btnAddNewCustomer.Name = "btnAddNewCustomer";
        btnAddNewCustomer.Size = new Size(98, 62);
        btnAddNewCustomer.Text = "افزودن شخص";
        btnAddNewCustomer.TextImageRelation = TextImageRelation.ImageAboveText;
        btnAddNewCustomer.Click += btnAddNewCustomer_Click;
        // 
        // btnEditCustomer
        // 
        btnEditCustomer.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnEditCustomer.Image = Properties.Resources.editdocument;
        btnEditCustomer.ImageScaling = ToolStripItemImageScaling.None;
        btnEditCustomer.ImageTransparentColor = Color.Magenta;
        btnEditCustomer.Name = "btnEditCustomer";
        btnEditCustomer.Size = new Size(102, 62);
        btnEditCustomer.Text = "ویرایش شخص";
        btnEditCustomer.TextImageRelation = TextImageRelation.ImageAboveText;
        btnEditCustomer.Click += btnEditCustomer_Click;
        // 
        // btnDeleteCustomer
        // 
        btnDeleteCustomer.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnDeleteCustomer.Image = Properties.Resources.closeBoxRed;
        btnDeleteCustomer.ImageScaling = ToolStripItemImageScaling.None;
        btnDeleteCustomer.ImageTransparentColor = Color.Magenta;
        btnDeleteCustomer.Name = "btnDeleteCustomer";
        btnDeleteCustomer.Size = new Size(90, 62);
        btnDeleteCustomer.Text = "حذف شخص";
        btnDeleteCustomer.TextImageRelation = TextImageRelation.ImageAboveText;
        btnDeleteCustomer.Click += btnDeleteCustomer_Click;
        // 
        // btnRefresh
        // 
        btnRefresh.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        btnRefresh.Image = Properties.Resources.Refresh;
        btnRefresh.ImageScaling = ToolStripItemImageScaling.None;
        btnRefresh.ImageTransparentColor = Color.Magenta;
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(94, 62);
        btnRefresh.Text = "به روز رسانی";
        btnRefresh.TextImageRelation = TextImageRelation.ImageAboveText;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // toolStripLabel1
        // 
        toolStripLabel1.Name = "toolStripLabel1";
        toolStripLabel1.Size = new Size(56, 62);
        toolStripLabel1.Text = "جستجو:";
        // 
        // txtSearch
        // 
        txtSearch.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(100, 65);
        txtSearch.TextChanged += txtSearch_TextChanged;
        // 
        // toolStrip1
        // 
        toolStrip1.ImageScalingSize = new Size(20, 20);
        toolStrip1.Items.AddRange(new ToolStripItem[] { btnAddNewCustomer, btnEditCustomer, btnDeleteCustomer, btnRefresh, toolStripLabel1, txtSearch });
        toolStrip1.Location = new Point(0, 0);
        toolStrip1.Name = "toolStrip1";
        toolStrip1.Size = new Size(582, 65);
        toolStrip1.TabIndex = 0;
        toolStrip1.Text = "toolStrip1";
        // 
        // frmCustomers
        // 
        AutoScaleDimensions = new SizeF(8F, 18F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(582, 353);
        Controls.Add(dgvCustomers);
        Controls.Add(toolStrip1);
        Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
        FormBorderStyle = FormBorderStyle.FixedToolWindow;
        Name = "frmCustomers";
        RightToLeft = RightToLeft.Yes;
        StartPosition = FormStartPosition.CenterParent;
        Text = "فهرست اشخاص";
        Load += frmCustomers_Load;
        ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
        toolStrip1.ResumeLayout(false);
        toolStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion
    private DataGridView dgvCustomers;
    private DataGridViewTextBoxColumn CustomerId;
    private DataGridViewTextBoxColumn Fullname;
    private DataGridViewTextBoxColumn PhoneNumber;
    private DataGridViewTextBoxColumn Email;
    private ToolStripButton btnAddNewCustomer;
    private ToolStripButton btnEditCustomer;
    private ToolStripButton btnDeleteCustomer;
    private ToolStripButton btnRefresh;
    private ToolStripLabel toolStripLabel1;
    private ToolStripTextBox txtSearch;
    private ToolStrip toolStrip1;
}