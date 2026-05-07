namespace PersonalFinanceApp.UI.Forms
{
    partial class RecurringForm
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
            lblTitle = new Label();
            lblTxType = new Label();
            cmbTxType = new ComboBox();
            lblAccount = new Label();
            cmbAccount = new ComboBox();
            lblToAccount = new Label();
            cmbToAccount = new ComboBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblAmount = new Label();
            txtAmount = new TextBox();
            lblCurrency = new Label();
            cmbCurrency = new ComboBox();
            lblFrequency = new Label();
            cmbFrequency = new ComboBox();
            lblStartDate = new Label();
            dtpStartDate = new DateTimePicker();
            chkHasEndDate = new CheckBox();
            lblEndDate = new Label();
            dtpEndDate = new DateTimePicker();
            lblNote = new Label();
            txtNote = new TextBox();
            lblError = new Label();
            btnCancel = new Button();
            btnSave = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Location = new Point(0, 8);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(451, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🔄  Thêm giao dịch định kỳ";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTxType
            // 
            lblTxType.AutoSize = true;
            lblTxType.Location = new Point(20, 64);
            lblTxType.Name = "lblTxType";
            lblTxType.Size = new Size(109, 21);
            lblTxType.TabIndex = 1;
            lblTxType.Text = "Loại giao dịch:";
            lblTxType.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbTxType
            // 
            cmbTxType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTxType.FormattingEnabled = true;
            cmbTxType.Items.AddRange(new object[] { "Thu nhập", "Chi tiêu", "Chuyển khoản" });
            cmbTxType.Location = new Point(140, 62);
            cmbTxType.Name = "cmbTxType";
            cmbTxType.Size = new Size(311, 29);
            cmbTxType.TabIndex = 2;
            // 
            // lblAccount
            // 
            lblAccount.AutoSize = true;
            lblAccount.Location = new Point(20, 106);
            lblAccount.Name = "lblAccount";
            lblAccount.Size = new Size(78, 21);
            lblAccount.TabIndex = 3;
            lblAccount.Text = "Tài khoản:";
            // 
            // cmbAccount
            // 
            cmbAccount.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAccount.FormattingEnabled = true;
            cmbAccount.Location = new Point(140, 104);
            cmbAccount.Name = "cmbAccount";
            cmbAccount.Size = new Size(311, 29);
            cmbAccount.TabIndex = 4;
            // 
            // lblToAccount
            // 
            lblToAccount.AutoSize = true;
            lblToAccount.Location = new Point(20, 148);
            lblToAccount.Name = "lblToAccount";
            lblToAccount.Size = new Size(111, 21);
            lblToAccount.TabIndex = 5;
            lblToAccount.Text = "Tài khoản đích:";
            lblToAccount.Visible = false;
            // 
            // cmbToAccount
            // 
            cmbToAccount.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbToAccount.FormattingEnabled = true;
            cmbToAccount.Location = new Point(140, 146);
            cmbToAccount.Name = "cmbToAccount";
            cmbToAccount.Size = new Size(311, 29);
            cmbToAccount.TabIndex = 6;
            cmbToAccount.Visible = false;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(20, 190);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(84, 21);
            lblCategory.TabIndex = 7;
            lblCategory.Text = "Danh mục:";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(140, 188);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(311, 29);
            cmbCategory.TabIndex = 8;
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Location = new Point(20, 232);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(61, 21);
            lblAmount.TabIndex = 9;
            lblAmount.Text = "Số tiền:";
            // 
            // txtAmount
            // 
            txtAmount.BorderStyle = BorderStyle.FixedSingle;
            txtAmount.Location = new Point(140, 230);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(160, 29);
            txtAmount.TabIndex = 10;
            // 
            // lblCurrency
            // 
            lblCurrency.AutoSize = true;
            lblCurrency.ImageAlign = ContentAlignment.MiddleLeft;
            lblCurrency.Location = new Point(310, 232);
            lblCurrency.Name = "lblCurrency";
            lblCurrency.Size = new Size(59, 21);
            lblCurrency.TabIndex = 11;
            lblCurrency.Text = "Tiền tệ:";
            // 
            // cmbCurrency
            // 
            cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCurrency.FormattingEnabled = true;
            cmbCurrency.Items.AddRange(new object[] { "VND", "USD" });
            cmbCurrency.Location = new Point(375, 230);
            cmbCurrency.Name = "cmbCurrency";
            cmbCurrency.Size = new Size(76, 29);
            cmbCurrency.TabIndex = 12;
            // 
            // lblFrequency
            // 
            lblFrequency.AutoSize = true;
            lblFrequency.Location = new Point(20, 274);
            lblFrequency.Name = "lblFrequency";
            lblFrequency.Size = new Size(71, 21);
            lblFrequency.TabIndex = 13;
            lblFrequency.Text = "Tần suất:";
            // 
            // cmbFrequency
            // 
            cmbFrequency.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFrequency.FormattingEnabled = true;
            cmbFrequency.Items.AddRange(new object[] { "Hàng ngày", "Hàng tuần", "Hàng tháng" });
            cmbFrequency.Location = new Point(140, 272);
            cmbFrequency.Name = "cmbFrequency";
            cmbFrequency.Size = new Size(311, 29);
            cmbFrequency.TabIndex = 14;
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Location = new Point(20, 316);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(106, 21);
            lblStartDate.TabIndex = 15;
            lblStartDate.Text = "Ngày bắt đầu:";
            // 
            // dtpStartDate
            // 
            dtpStartDate.Format = DateTimePickerFormat.Short;
            dtpStartDate.Location = new Point(140, 314);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(311, 29);
            dtpStartDate.TabIndex = 16;
            // 
            // chkHasEndDate
            // 
            chkHasEndDate.AutoSize = true;
            chkHasEndDate.Location = new Point(140, 354);
            chkHasEndDate.Name = "chkHasEndDate";
            chkHasEndDate.Size = new Size(148, 25);
            chkHasEndDate.TabIndex = 17;
            chkHasEndDate.Text = "Có ngày kết thúc";
            chkHasEndDate.UseVisualStyleBackColor = true;
            // 
            // lblEndDate
            // 
            lblEndDate.AutoSize = true;
            lblEndDate.Location = new Point(20, 386);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(109, 21);
            lblEndDate.TabIndex = 18;
            lblEndDate.Text = "Ngày kết thúc:";
            // 
            // dtpEndDate
            // 
            dtpEndDate.Enabled = false;
            dtpEndDate.Format = DateTimePickerFormat.Short;
            dtpEndDate.Location = new Point(140, 384);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(311, 29);
            dtpEndDate.TabIndex = 19;
            // 
            // lblNote
            // 
            lblNote.AutoSize = true;
            lblNote.Location = new Point(20, 428);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(66, 21);
            lblNote.TabIndex = 20;
            lblNote.Text = "Ghi chú:";
            // 
            // txtNote
            // 
            txtNote.BorderStyle = BorderStyle.FixedSingle;
            txtNote.Location = new Point(140, 426);
            txtNote.Name = "txtNote";
            txtNote.Size = new Size(311, 29);
            txtNote.TabIndex = 21;
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 9F);
            lblError.ForeColor = Color.Red;
            lblError.Location = new Point(20, 466);
            lblError.Name = "lblError";
            lblError.Size = new Size(431, 20);
            lblError.TabIndex = 22;
            // 
            // btnCancel
            // 
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(220, 494);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 34);
            btnCancel.TabIndex = 23;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Location = new Point(318, 494);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(90, 34);
            btnSave.TabIndex = 24;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // RecurringForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(472, 541);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(lblError);
            Controls.Add(txtNote);
            Controls.Add(lblNote);
            Controls.Add(dtpEndDate);
            Controls.Add(lblEndDate);
            Controls.Add(chkHasEndDate);
            Controls.Add(dtpStartDate);
            Controls.Add(lblStartDate);
            Controls.Add(cmbFrequency);
            Controls.Add(lblFrequency);
            Controls.Add(cmbCurrency);
            Controls.Add(lblCurrency);
            Controls.Add(txtAmount);
            Controls.Add(lblAmount);
            Controls.Add(cmbCategory);
            Controls.Add(lblCategory);
            Controls.Add(cmbToAccount);
            Controls.Add(lblToAccount);
            Controls.Add(cmbAccount);
            Controls.Add(lblAccount);
            Controls.Add(cmbTxType);
            Controls.Add(lblTxType);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "RecurringForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "RecurringForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblTxType;
        private ComboBox cmbTxType;
        private Label lblAccount;
        private ComboBox cmbAccount;
        private Label lblToAccount;
        private ComboBox cmbToAccount;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblAmount;
        private TextBox txtAmount;
        private Label lblCurrency;
        private ComboBox cmbCurrency;
        private Label lblFrequency;
        private ComboBox cmbFrequency;
        private Label lblStartDate;
        private DateTimePicker dtpStartDate;
        private CheckBox chkHasEndDate;
        private Label lblEndDate;
        private DateTimePicker dtpEndDate;
        private Label lblNote;
        private TextBox txtNote;
        private Label lblError;
        private Button btnCancel;
        private Button btnSave;
    }
}