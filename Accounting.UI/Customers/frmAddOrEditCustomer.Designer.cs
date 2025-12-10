namespace Accounting.UIAcc.Customers
{
    partial class frmAddOrEditCustomer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddOrEditCustomer));
            groupBox1 = new GroupBox();
            txtAddress = new TextBox();
            label4 = new Label();
            txtEmail = new TextBox();
            label3 = new Label();
            txtPhoneNumber = new TextBox();
            label2 = new Label();
            txtName = new TextBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            btnImageSelect = new Button();
            CustomerImage = new PictureBox();
            btnSave = new Button();
            requiredtxtName = new ValidationComponents.RequiredFieldValidator(components);
            requiredtxtPhoneNumber = new ValidationComponents.RequiredFieldValidator(components);
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)CustomerImage).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtAddress);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(txtPhoneNumber);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtName);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(245, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(275, 286);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "اطلاعات شخص";
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(15, 204);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(217, 76);
            txtAddress.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(171, 183);
            label4.Name = "label4";
            label4.Size = new Size(61, 18);
            label4.TabIndex = 6;
            label4.Text = "نشانی :";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(15, 154);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(217, 26);
            txtEmail.TabIndex = 5;
            txtEmail.TextChanged += textBox3_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(181, 133);
            label3.Name = "label3";
            label3.Size = new Size(51, 18);
            label3.TabIndex = 4;
            label3.Text = "ایمیل :";
            // 
            // txtPhoneNumber
            // 
            txtPhoneNumber.Location = new Point(21, 104);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.Size = new Size(211, 26);
            txtPhoneNumber.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(145, 83);
            label2.Name = "label2";
            label2.Size = new Size(87, 18);
            label2.TabIndex = 2;
            label2.Text = "تلفن همراه :";
            // 
            // txtName
            // 
            txtName.Location = new Point(21, 54);
            txtName.Name = "txtName";
            txtName.Size = new Size(211, 26);
            txtName.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(197, 33);
            label1.Name = "label1";
            label1.Size = new Size(35, 18);
            label1.TabIndex = 0;
            label1.Text = "نام :";
            label1.Click += label1_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnImageSelect);
            groupBox2.Controls.Add(CustomerImage);
            groupBox2.Location = new Point(12, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(224, 286);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "انتخاب تصویر";
            // 
            // btnImageSelect
            // 
            btnImageSelect.Location = new Point(133, 251);
            btnImageSelect.Name = "btnImageSelect";
            btnImageSelect.Size = new Size(94, 29);
            btnImageSelect.TabIndex = 2;
            btnImageSelect.Text = "انتخاب تصویر";
            btnImageSelect.UseVisualStyleBackColor = true;
            btnImageSelect.Click += btnImageSelect_Click;
            // 
            // CustomerImage
            // 
            CustomerImage.Image = Properties.Resources.notChosen;
            CustomerImage.Location = new Point(6, 33);
            CustomerImage.Name = "CustomerImage";
            CustomerImage.Size = new Size(188, 212);
            CustomerImage.SizeMode = PictureBoxSizeMode.StretchImage;
            CustomerImage.TabIndex = 0;
            CustomerImage.TabStop = false;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(406, 312);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(108, 29);
            btnSave.TabIndex = 2;
            btnSave.Text = "ثبت";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // requiredtxtName
            // 
            requiredtxtName.CancelFocusChangeWhenInvalid = false;
            requiredtxtName.ControlToValidate = txtName;
            requiredtxtName.ErrorMessage = "لطفا نام را وارد کنید";
            requiredtxtName.Icon = (Icon)resources.GetObject("requiredtxtName.Icon");
            // 
            // requiredtxtPhoneNumber
            // 
            requiredtxtPhoneNumber.CancelFocusChangeWhenInvalid = false;
            requiredtxtPhoneNumber.ControlToValidate = txtPhoneNumber;
            requiredtxtPhoneNumber.ErrorMessage = "لطفا تلفن همراه را وارد کنید";
            requiredtxtPhoneNumber.Icon = (Icon)resources.GetObject("requiredtxtPhoneNumber.Icon");
            // 
            // frmAddOrEditCustomer
            // 
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(532, 353);
            Controls.Add(btnSave);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "frmAddOrEditCustomer";
            RightToLeft = RightToLeft.Yes;
            StartPosition = FormStartPosition.CenterParent;
            Text = "افزودن شخص جدید";
            Load += frmAddOrEditCustomer_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)CustomerImage).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label label1;
        private TextBox txtAddress;
        private Label label4;
        private TextBox txtEmail;
        private Label label3;
        private TextBox txtPhoneNumber;
        private Label label2;
        private TextBox txtName;
        private Button btnImageSelect;
        private PictureBox CustomerImage;
        private Button btnSave;
        private ValidationComponents.RequiredFieldValidator requiredtxtName;
        private ValidationComponents.RequiredFieldValidator requiredtxtPhoneNumber;
    }
}