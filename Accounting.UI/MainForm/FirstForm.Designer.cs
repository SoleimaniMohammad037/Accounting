namespace Accounting.UIAcc.MainForm
{
    partial class FirstForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolStrip1 = new ToolStrip();
            Settings = new ToolStripDropDownButton();
            btnUserSettings = new ToolStripMenuItem();
            toolStrip2 = new ToolStrip();
            btnCustomers = new ToolStripButton();
            btnTransaction = new ToolStripButton();
            btnReportPay = new ToolStripButton();
            btnReportReceive = new ToolStripButton();
            pictureBox1 = new PictureBox();
            statusStrip1 = new StatusStrip();
            LabelDateShamsi = new ToolStripStatusLabel();
            LabelTime = new ToolStripStatusLabel();
            currentTime = new System.Windows.Forms.Timer(components);
            toolStrip1.SuspendLayout();
            toolStrip2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { Settings });
            toolStrip1.Location = new Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(782, 27);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // Settings
            // 
            Settings.DisplayStyle = ToolStripItemDisplayStyle.Text;
            Settings.DropDownItems.AddRange(new ToolStripItem[] { btnUserSettings });
            Settings.ImageTransparentColor = Color.Magenta;
            Settings.Name = "Settings";
            Settings.Size = new Size(78, 24);
            Settings.Text = "تنظیمات";
            // 
            // btnUserSettings
            // 
            btnUserSettings.Name = "btnUserSettings";
            btnUserSettings.Size = new Size(224, 26);
            btnUserSettings.Text = "تنظیمات کاربر";
            btnUserSettings.Click += btnUserSettings_Click;
            // 
            // toolStrip2
            // 
            toolStrip2.ImageScalingSize = new Size(20, 20);
            toolStrip2.Items.AddRange(new ToolStripItem[] { btnCustomers, btnTransaction, btnReportPay, btnReportReceive });
            toolStrip2.Location = new Point(0, 27);
            toolStrip2.Name = "toolStrip2";
            toolStrip2.Size = new Size(782, 67);
            toolStrip2.TabIndex = 1;
            toolStrip2.Text = "toolStrip2";
            // 
            // btnCustomers
            // 
            btnCustomers.Image = Properties.Resources.preferencesContactList;
            btnCustomers.ImageScaling = ToolStripItemImageScaling.None;
            btnCustomers.ImageTransparentColor = Color.Magenta;
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(90, 64);
            btnCustomers.Text = "طرف حساب";
            btnCustomers.TextImageRelation = TextImageRelation.ImageAboveText;
            btnCustomers.Click += btnCustomers_Click;
            // 
            // btnTransaction
            // 
            btnTransaction.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTransaction.Image = Properties.Resources.todoList;
            btnTransaction.ImageScaling = ToolStripItemImageScaling.None;
            btnTransaction.ImageTransparentColor = Color.Magenta;
            btnTransaction.Name = "btnTransaction";
            btnTransaction.Size = new Size(92, 64);
            btnTransaction.Text = "تراکنش جدید";
            btnTransaction.TextImageRelation = TextImageRelation.ImageAboveText;
            btnTransaction.Click += btnTransaction_Click;
            // 
            // btnReportPay
            // 
            btnReportPay.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReportPay.Image = Properties.Resources.servicesCosts;
            btnReportPay.ImageScaling = ToolStripItemImageScaling.None;
            btnReportPay.ImageTransparentColor = Color.Magenta;
            btnReportPay.Name = "btnReportPay";
            btnReportPay.Size = new Size(127, 64);
            btnReportPay.Text = "گزارش پرداختی ها";
            btnReportPay.TextImageRelation = TextImageRelation.ImageAboveText;
            btnReportPay.Click += btnReportPay_Click;
            // 
            // btnReportReceive
            // 
            btnReportReceive.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReportReceive.Image = Properties.Resources.creditCard;
            btnReportReceive.ImageScaling = ToolStripItemImageScaling.None;
            btnReportReceive.ImageTransparentColor = Color.Magenta;
            btnReportReceive.Name = "btnReportReceive";
            btnReportReceive.Size = new Size(122, 64);
            btnReportReceive.Text = "گزارش دریافتی ها";
            btnReportReceive.TextImageRelation = TextImageRelation.ImageAboveText;
            btnReportReceive.Click += btnReportReceive_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.accounting_removebg_preview;
            pictureBox1.Location = new Point(12, 314);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(316, 227);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { LabelDateShamsi, LabelTime });
            statusStrip1.Location = new Point(0, 527);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(782, 26);
            statusStrip1.TabIndex = 3;
            statusStrip1.Text = "statusStrip1";
            // 
            // LabelDateShamsi
            // 
            LabelDateShamsi.Name = "LabelDateShamsi";
            LabelDateShamsi.Size = new Size(151, 20);
            LabelDateShamsi.Text = "toolStripStatusLabel1";
            // 
            // LabelTime
            // 
            LabelTime.Name = "LabelTime";
            LabelTime.Size = new Size(151, 20);
            LabelTime.Text = "toolStripStatusLabel2";
            // 
            // currentTime
            // 
            currentTime.Enabled = true;
            currentTime.Interval = 1000;
            currentTime.Tick += currentTime_Tick;
            // 
            // FirstForm
            // 
            AutoScaleDimensions = new SizeF(8F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 553);
            Controls.Add(statusStrip1);
            Controls.Add(pictureBox1);
            Controls.Add(toolStrip2);
            Controls.Add(toolStrip1);
            Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "FirstForm";
            RightToLeft = RightToLeft.Yes;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "حسابداری شخصی";
            Load += Form1_Load;
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            toolStrip2.ResumeLayout(false);
            toolStrip2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStrip toolStrip1;
        private ToolStripDropDownButton Settings;
        private ToolStrip toolStrip2;
        private ToolStripButton btnCustomers;
        private ToolStripButton btnTransaction;
        private ToolStripButton btnReportPay;
        private ToolStripButton btnReportReceive;
        private PictureBox pictureBox1;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel LabelDateShamsi;
        private ToolStripStatusLabel LabelTime;
        private System.Windows.Forms.Timer currentTime;
        private ToolStripMenuItem btnUserSettings;
    }
}
