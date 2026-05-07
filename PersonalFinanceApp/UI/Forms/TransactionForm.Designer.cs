namespace PersonalFinanceApp.UI.Forms
{
    partial class TransactionForm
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
            pnlFormTitle = new Panel();
            lblFormTitle = new Label();
            pnlBody = new Panel();
            lblGeneralError = new Label();
            txtNote = new TextBox();
            lblNoteLabel = new Label();
            cmbCurrency = new ComboBox();
            lblCurrencyLabel = new Label();
            dtpDate = new DateTimePicker();
            lblDateLabel = new Label();
            lblDeltaPreview = new Label();
            numDesiredBalance = new NumericUpDown();
            lblDesiredBalanceLabel = new Label();
            numAmount = new NumericUpDown();
            lblAmountLabel = new Label();
            cmbCategory = new ComboBox();
            lblCategoryLabel = new Label();
            cmbToAccount = new ComboBox();
            lblToAccountLabel = new Label();
            cmbAccount = new ComboBox();
            lblAccountLabel = new Label();
            cmbTransactionType = new ComboBox();
            lblTypeLabel = new Label();
            pnlButtons = new Panel();
            btnCancel = new Button();
            btnSave = new Button();
            pnlFormTitle.SuspendLayout();
            pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDesiredBalance).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFormTitle
            // 
            pnlFormTitle.Controls.Add(lblFormTitle);
            pnlFormTitle.Dock = DockStyle.Top;
            pnlFormTitle.Location = new Point(0, 0);
            pnlFormTitle.Name = "pnlFormTitle";
            pnlFormTitle.Size = new Size(462, 54);
            pnlFormTitle.TabIndex = 0;
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Dock = DockStyle.Fill;
            lblFormTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFormTitle.ImageAlign = ContentAlignment.MiddleLeft;
            lblFormTitle.Location = new Point(0, 0);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Padding = new Padding(20, 0, 0, 0);
            lblFormTitle.Size = new Size(178, 28);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "Thêm giao dịch";
            lblFormTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(lblGeneralError);
            pnlBody.Controls.Add(txtNote);
            pnlBody.Controls.Add(lblNoteLabel);
            pnlBody.Controls.Add(cmbCurrency);
            pnlBody.Controls.Add(lblCurrencyLabel);
            pnlBody.Controls.Add(dtpDate);
            pnlBody.Controls.Add(lblDateLabel);
            pnlBody.Controls.Add(lblDeltaPreview);
            pnlBody.Controls.Add(numDesiredBalance);
            pnlBody.Controls.Add(lblDesiredBalanceLabel);
            pnlBody.Controls.Add(numAmount);
            pnlBody.Controls.Add(lblAmountLabel);
            pnlBody.Controls.Add(cmbCategory);
            pnlBody.Controls.Add(lblCategoryLabel);
            pnlBody.Controls.Add(cmbToAccount);
            pnlBody.Controls.Add(lblToAccountLabel);
            pnlBody.Controls.Add(cmbAccount);
            pnlBody.Controls.Add(lblAccountLabel);
            pnlBody.Controls.Add(cmbTransactionType);
            pnlBody.Controls.Add(lblTypeLabel);
            pnlBody.Location = new Point(20, 64);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(432, 580);
            pnlBody.TabIndex = 1;
            // 
            // lblGeneralError
            // 
            lblGeneralError.AutoSize = true;
            lblGeneralError.ForeColor = Color.Red;
            lblGeneralError.Location = new Point(0, 540);
            lblGeneralError.Name = "lblGeneralError";
            lblGeneralError.Size = new Size(0, 21);
            lblGeneralError.TabIndex = 19;
            lblGeneralError.Visible = false;
            // 
            // txtNote
            // 
            txtNote.Location = new Point(0, 498);
            txtNote.MaxLength = 255;
            txtNote.Name = "txtNote";
            txtNote.Size = new Size(432, 29);
            txtNote.TabIndex = 18;
            // 
            // lblNoteLabel
            // 
            lblNoteLabel.AutoSize = true;
            lblNoteLabel.Location = new Point(0, 476);
            lblNoteLabel.Name = "lblNoteLabel";
            lblNoteLabel.Size = new Size(63, 21);
            lblNoteLabel.TabIndex = 17;
            lblNoteLabel.Text = "Ghi chú";
            // 
            // cmbCurrency
            // 
            cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCurrency.FormattingEnabled = true;
            cmbCurrency.Location = new Point(225, 430);
            cmbCurrency.Name = "cmbCurrency";
            cmbCurrency.Size = new Size(207, 29);
            cmbCurrency.TabIndex = 16;
            // 
            // lblCurrencyLabel
            // 
            lblCurrencyLabel.AutoSize = true;
            lblCurrencyLabel.Location = new Point(225, 408);
            lblCurrencyLabel.Name = "lblCurrencyLabel";
            lblCurrencyLabel.Size = new Size(56, 21);
            lblCurrencyLabel.TabIndex = 15;
            lblCurrencyLabel.Text = "Tiền tệ";
            // 
            // dtpDate
            // 
            dtpDate.CustomFormat = "dd/MM/yyyy";
            dtpDate.Format = DateTimePickerFormat.Custom;
            dtpDate.Location = new Point(0, 430);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(210, 29);
            dtpDate.TabIndex = 14;
            // 
            // lblDateLabel
            // 
            lblDateLabel.AutoSize = true;
            lblDateLabel.Location = new Point(0, 408);
            lblDateLabel.Name = "lblDateLabel";
            lblDateLabel.Size = new Size(125, 21);
            lblDateLabel.TabIndex = 13;
            lblDateLabel.Text = "Ngày giao dịch *";
            // 
            // lblDeltaPreview
            // 
            lblDeltaPreview.AutoSize = true;
            lblDeltaPreview.Font = new Font("Segoe UI", 9F);
            lblDeltaPreview.Location = new Point(290, 366);
            lblDeltaPreview.Name = "lblDeltaPreview";
            lblDeltaPreview.Size = new Size(0, 20);
            lblDeltaPreview.TabIndex = 12;
            lblDeltaPreview.Visible = false;
            // 
            // numDesiredBalance
            // 
            numDesiredBalance.Location = new Point(0, 362);
            numDesiredBalance.Maximum = new decimal(new int[] { -727379969, 232, 0, 0 });
            numDesiredBalance.Name = "numDesiredBalance";
            numDesiredBalance.Size = new Size(280, 29);
            numDesiredBalance.TabIndex = 11;
            numDesiredBalance.ThousandsSeparator = true;
            numDesiredBalance.Visible = false;
            // 
            // lblDesiredBalanceLabel
            // 
            lblDesiredBalanceLabel.AutoSize = true;
            lblDesiredBalanceLabel.Location = new Point(0, 340);
            lblDesiredBalanceLabel.Name = "lblDesiredBalanceLabel";
            lblDesiredBalanceLabel.Size = new Size(151, 21);
            lblDesiredBalanceLabel.TabIndex = 10;
            lblDesiredBalanceLabel.Text = "Số dư mong muốn *";
            lblDesiredBalanceLabel.Visible = false;
            // 
            // numAmount
            // 
            numAmount.Location = new Point(0, 294);
            numAmount.Maximum = new decimal(new int[] { -727379969, 232, 0, 0 });
            numAmount.Name = "numAmount";
            numAmount.Size = new Size(432, 29);
            numAmount.TabIndex = 9;
            numAmount.ThousandsSeparator = true;
            // 
            // lblAmountLabel
            // 
            lblAmountLabel.AutoSize = true;
            lblAmountLabel.Location = new Point(0, 272);
            lblAmountLabel.Name = "lblAmountLabel";
            lblAmountLabel.Size = new Size(69, 21);
            lblAmountLabel.TabIndex = 8;
            lblAmountLabel.Text = "Số tiền *";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(0, 226);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(432, 29);
            cmbCategory.TabIndex = 7;
            // 
            // lblCategoryLabel
            // 
            lblCategoryLabel.AutoSize = true;
            lblCategoryLabel.Location = new Point(0, 204);
            lblCategoryLabel.Name = "lblCategoryLabel";
            lblCategoryLabel.Size = new Size(92, 21);
            lblCategoryLabel.TabIndex = 6;
            lblCategoryLabel.Text = "Danh mục *";
            // 
            // cmbToAccount
            // 
            cmbToAccount.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbToAccount.FormattingEnabled = true;
            cmbToAccount.Location = new Point(0, 158);
            cmbToAccount.Name = "cmbToAccount";
            cmbToAccount.Size = new Size(432, 29);
            cmbToAccount.TabIndex = 5;
            cmbToAccount.Visible = false;
            // 
            // lblToAccountLabel
            // 
            lblToAccountLabel.AutoSize = true;
            lblToAccountLabel.Location = new Point(0, 136);
            lblToAccountLabel.Name = "lblToAccountLabel";
            lblToAccountLabel.Size = new Size(119, 21);
            lblToAccountLabel.TabIndex = 4;
            lblToAccountLabel.Text = "Tài khoản đích *";
            lblToAccountLabel.Visible = false;
            // 
            // cmbAccount
            // 
            cmbAccount.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAccount.FormattingEnabled = true;
            cmbAccount.Location = new Point(0, 90);
            cmbAccount.Name = "cmbAccount";
            cmbAccount.Size = new Size(432, 29);
            cmbAccount.TabIndex = 3;
            // 
            // lblAccountLabel
            // 
            lblAccountLabel.AutoSize = true;
            lblAccountLabel.Location = new Point(0, 68);
            lblAccountLabel.Name = "lblAccountLabel";
            lblAccountLabel.Size = new Size(86, 21);
            lblAccountLabel.TabIndex = 2;
            lblAccountLabel.Text = "Tài khoản *";
            // 
            // cmbTransactionType
            // 
            cmbTransactionType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTransactionType.FormattingEnabled = true;
            cmbTransactionType.Items.AddRange(new object[] { "Thu nhập", "Chi tiêu", "Chuyển khoản", "Điều chỉnh" });
            cmbTransactionType.Location = new Point(0, 22);
            cmbTransactionType.Name = "cmbTransactionType";
            cmbTransactionType.Size = new Size(432, 29);
            cmbTransactionType.TabIndex = 1;
            // 
            // lblTypeLabel
            // 
            lblTypeLabel.AutoSize = true;
            lblTypeLabel.Location = new Point(0, 0);
            lblTypeLabel.Name = "lblTypeLabel";
            lblTypeLabel.Size = new Size(117, 21);
            lblTypeLabel.TabIndex = 0;
            lblTypeLabel.Text = "Loại giao dịch *";
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 663);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(462, 60);
            pnlButtons.TabIndex = 2;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.Location = new Point(348, 11);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 38);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.Location = new Point(230, 11);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 38);
            btnSave.TabIndex = 0;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // TransactionForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(462, 723);
            Controls.Add(pnlButtons);
            Controls.Add(pnlBody);
            Controls.Add(pnlFormTitle);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TransactionForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "TransactionForm";
            pnlFormTitle.ResumeLayout(false);
            pnlFormTitle.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDesiredBalance).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlFormTitle;
        private Label lblFormTitle;
        private Panel pnlBody;
        private ComboBox cmbTransactionType;
        private Label lblTypeLabel;
        private ComboBox cmbCategory;
        private Label lblCategoryLabel;
        private ComboBox cmbToAccount;
        private Label lblToAccountLabel;
        private ComboBox cmbAccount;
        private Label lblAccountLabel;
        private NumericUpDown numAmount;
        private Label lblAmountLabel;
        private Label lblDeltaPreview;
        private NumericUpDown numDesiredBalance;
        private Label lblDesiredBalanceLabel;
        private ComboBox cmbCurrency;
        private Label lblCurrencyLabel;
        private DateTimePicker dtpDate;
        private Label lblDateLabel;
        private Label lblNoteLabel;
        private Label lblGeneralError;
        private TextBox txtNote;
        private Panel pnlButtons;
        private Button btnSave;
        private Button btnCancel;
    }
}