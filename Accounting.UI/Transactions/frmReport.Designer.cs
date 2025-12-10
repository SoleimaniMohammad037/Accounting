namespace Accounting.UIAcc.Transactions
{
    partial class frmReport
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmReport));
            toolStrip1 = new ToolStrip();
            btnEditReport = new ToolStripButton();
            btnDeleteReport = new ToolStripButton();
            btnUpdateReport = new ToolStripButton();
            btnPrintReport = new ToolStripButton();
            gbSearch = new GroupBox();
            btnSearch = new Button();
            toDate = new MaskedTextBox();
            LabelToDate = new Label();
            fromDate = new MaskedTextBox();
            LabelDateRange = new Label();
            cbCustomer = new ComboBox();
            LabelSearch = new Label();
            dgvReport = new DataGridView();
            customValidator1 = new ValidationComponents.CustomValidator(components);
            TransactionID = new DataGridViewTextBoxColumn();
            Fullname = new DataGridViewTextBoxColumn();
            Total = new DataGridViewTextBoxColumn();
            Date = new DataGridViewTextBoxColumn();
            Description = new DataGridViewTextBoxColumn();
            CustomerID = new DataGridViewTextBoxColumn();
            toolStrip1.SuspendLayout();
            gbSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { btnEditReport, btnDeleteReport, btnUpdateReport, btnPrintReport });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.RightToLeft = RightToLeft.Yes;
            toolStrip1.Size = new Size(732, 65);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // btnEditReport
            // 
            btnEditReport.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnEditReport.Image = Properties.Resources.editdocument;
            btnEditReport.ImageScaling = ToolStripItemImageScaling.None;
            btnEditReport.ImageTransparentColor = Color.Magenta;
            btnEditReport.Name = "btnEditReport";
            btnEditReport.Size = new Size(100, 62);
            btnEditReport.Text = "ویرایش گزارش";
            btnEditReport.TextImageRelation = TextImageRelation.ImageAboveText;
            btnEditReport.Click += btnEditReport_Click;
            // 
            // btnDeleteReport
            // 
            btnDeleteReport.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDeleteReport.Image = Properties.Resources.closeBoxRed;
            btnDeleteReport.ImageScaling = ToolStripItemImageScaling.None;
            btnDeleteReport.ImageTransparentColor = Color.Magenta;
            btnDeleteReport.Name = "btnDeleteReport";
            btnDeleteReport.Size = new Size(88, 62);
            btnDeleteReport.Text = "حذف گزارش";
            btnDeleteReport.TextImageRelation = TextImageRelation.ImageAboveText;
            btnDeleteReport.Click += btnDeleteReport_Click;
            // 
            // btnUpdateReport
            // 
            btnUpdateReport.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdateReport.Image = Properties.Resources.Refresh;
            btnUpdateReport.ImageScaling = ToolStripItemImageScaling.None;
            btnUpdateReport.ImageTransparentColor = Color.Magenta;
            btnUpdateReport.Name = "btnUpdateReport";
            btnUpdateReport.Size = new Size(94, 62);
            btnUpdateReport.Text = "به روز رسانی";
            btnUpdateReport.TextImageRelation = TextImageRelation.ImageAboveText;
            btnUpdateReport.Click += btnUpdateReport_Click;
            // 
            // btnPrintReport
            // 
            btnPrintReport.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPrintReport.Image = Properties.Resources.Print;
            btnPrintReport.ImageScaling = ToolStripItemImageScaling.None;
            btnPrintReport.ImageTransparentColor = Color.Magenta;
            btnPrintReport.Name = "btnPrintReport";
            btnPrintReport.Size = new Size(83, 62);
            btnPrintReport.Text = "چاپ گزارش";
            btnPrintReport.TextImageRelation = TextImageRelation.ImageAboveText;
            btnPrintReport.Click += btnPrintReport_Click;
            // 
            // gbSearch
            // 
            gbSearch.Controls.Add(btnSearch);
            gbSearch.Controls.Add(toDate);
            gbSearch.Controls.Add(LabelToDate);
            gbSearch.Controls.Add(fromDate);
            gbSearch.Controls.Add(LabelDateRange);
            gbSearch.Controls.Add(cbCustomer);
            gbSearch.Controls.Add(LabelSearch);
            gbSearch.Location = new Point(12, 68);
            gbSearch.Name = "gbSearch";
            gbSearch.RightToLeft = RightToLeft.Yes;
            gbSearch.Size = new Size(708, 77);
            gbSearch.TabIndex = 1;
            gbSearch.TabStop = false;
            gbSearch.Text = "جستجو";
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(6, 29);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(71, 29);
            btnSearch.TabIndex = 6;
            btnSearch.Text = "جستجو";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // toDate
            // 
            toDate.Location = new Point(98, 31);
            toDate.Mask = "0000/00/00";
            toDate.Name = "toDate";
            toDate.Size = new Size(112, 26);
            toDate.TabIndex = 5;
            toDate.ValidatingType = typeof(DateTime);
            toDate.MaskInputRejected += toDate_MaskInputRejected;
            toDate.Validating += toDate_Validating;
            // 
            // LabelToDate
            // 
            LabelToDate.AutoSize = true;
            LabelToDate.Location = new Point(216, 34);
            LabelToDate.Name = "LabelToDate";
            LabelToDate.Size = new Size(59, 18);
            LabelToDate.TabIndex = 4;
            LabelToDate.Text = "تا تاریخ :";
            // 
            // fromDate
            // 
            fromDate.Location = new Point(281, 30);
            fromDate.Mask = "0000/00/00";
            fromDate.Name = "fromDate";
            fromDate.Size = new Size(104, 26);
            fromDate.TabIndex = 3;
            fromDate.ValidatingType = typeof(DateTime);
            fromDate.MaskInputRejected += fromDate_MaskInputRejected;
            fromDate.Validating += fromDate_Validating;
            // 
            // LabelDateRange
            // 
            LabelDateRange.AutoSize = true;
            LabelDateRange.Location = new Point(391, 33);
            LabelDateRange.Name = "LabelDateRange";
            LabelDateRange.Size = new Size(60, 18);
            LabelDateRange.TabIndex = 2;
            LabelDateRange.Text = "از تاریخ :";
            // 
            // cbCustomer
            // 
            cbCustomer.FormattingEnabled = true;
            cbCustomer.Location = new Point(457, 31);
            cbCustomer.Name = "cbCustomer";
            cbCustomer.Size = new Size(151, 26);
            cbCustomer.TabIndex = 1;
            cbCustomer.SelectedIndexChanged += cbCustomer_SelectedIndexChanged;
            cbCustomer.Leave += cbCustomer_Leave;
            // 
            // LabelSearch
            // 
            LabelSearch.AutoSize = true;
            LabelSearch.Location = new Point(614, 33);
            LabelSearch.Name = "LabelSearch";
            LabelSearch.Size = new Size(94, 18);
            LabelSearch.TabIndex = 0;
            LabelSearch.Text = "طرف حساب :";
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReport.Columns.AddRange(new DataGridViewColumn[] { TransactionID, Fullname, Total, Date, Description, CustomerID });
            dgvReport.Location = new Point(12, 151);
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RightToLeft = RightToLeft.Yes;
            dgvReport.RowHeadersWidth = 51;
            dgvReport.Size = new Size(708, 340);
            dgvReport.TabIndex = 2;
            // 
            // customValidator1
            // 
            customValidator1.CancelFocusChangeWhenInvalid = false;
            customValidator1.ControlToValidate = null;
            customValidator1.ErrorMessage = null;
            customValidator1.Icon = (Icon)resources.GetObject("customValidator1.Icon");
            customValidator1.IsValidated = false;
            // 
            // TransactionID
            // 
            TransactionID.DataPropertyName = "TransactionId";
            TransactionID.HeaderText = "TransactionID";
            TransactionID.MinimumWidth = 6;
            TransactionID.Name = "TransactionID";
            TransactionID.ReadOnly = true;
            TransactionID.Visible = false;
            // 
            // Fullname
            // 
            Fullname.DataPropertyName = "CustomerName";
            Fullname.HeaderText = "طرف حساب";
            Fullname.MinimumWidth = 6;
            Fullname.Name = "Fullname";
            Fullname.ReadOnly = true;
            // 
            // Total
            // 
            Total.DataPropertyName = "Total";
            Total.HeaderText = "مبلغ";
            Total.MinimumWidth = 6;
            Total.Name = "Total";
            Total.ReadOnly = true;
            // 
            // Date
            // 
            Date.DataPropertyName = "CreatedDate";
            Date.HeaderText = "تاریخ";
            Date.MinimumWidth = 6;
            Date.Name = "Date";
            Date.ReadOnly = true;
            // 
            // Description
            // 
            Description.DataPropertyName = "Description";
            Description.HeaderText = "توضیحات";
            Description.MinimumWidth = 6;
            Description.Name = "Description";
            Description.ReadOnly = true;
            // 
            // CustomerID
            // 
            CustomerID.DataPropertyName = "CustomerId";
            CustomerID.HeaderText = "CustomerID";
            CustomerID.MinimumWidth = 6;
            CustomerID.Name = "CustomerID";
            CustomerID.ReadOnly = true;
            CustomerID.Visible = false;
            // 
            // frmReport
            // 
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(732, 503);
            Controls.Add(dgvReport);
            Controls.Add(gbSearch);
            Controls.Add(toolStrip1);
            Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmReport";
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterParent;
            Text = "frmReport";
            Load += frmReport_Load;
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            gbSearch.ResumeLayout(false);
            gbSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripButton btnEditReport;
        private ToolStripButton btnDeleteReport;
        private ToolStripButton btnUpdateReport;
        private ToolStripButton btnPrintReport;
        private GroupBox gbSearch;
        private Label LabelDateRange;
        private ComboBox cbCustomer;
        private Label LabelSearch;
        private MaskedTextBox fromDate;
        private Button btnSearch;
        private MaskedTextBox toDate;
        private Label LabelToDate;
        private DataGridView dgvReport;
        private ValidationComponents.CustomValidator customValidator1;
        private DataGridViewTextBoxColumn TransactionID;
        private DataGridViewTextBoxColumn Fullname;
        private DataGridViewTextBoxColumn Total;
        private DataGridViewTextBoxColumn Date;
        private DataGridViewTextBoxColumn Description;
        private DataGridViewTextBoxColumn CustomerID;
    }
}