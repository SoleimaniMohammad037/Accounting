namespace Accounting.UIAcc.Transactions
{
    partial class frmNewTransaction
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNewTransaction));
            CustomersList = new GroupBox();
            dgvCustomers = new DataGridView();
            CustomerID = new DataGridViewTextBoxColumn();
            Fullname = new DataGridViewTextBoxColumn();
            SearchCustomerNames = new TextBox();
            LabelCustomer = new Label();
            txtName = new TextBox();
            LabelTransactionType = new Label();
            rbPay = new RadioButton();
            rbReceive = new RadioButton();
            LabelAmount = new Label();
            InitialAmount = new NumericUpDown();
            LabelDescription = new Label();
            txtDescription = new TextBox();
            btnSave = new Button();
            LabelTax = new Label();
            LabelDiscount = new Label();
            Tax = new NumericUpDown();
            Discount = new NumericUpDown();
            AmountValidator = new ValidationComponents.RangeValidator(components);
            CustomerValidator = new ValidationComponents.RequiredFieldValidator(components);
            TaxValidator = new ValidationComponents.RangeValidator(components);
            DiscountValidator = new ValidationComponents.RangeValidator(components);
            CustomersList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)InitialAmount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Tax).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Discount).BeginInit();
            SuspendLayout();
            // 
            // CustomersList
            // 
            CustomersList.Controls.Add(dgvCustomers);
            CustomersList.Controls.Add(SearchCustomerNames);
            CustomersList.Location = new Point(12, 12);
            CustomersList.Name = "CustomersList";
            CustomersList.RightToLeft = RightToLeft.Yes;
            CustomersList.Size = new Size(209, 329);
            CustomersList.TabIndex = 0;
            CustomersList.TabStop = false;
            CustomersList.Text = "فهرست اشخاص";
            // 
            // dgvCustomers
            // 
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.Columns.AddRange(new DataGridViewColumn[] { CustomerID, Fullname });
            dgvCustomers.Location = new Point(6, 57);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersWidth = 51;
            dgvCustomers.Size = new Size(197, 242);
            dgvCustomers.TabIndex = 2;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            dgvCustomers.DataBindingComplete += dgvCustomers_DataBindingComplete;
            // 
            // CustomerID
            // 
            CustomerID.DataPropertyName = "CustomerID";
            CustomerID.HeaderText = "Column1";
            CustomerID.MinimumWidth = 6;
            CustomerID.Name = "CustomerID";
            CustomerID.ReadOnly = true;
            CustomerID.Visible = false;
            // 
            // Fullname
            // 
            Fullname.DataPropertyName = "Fullname";
            Fullname.HeaderText = "نام شخص";
            Fullname.MinimumWidth = 6;
            Fullname.Name = "Fullname";
            Fullname.ReadOnly = true;
            // 
            // SearchCustomerNames
            // 
            SearchCustomerNames.Location = new Point(6, 25);
            SearchCustomerNames.Name = "SearchCustomerNames";
            SearchCustomerNames.Size = new Size(197, 26);
            SearchCustomerNames.TabIndex = 1;
            SearchCustomerNames.TextChanged += textBox1_TextChanged;
            // 
            // LabelCustomer
            // 
            LabelCustomer.AutoSize = true;
            LabelCustomer.Location = new Point(478, 12);
            LabelCustomer.Name = "LabelCustomer";
            LabelCustomer.RightToLeft = RightToLeft.Yes;
            LabelCustomer.Size = new Size(99, 18);
            LabelCustomer.TabIndex = 1;
            LabelCustomer.Text = " طرف حساب :";
            LabelCustomer.Click += label1_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(227, 9);
            txtName.Name = "txtName";
            txtName.ReadOnly = true;
            txtName.RightToLeft = RightToLeft.Yes;
            txtName.Size = new Size(245, 26);
            txtName.TabIndex = 2;
            // 
            // LabelTransactionType
            // 
            LabelTransactionType.AutoSize = true;
            LabelTransactionType.Location = new Point(484, 56);
            LabelTransactionType.Name = "LabelTransactionType";
            LabelTransactionType.RightToLeft = RightToLeft.Yes;
            LabelTransactionType.Size = new Size(88, 18);
            LabelTransactionType.TabIndex = 3;
            LabelTransactionType.Text = "نوع تراکنش :";
            // 
            // rbPay
            // 
            rbPay.AutoSize = true;
            rbPay.CheckAlign = ContentAlignment.MiddleRight;
            rbPay.Location = new Point(409, 56);
            rbPay.Name = "rbPay";
            rbPay.RightToLeft = RightToLeft.Yes;
            rbPay.Size = new Size(74, 22);
            rbPay.TabIndex = 4;
            rbPay.TabStop = true;
            rbPay.Text = "پرداخت";
            rbPay.UseVisualStyleBackColor = true;
            // 
            // rbReceive
            // 
            rbReceive.AutoSize = true;
            rbReceive.CheckAlign = ContentAlignment.MiddleRight;
            rbReceive.Location = new Point(316, 56);
            rbReceive.Name = "rbReceive";
            rbReceive.RightToLeft = RightToLeft.Yes;
            rbReceive.Size = new Size(69, 22);
            rbReceive.TabIndex = 5;
            rbReceive.TabStop = true;
            rbReceive.Text = "دریافت";
            rbReceive.UseVisualStyleBackColor = true;
            // 
            // LabelAmount
            // 
            LabelAmount.AutoSize = true;
            LabelAmount.Location = new Point(494, 103);
            LabelAmount.Name = "LabelAmount";
            LabelAmount.RightToLeft = RightToLeft.Yes;
            LabelAmount.Size = new Size(78, 18);
            LabelAmount.TabIndex = 6;
            LabelAmount.Text = "مبلغ اولیه :";
            // 
            // InitialAmount
            // 
            InitialAmount.Location = new Point(263, 103);
            InitialAmount.Maximum = new decimal(new int[] { -727379969, 232, 0, 0 });
            InitialAmount.Name = "InitialAmount";
            InitialAmount.RightToLeft = RightToLeft.Yes;
            InitialAmount.Size = new Size(220, 26);
            InitialAmount.TabIndex = 7;
            InitialAmount.ValueChanged += InitialAmount_ValueChanged;
            // 
            // LabelDescription
            // 
            LabelDescription.AutoSize = true;
            LabelDescription.Location = new Point(524, 211);
            LabelDescription.Name = "LabelDescription";
            LabelDescription.RightToLeft = RightToLeft.Yes;
            LabelDescription.Size = new Size(48, 18);
            LabelDescription.TabIndex = 8;
            LabelDescription.Text = "شرح :";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(227, 211);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(289, 100);
            txtDescription.TabIndex = 9;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(478, 317);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 10;
            btnSave.Text = "ثبت";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // LabelTax
            // 
            LabelTax.AutoSize = true;
            LabelTax.Location = new Point(517, 137);
            LabelTax.Name = "LabelTax";
            LabelTax.RightToLeft = RightToLeft.Yes;
            LabelTax.Size = new Size(55, 18);
            LabelTax.TabIndex = 11;
            LabelTax.Text = "مالیات :";
            // 
            // LabelDiscount
            // 
            LabelDiscount.AutoSize = true;
            LabelDiscount.Location = new Point(513, 171);
            LabelDiscount.Name = "LabelDiscount";
            LabelDiscount.RightToLeft = RightToLeft.Yes;
            LabelDiscount.Size = new Size(59, 18);
            LabelDiscount.TabIndex = 12;
            LabelDiscount.Text = "تخفیف :";
            // 
            // Tax
            // 
            Tax.Location = new Point(263, 135);
            Tax.Maximum = new decimal(new int[] { -727379969, 232, 0, 0 });
            Tax.Name = "Tax";
            Tax.RightToLeft = RightToLeft.Yes;
            Tax.Size = new Size(220, 26);
            Tax.TabIndex = 13;
            // 
            // Discount
            // 
            Discount.Location = new Point(263, 171);
            Discount.Maximum = new decimal(new int[] { -727379969, 232, 0, 0 });
            Discount.Name = "Discount";
            Discount.RightToLeft = RightToLeft.Yes;
            Discount.Size = new Size(220, 26);
            Discount.TabIndex = 14;
            // 
            // AmountValidator
            // 
            AmountValidator.CancelFocusChangeWhenInvalid = false;
            AmountValidator.ControlToValidate = InitialAmount;
            AmountValidator.ErrorMessage = "حداقل مبلغ مجاز 100 و حداکثر 999999999999 است";
            AmountValidator.Icon = (Icon)resources.GetObject("AmountValidator.Icon");
            AmountValidator.MaximumValue = "999999999999";
            AmountValidator.MinimumValue = "100";
            AmountValidator.Type = ValidationComponents.ValidationDataType.Integer;
            // 
            // CustomerValidator
            // 
            CustomerValidator.CancelFocusChangeWhenInvalid = false;
            CustomerValidator.ControlToValidate = txtName;
            CustomerValidator.ErrorMessage = "لطفا طرف حساب را مشخص کنید";
            CustomerValidator.Icon = (Icon)resources.GetObject("CustomerValidator.Icon");
            // 
            // TaxValidator
            // 
            TaxValidator.CancelFocusChangeWhenInvalid = false;
            TaxValidator.ControlToValidate = Tax;
            TaxValidator.ErrorMessage = "مبلغ مالیات باید کمتر از مبلغ اولیه باشد";
            TaxValidator.Icon = (Icon)resources.GetObject("TaxValidator.Icon");
            TaxValidator.MaximumValue = "999999999999";
            TaxValidator.MinimumValue = "0";
            TaxValidator.Type = ValidationComponents.ValidationDataType.Integer;
            // 
            // DiscountValidator
            // 
            DiscountValidator.CancelFocusChangeWhenInvalid = false;
            DiscountValidator.ControlToValidate = Discount;
            DiscountValidator.ErrorMessage = "مبلغ تخفیف باید کمتر از مبلغ اولیه باشد";
            DiscountValidator.Icon = (Icon)resources.GetObject("DiscountValidator.Icon");
            DiscountValidator.MaximumValue = "999999999999";
            DiscountValidator.MinimumValue = "0";
            DiscountValidator.Type = ValidationComponents.ValidationDataType.Integer;
            // 
            // frmNewTransaction
            // 
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 353);
            Controls.Add(Discount);
            Controls.Add(Tax);
            Controls.Add(LabelDiscount);
            Controls.Add(LabelTax);
            Controls.Add(btnSave);
            Controls.Add(txtDescription);
            Controls.Add(LabelDescription);
            Controls.Add(InitialAmount);
            Controls.Add(LabelAmount);
            Controls.Add(rbReceive);
            Controls.Add(rbPay);
            Controls.Add(LabelTransactionType);
            Controls.Add(txtName);
            Controls.Add(LabelCustomer);
            Controls.Add(CustomersList);
            Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmNewTransaction";
            StartPosition = FormStartPosition.CenterParent;
            Text = "ثبت تراکنش";
            Load += frmNewTransaction_Load;
            CustomersList.ResumeLayout(false);
            CustomersList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            ((System.ComponentModel.ISupportInitialize)InitialAmount).EndInit();
            ((System.ComponentModel.ISupportInitialize)Tax).EndInit();
            ((System.ComponentModel.ISupportInitialize)Discount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox CustomersList;
        private TextBox SearchCustomerNames;
        private DataGridView dgvCustomers;
        private DataGridViewTextBoxColumn CustomerID;
        private DataGridViewTextBoxColumn Fullname;
        private Label LabelCustomer;
        private TextBox txtName;
        private Label LabelTransactionType;
        private RadioButton rbPay;
        private RadioButton rbReceive;
        private Label LabelAmount;
        private NumericUpDown InitialAmount;
        private Label LabelDescription;
        private TextBox txtDescription;
        private Button btnSave;
        private Label LabelTax;
        private Label LabelDiscount;
        private NumericUpDown Tax;
        private NumericUpDown Discount;
        private ValidationComponents.RangeValidator AmountValidator;
        private ValidationComponents.RequiredFieldValidator CustomerValidator;
        private ValidationComponents.RangeValidator TaxValidator;
        private ValidationComponents.RangeValidator DiscountValidator;
    }
}