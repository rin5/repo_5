namespace PersonalFinanceApp.UI.Forms
{
    partial class AccountForm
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
            lblFormTitle = new Label();
            lblNameLabel = new Label();
            txtAccountName = new TextBox();
            lblNameError = new Label();
            lblTypeLabel = new Label();
            cmbAccountType = new ComboBox();
            lblTypeError = new Label();
            lblBalanceLabel = new Label();
            numInitBalance = new NumericUpDown();
            lblCurrencyLabel = new Label();
            cmbCurrency = new ComboBox();
            pnlButtons = new Panel();
            btnSave = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)numInitBalance).BeginInit();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblFormTitle.Location = new Point(24, 20);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(173, 30);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "Thêm tài khoản";
            // 
            // lblNameLabel
            // 
            lblNameLabel.AutoSize = true;
            lblNameLabel.Location = new Point(24, 68);
            lblNameLabel.Name = "lblNameLabel";
            lblNameLabel.Size = new Size(112, 21);
            lblNameLabel.TabIndex = 1;
            lblNameLabel.Text = "Tên tài khoản *";
            // 
            // txtAccountName
            // 
            txtAccountName.Location = new Point(24, 90);
            txtAccountName.MaxLength = 100;
            txtAccountName.Name = "txtAccountName";
            txtAccountName.Size = new Size(360, 29);
            txtAccountName.TabIndex = 2;
            // 
            // lblNameError
            // 
            lblNameError.AutoSize = true;
            lblNameError.ForeColor = Color.Red;
            lblNameError.Location = new Point(24, 126);
            lblNameError.Name = "lblNameError";
            lblNameError.Size = new Size(0, 21);
            lblNameError.TabIndex = 3;
            lblNameError.Visible = false;
            // 
            // lblTypeLabel
            // 
            lblTypeLabel.AutoSize = true;
            lblTypeLabel.Location = new Point(24, 150);
            lblTypeLabel.Name = "lblTypeLabel";
            lblTypeLabel.Size = new Size(118, 21);
            lblTypeLabel.TabIndex = 4;
            lblTypeLabel.Text = "Loại tài khoản *";
            // 
            // cmbAccountType
            // 
            cmbAccountType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAccountType.FormattingEnabled = true;
            cmbAccountType.Location = new Point(24, 172);
            cmbAccountType.Name = "cmbAccountType";
            cmbAccountType.Size = new Size(360, 29);
            cmbAccountType.TabIndex = 5;
            // 
            // lblTypeError
            // 
            lblTypeError.AutoSize = true;
            lblTypeError.ForeColor = Color.Red;
            lblTypeError.Location = new Point(24, 208);
            lblTypeError.Name = "lblTypeError";
            lblTypeError.Size = new Size(0, 21);
            lblTypeError.TabIndex = 6;
            lblTypeError.Visible = false;
            // 
            // lblBalanceLabel
            // 
            lblBalanceLabel.AutoSize = true;
            lblBalanceLabel.Location = new Point(24, 228);
            lblBalanceLabel.Name = "lblBalanceLabel";
            lblBalanceLabel.Size = new Size(110, 21);
            lblBalanceLabel.TabIndex = 7;
            lblBalanceLabel.Text = "Số dư ban đầu";
            // 
            // numInitBalance
            // 
            numInitBalance.Location = new Point(24, 250);
            numInitBalance.Maximum = new decimal(new int[] { -727379969, 232, 0, 0 });
            numInitBalance.Name = "numInitBalance";
            numInitBalance.Size = new Size(360, 29);
            numInitBalance.TabIndex = 8;
            numInitBalance.ThousandsSeparator = true;
            // 
            // lblCurrencyLabel
            // 
            lblCurrencyLabel.AutoSize = true;
            lblCurrencyLabel.Location = new Point(24, 296);
            lblCurrencyLabel.Name = "lblCurrencyLabel";
            lblCurrencyLabel.Size = new Size(56, 21);
            lblCurrencyLabel.TabIndex = 9;
            lblCurrencyLabel.Text = "Tiền tệ";
            // 
            // cmbCurrency
            // 
            cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCurrency.FormattingEnabled = true;
            cmbCurrency.Location = new Point(24, 318);
            cmbCurrency.Name = "cmbCurrency";
            cmbCurrency.Size = new Size(360, 29);
            cmbCurrency.TabIndex = 10;
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 363);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(402, 60);
            pnlButtons.TabIndex = 11;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.Location = new Point(176, 11);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 38);
            btnSave.TabIndex = 0;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.Location = new Point(284, 11);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 38);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // AccountForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(402, 423);
            Controls.Add(pnlButtons);
            Controls.Add(cmbCurrency);
            Controls.Add(lblCurrencyLabel);
            Controls.Add(numInitBalance);
            Controls.Add(lblBalanceLabel);
            Controls.Add(lblTypeError);
            Controls.Add(cmbAccountType);
            Controls.Add(lblTypeLabel);
            Controls.Add(lblNameError);
            Controls.Add(txtAccountName);
            Controls.Add(lblNameLabel);
            Controls.Add(lblFormTitle);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AccountForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "AccountForm";
            ((System.ComponentModel.ISupportInitialize)numInitBalance).EndInit();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFormTitle;
        private Label lblNameLabel;
        private TextBox txtAccountName;
        private Label lblNameError;
        private Label lblTypeLabel;
        private ComboBox cmbAccountType;
        private Label lblTypeError;
        private Label lblBalanceLabel;
        private NumericUpDown numInitBalance;
        private Label lblCurrencyLabel;
        private ComboBox cmbCurrency;
        private Panel pnlButtons;
        private Button btnSave;
        private Button btnCancel;
    }
}