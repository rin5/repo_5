namespace PersonalFinanceApp.UI.Controls
{
    partial class AccountListControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlNetWorthSummary = new Panel();
            cardNetWorth = new Panel();
            lblNetWorthAmt = new Label();
            lblNetWorthTitle = new Label();
            cardLiabilities = new Panel();
            lblLiabilitiesAmt = new Label();
            lblLiabilitiesTitle = new Label();
            cardAssets = new Panel();
            lblAssetsAmt = new Label();
            lblAssetsTitle = new Label();
            pnlActionBar = new Panel();
            btnDeleteAccount = new Button();
            btnEditAccount = new Button();
            btnAddAccount = new Button();
            grdAccounts = new DataGridView();
            pnlNetWorthSummary.SuspendLayout();
            cardNetWorth.SuspendLayout();
            cardLiabilities.SuspendLayout();
            cardAssets.SuspendLayout();
            pnlActionBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdAccounts).BeginInit();
            SuspendLayout();
            // 
            // pnlNetWorthSummary
            // 
            pnlNetWorthSummary.Controls.Add(cardNetWorth);
            pnlNetWorthSummary.Controls.Add(cardLiabilities);
            pnlNetWorthSummary.Controls.Add(cardAssets);
            pnlNetWorthSummary.Dock = DockStyle.Top;
            pnlNetWorthSummary.Location = new Point(0, 0);
            pnlNetWorthSummary.Name = "pnlNetWorthSummary";
            pnlNetWorthSummary.Size = new Size(1020, 100);
            pnlNetWorthSummary.TabIndex = 0;
            // 
            // cardNetWorth
            // 
            cardNetWorth.Controls.Add(lblNetWorthAmt);
            cardNetWorth.Controls.Add(lblNetWorthTitle);
            cardNetWorth.Location = new Point(624, 0);
            cardNetWorth.Name = "cardNetWorth";
            cardNetWorth.Size = new Size(300, 86);
            cardNetWorth.TabIndex = 2;
            // 
            // lblNetWorthAmt
            // 
            lblNetWorthAmt.AutoSize = true;
            lblNetWorthAmt.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblNetWorthAmt.Location = new Point(14, 36);
            lblNetWorthAmt.Name = "lblNetWorthAmt";
            lblNetWorthAmt.Size = new Size(40, 35);
            lblNetWorthAmt.TabIndex = 1;
            lblNetWorthAmt.Text = "—";
            // 
            // lblNetWorthTitle
            // 
            lblNetWorthTitle.AutoSize = true;
            lblNetWorthTitle.Font = new Font("Segoe UI", 9F);
            lblNetWorthTitle.Location = new Point(14, 12);
            lblNetWorthTitle.Name = "lblNetWorthTitle";
            lblNetWorthTitle.Size = new Size(88, 20);
            lblNetWorthTitle.TabIndex = 0;
            lblNetWorthTitle.Text = "Tài sản ròng";
            // 
            // cardLiabilities
            // 
            cardLiabilities.Controls.Add(lblLiabilitiesAmt);
            cardLiabilities.Controls.Add(lblLiabilitiesTitle);
            cardLiabilities.Location = new Point(312, 0);
            cardLiabilities.Name = "cardLiabilities";
            cardLiabilities.Size = new Size(300, 86);
            cardLiabilities.TabIndex = 1;
            // 
            // lblLiabilitiesAmt
            // 
            lblLiabilitiesAmt.AutoSize = true;
            lblLiabilitiesAmt.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblLiabilitiesAmt.Location = new Point(14, 36);
            lblLiabilitiesAmt.Name = "lblLiabilitiesAmt";
            lblLiabilitiesAmt.Size = new Size(40, 35);
            lblLiabilitiesAmt.TabIndex = 1;
            lblLiabilitiesAmt.Text = "—";
            // 
            // lblLiabilitiesTitle
            // 
            lblLiabilitiesTitle.AutoSize = true;
            lblLiabilitiesTitle.Font = new Font("Segoe UI", 9F);
            lblLiabilitiesTitle.Location = new Point(14, 12);
            lblLiabilitiesTitle.Name = "lblLiabilitiesTitle";
            lblLiabilitiesTitle.Size = new Size(84, 20);
            lblLiabilitiesTitle.TabIndex = 0;
            lblLiabilitiesTitle.Text = "Nợ phải trả";
            // 
            // cardAssets
            // 
            cardAssets.Controls.Add(lblAssetsAmt);
            cardAssets.Controls.Add(lblAssetsTitle);
            cardAssets.Location = new Point(0, 0);
            cardAssets.Name = "cardAssets";
            cardAssets.Size = new Size(300, 86);
            cardAssets.TabIndex = 0;
            // 
            // lblAssetsAmt
            // 
            lblAssetsAmt.AutoSize = true;
            lblAssetsAmt.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblAssetsAmt.Location = new Point(14, 36);
            lblAssetsAmt.Name = "lblAssetsAmt";
            lblAssetsAmt.Size = new Size(40, 35);
            lblAssetsAmt.TabIndex = 1;
            lblAssetsAmt.Text = "—";
            // 
            // lblAssetsTitle
            // 
            lblAssetsTitle.AutoSize = true;
            lblAssetsTitle.Font = new Font("Segoe UI", 9F);
            lblAssetsTitle.Location = new Point(14, 12);
            lblAssetsTitle.Name = "lblAssetsTitle";
            lblAssetsTitle.Size = new Size(53, 20);
            lblAssetsTitle.TabIndex = 0;
            lblAssetsTitle.Text = "Tài sản";
            // 
            // pnlActionBar
            // 
            pnlActionBar.Controls.Add(btnDeleteAccount);
            pnlActionBar.Controls.Add(btnEditAccount);
            pnlActionBar.Controls.Add(btnAddAccount);
            pnlActionBar.Dock = DockStyle.Top;
            pnlActionBar.Location = new Point(0, 100);
            pnlActionBar.Name = "pnlActionBar";
            pnlActionBar.Padding = new Padding(0, 6, 0, 4);
            pnlActionBar.Size = new Size(1020, 50);
            pnlActionBar.TabIndex = 1;
            // 
            // btnDeleteAccount
            // 
            btnDeleteAccount.Enabled = false;
            btnDeleteAccount.Location = new Point(246, 0);
            btnDeleteAccount.Name = "btnDeleteAccount";
            btnDeleteAccount.Size = new Size(80, 36);
            btnDeleteAccount.TabIndex = 2;
            btnDeleteAccount.Text = "✕ Xóa";
            btnDeleteAccount.UseVisualStyleBackColor = true;
            // 
            // btnEditAccount
            // 
            btnEditAccount.Enabled = false;
            btnEditAccount.Location = new Point(158, 0);
            btnEditAccount.Name = "btnEditAccount";
            btnEditAccount.Size = new Size(80, 36);
            btnEditAccount.TabIndex = 1;
            btnEditAccount.Text = "✎ Sửa";
            btnEditAccount.UseVisualStyleBackColor = true;
            // 
            // btnAddAccount
            // 
            btnAddAccount.Location = new Point(0, 0);
            btnAddAccount.Name = "btnAddAccount";
            btnAddAccount.Size = new Size(150, 36);
            btnAddAccount.TabIndex = 0;
            btnAddAccount.Text = "+ Thêm tài khoản";
            btnAddAccount.UseVisualStyleBackColor = true;
            // 
            // grdAccounts
            // 
            grdAccounts.AllowUserToAddRows = false;
            grdAccounts.AllowUserToDeleteRows = false;
            grdAccounts.AllowUserToResizeRows = false;
            grdAccounts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdAccounts.Dock = DockStyle.Fill;
            grdAccounts.Location = new Point(0, 150);
            grdAccounts.Name = "grdAccounts";
            grdAccounts.ReadOnly = true;
            grdAccounts.RowHeadersVisible = false;
            grdAccounts.RowHeadersWidth = 51;
            grdAccounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdAccounts.Size = new Size(1020, 496);
            grdAccounts.TabIndex = 2;
            // 
            // AccountListControl
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grdAccounts);
            Controls.Add(pnlActionBar);
            Controls.Add(pnlNetWorthSummary);
            Font = new Font("Segoe UI", 9.5F);
            Name = "AccountListControl";
            Size = new Size(1020, 646);
            pnlNetWorthSummary.ResumeLayout(false);
            cardNetWorth.ResumeLayout(false);
            cardNetWorth.PerformLayout();
            cardLiabilities.ResumeLayout(false);
            cardLiabilities.PerformLayout();
            cardAssets.ResumeLayout(false);
            cardAssets.PerformLayout();
            pnlActionBar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grdAccounts).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlNetWorthSummary;
        private Panel cardNetWorth;
        private Label lblNetWorthAmt;
        private Label lblNetWorthTitle;
        private Panel cardLiabilities;
        private Label lblLiabilitiesAmt;
        private Label lblLiabilitiesTitle;
        private Panel cardAssets;
        private Label lblAssetsAmt;
        private Label lblAssetsTitle;
        private Panel pnlActionBar;
        private Button btnDeleteAccount;
        private Button btnEditAccount;
        private Button btnAddAccount;
        private DataGridView grdAccounts;
    }
}
