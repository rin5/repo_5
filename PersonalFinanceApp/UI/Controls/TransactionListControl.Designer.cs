namespace PersonalFinanceApp.UI.Controls
{
    partial class TransactionListControl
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
            tabMain = new TabControl();
            tabTransactions = new TabPage();
            tabRecurring = new TabPage();
            pnlFilterBar = new Panel();
            btnClearFilter = new Button();
            btnApplyFilter = new Button();
            txtSearch = new TextBox();
            cmbAccount = new ComboBox();
            cmbCategory = new ComboBox();
            cmbType = new ComboBox();
            dtpTo = new DateTimePicker();
            lblToDate = new Label();
            dtpFrom = new DateTimePicker();
            lblFromDate = new Label();
            pnlActionBar = new Panel();
            lblTotalCount = new Label();
            btnDeleteTransaction = new Button();
            btnEditTransaction = new Button();
            btnAddTransfer = new Button();
            btnAddTransaction = new Button();
            pnlPagingBar = new Panel();
            btnNextPage = new Button();
            lblPageInfo = new Label();
            btnPrevPage = new Button();
            grdTransactions = new DataGridView();
            tabMain.SuspendLayout();
            tabTransactions.SuspendLayout();
            pnlFilterBar.SuspendLayout();
            pnlActionBar.SuspendLayout();
            pnlPagingBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdTransactions).BeginInit();
            SuspendLayout();
            //
            // tabMain
            //
            tabMain.Controls.Add(tabTransactions);
            tabMain.Controls.Add(tabRecurring);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            tabMain.Location = new Point(0, 0);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1439, 646);
            tabMain.TabIndex = 0;
            //
            // tabTransactions
            //
            tabTransactions.Controls.Add(grdTransactions);
            tabTransactions.Controls.Add(pnlPagingBar);
            tabTransactions.Controls.Add(pnlActionBar);
            tabTransactions.Controls.Add(pnlFilterBar);
            tabTransactions.Location = new Point(4, 28);
            tabTransactions.Name = "tabTransactions";
            tabTransactions.Padding = new Padding(0);
            tabTransactions.Size = new Size(1431, 614);
            tabTransactions.TabIndex = 0;
            tabTransactions.Text = "💸 Giao dịch";
            tabTransactions.UseVisualStyleBackColor = true;
            //
            // tabRecurring
            //
            tabRecurring.Location = new Point(4, 28);
            tabRecurring.Name = "tabRecurring";
            tabRecurring.Padding = new Padding(0);
            tabRecurring.Size = new Size(1431, 614);
            tabRecurring.TabIndex = 1;
            tabRecurring.Text = "🔄 Định kỳ";
            tabRecurring.UseVisualStyleBackColor = true;
            //
            // pnlFilterBar
            //
            pnlFilterBar.Controls.Add(btnClearFilter);
            pnlFilterBar.Controls.Add(btnApplyFilter);
            pnlFilterBar.Controls.Add(txtSearch);
            pnlFilterBar.Controls.Add(cmbAccount);
            pnlFilterBar.Controls.Add(cmbCategory);
            pnlFilterBar.Controls.Add(cmbType);
            pnlFilterBar.Controls.Add(dtpTo);
            pnlFilterBar.Controls.Add(lblToDate);
            pnlFilterBar.Controls.Add(dtpFrom);
            pnlFilterBar.Controls.Add(lblFromDate);
            pnlFilterBar.Dock = DockStyle.Top;
            pnlFilterBar.Location = new Point(0, 0);
            pnlFilterBar.Name = "pnlFilterBar";
            pnlFilterBar.Padding = new Padding(8);
            pnlFilterBar.Size = new Size(1431, 107);
            pnlFilterBar.TabIndex = 0;
            //
            // btnClearFilter
            //
            btnClearFilter.Location = new Point(1290, 30);
            btnClearFilter.Name = "btnClearFilter";
            btnClearFilter.Size = new Size(101, 32);
            btnClearFilter.TabIndex = 9;
            btnClearFilter.Text = "Xóa lọc";
            btnClearFilter.UseVisualStyleBackColor = true;
            //
            // btnApplyFilter
            //
            btnApplyFilter.Location = new Point(1207, 30);
            btnApplyFilter.Name = "btnApplyFilter";
            btnApplyFilter.Size = new Size(77, 32);
            btnApplyFilter.TabIndex = 8;
            btnApplyFilter.Text = "Lọc";
            btnApplyFilter.UseVisualStyleBackColor = true;
            //
            // txtSearch
            //
            txtSearch.Location = new Point(976, 35);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm kiếm...";
            txtSearch.Size = new Size(203, 29);
            txtSearch.TabIndex = 7;
            //
            // cmbAccount
            //
            cmbAccount.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAccount.FormattingEnabled = true;
            cmbAccount.Items.AddRange(new object[] { "Tất cả tài khoản" });
            cmbAccount.Location = new Point(780, 35);
            cmbAccount.Name = "cmbAccount";
            cmbAccount.Size = new Size(177, 29);
            cmbAccount.TabIndex = 6;
            //
            // cmbCategory
            //
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "Tất cả danh mục" });
            cmbCategory.Location = new Point(585, 33);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(175, 29);
            cmbCategory.TabIndex = 5;
            //
            // cmbType
            //
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.FormattingEnabled = true;
            cmbType.Items.AddRange(new object[] { "Tất cả", "Thu nhập", "Chi tiêu", "Chuyển khoản", "Điều chỉnh" });
            cmbType.Location = new Point(423, 33);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(141, 29);
            cmbType.TabIndex = 4;
            //
            // dtpTo
            //
            dtpTo.CustomFormat = "dd/MM/yyyy";
            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.Location = new Point(253, 30);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(142, 29);
            dtpTo.TabIndex = 3;
            //
            // lblToDate
            //
            lblToDate.AutoSize = true;
            lblToDate.Location = new Point(206, 38);
            lblToDate.Name = "lblToDate";
            lblToDate.Size = new Size(41, 21);
            lblToDate.TabIndex = 2;
            lblToDate.Text = "Đến:";
            lblToDate.TextAlign = ContentAlignment.MiddleRight;
            //
            // dtpFrom
            //
            dtpFrom.CustomFormat = "dd/MM/yyyy";
            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.Location = new Point(45, 32);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(139, 29);
            dtpFrom.TabIndex = 1;
            //
            // lblFromDate
            //
            lblFromDate.AutoSize = true;
            lblFromDate.Location = new Point(9, 38);
            lblFromDate.Name = "lblFromDate";
            lblFromDate.Size = new Size(30, 21);
            lblFromDate.TabIndex = 0;
            lblFromDate.Text = "Từ:";
            lblFromDate.TextAlign = ContentAlignment.MiddleRight;
            //
            // pnlActionBar
            //
            pnlActionBar.Controls.Add(lblTotalCount);
            pnlActionBar.Controls.Add(btnDeleteTransaction);
            pnlActionBar.Controls.Add(btnEditTransaction);
            pnlActionBar.Controls.Add(btnAddTransfer);
            pnlActionBar.Controls.Add(btnAddTransaction);
            pnlActionBar.Dock = DockStyle.Top;
            pnlActionBar.Location = new Point(0, 107);
            pnlActionBar.Name = "pnlActionBar";
            pnlActionBar.Padding = new Padding(0, 6, 0, 4);
            pnlActionBar.Size = new Size(1431, 83);
            pnlActionBar.TabIndex = 1;
            //
            // lblTotalCount
            //
            lblTotalCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotalCount.AutoSize = true;
            lblTotalCount.Location = new Point(924, 8);
            lblTotalCount.Name = "lblTotalCount";
            lblTotalCount.Size = new Size(0, 21);
            lblTotalCount.TabIndex = 4;
            //
            // btnDeleteTransaction
            //
            btnDeleteTransaction.Enabled = false;
            btnDeleteTransaction.Location = new Point(400, 22);
            btnDeleteTransaction.Name = "btnDeleteTransaction";
            btnDeleteTransaction.Size = new Size(80, 36);
            btnDeleteTransaction.TabIndex = 3;
            btnDeleteTransaction.Text = "✕ Xóa";
            btnDeleteTransaction.UseVisualStyleBackColor = true;
            //
            // btnEditTransaction
            //
            btnEditTransaction.Enabled = false;
            btnEditTransaction.Location = new Point(314, 22);
            btnEditTransaction.Name = "btnEditTransaction";
            btnEditTransaction.Size = new Size(80, 36);
            btnEditTransaction.TabIndex = 2;
            btnEditTransaction.Text = "✎ Sửa";
            btnEditTransaction.UseVisualStyleBackColor = true;
            //
            // btnAddTransfer
            //
            btnAddTransfer.Location = new Point(158, 22);
            btnAddTransfer.Name = "btnAddTransfer";
            btnAddTransfer.Size = new Size(150, 36);
            btnAddTransfer.TabIndex = 1;
            btnAddTransfer.Text = "🔄 Chuyển khoản";
            btnAddTransfer.UseVisualStyleBackColor = true;
            //
            // btnAddTransaction
            //
            btnAddTransaction.Location = new Point(2, 22);
            btnAddTransaction.Name = "btnAddTransaction";
            btnAddTransaction.Size = new Size(150, 36);
            btnAddTransaction.TabIndex = 0;
            btnAddTransaction.Text = "+ Thêm giao dịch";
            btnAddTransaction.UseVisualStyleBackColor = true;
            //
            // pnlPagingBar
            //
            pnlPagingBar.Controls.Add(btnNextPage);
            pnlPagingBar.Controls.Add(lblPageInfo);
            pnlPagingBar.Controls.Add(btnPrevPage);
            pnlPagingBar.Dock = DockStyle.Bottom;
            pnlPagingBar.Location = new Point(0, 572);
            pnlPagingBar.Name = "pnlPagingBar";
            pnlPagingBar.Size = new Size(1431, 42);
            pnlPagingBar.TabIndex = 2;
            //
            // btnNextPage
            //
            btnNextPage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNextPage.Location = new Point(1345, 6);
            btnNextPage.Name = "btnNextPage";
            btnNextPage.Size = new Size(80, 30);
            btnNextPage.TabIndex = 2;
            btnNextPage.Text = "Tiếp ›";
            btnNextPage.UseVisualStyleBackColor = true;
            //
            // lblPageInfo
            //
            lblPageInfo.AutoSize = true;
            lblPageInfo.Location = new Point(462, 11);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(62, 21);
            lblPageInfo.TabIndex = 1;
            lblPageInfo.Text = "Trang 1";
            //
            // btnPrevPage
            //
            btnPrevPage.Location = new Point(0, 6);
            btnPrevPage.Name = "btnPrevPage";
            btnPrevPage.Size = new Size(80, 30);
            btnPrevPage.TabIndex = 0;
            btnPrevPage.Text = "‹ Trước";
            btnPrevPage.UseVisualStyleBackColor = true;
            //
            // grdTransactions
            //
            grdTransactions.AllowUserToAddRows = false;
            grdTransactions.AllowUserToDeleteRows = false;
            grdTransactions.AllowUserToResizeRows = false;
            grdTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdTransactions.Dock = DockStyle.Fill;
            grdTransactions.Location = new Point(0, 190);
            grdTransactions.MultiSelect = false;
            grdTransactions.Name = "grdTransactions";
            grdTransactions.ReadOnly = true;
            grdTransactions.RowHeadersVisible = false;
            grdTransactions.RowHeadersWidth = 51;
            grdTransactions.ScrollBars = ScrollBars.Vertical;
            grdTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdTransactions.Size = new Size(1431, 382);
            grdTransactions.TabIndex = 3;
            //
            // TransactionListControl
            //
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tabMain);
            Font = new Font("Segoe UI", 9.5F);
            Name = "TransactionListControl";
            Size = new Size(1439, 646);
            tabMain.ResumeLayout(false);
            tabTransactions.ResumeLayout(false);
            pnlFilterBar.ResumeLayout(false);
            pnlFilterBar.PerformLayout();
            pnlActionBar.ResumeLayout(false);
            pnlActionBar.PerformLayout();
            pnlPagingBar.ResumeLayout(false);
            pnlPagingBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grdTransactions).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain;
        private TabPage tabTransactions;
        private TabPage tabRecurring;
        private Panel pnlFilterBar;
        private Label lblFromDate;
        private ComboBox cmbType;
        private DateTimePicker dtpTo;
        private Label lblToDate;
        private DateTimePicker dtpFrom;
        private TextBox txtSearch;
        private ComboBox cmbAccount;
        private ComboBox cmbCategory;
        private Button btnClearFilter;
        private Button btnApplyFilter;
        private Panel pnlActionBar;
        private Button btnAddTransfer;
        private Button btnAddTransaction;
        private Label lblTotalCount;
        private Button btnDeleteTransaction;
        private Button btnEditTransaction;
        private Panel pnlPagingBar;
        private Label lblPageInfo;
        private Button btnPrevPage;
        private DataGridView grdTransactions;
        private Button btnNextPage;
    }
}
