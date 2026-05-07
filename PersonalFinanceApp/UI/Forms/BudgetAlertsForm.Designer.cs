namespace PersonalFinanceApp.UI.Forms
{
    partial class BudgetAlertsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlFilter = new Panel();
            btnFilter = new Button();
            txtSearch = new TextBox();
            cmbAlertType = new ComboBox();
            lblAlertType = new Label();
            cmbYear = new ComboBox();
            lblYear = new Label();
            pnlBottom = new Panel();
            btnMarkReviewed = new Button();
            btnClose = new Button();
            tlpMain = new TableLayoutPanel();
            pnlLeft = new Panel();
            dgvAlerts = new DataGridView();
            colAlertTime = new DataGridViewTextBoxColumn();
            colAlertType = new DataGridViewTextBoxColumn();
            colAlertSpent = new DataGridViewTextBoxColumn();
            colAlertBudget = new DataGridViewTextBoxColumn();
            colAlertPercent = new DataGridViewTextBoxColumn();
            colAlertSeverity = new DataGridViewTextBoxColumn();
            colAlertDesc = new DataGridViewTextBoxColumn();
            pnlDetail = new Panel();
            pnlDetailBody = new Panel();
            lblNoSelection = new Label();
            pnlDetailHeader = new Panel();
            lblDetailTitle = new Label();
            pnlFilter.SuspendLayout();
            pnlBottom.SuspendLayout();
            tlpMain.SuspendLayout();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlerts).BeginInit();
            pnlDetail.SuspendLayout();
            pnlDetailBody.SuspendLayout();
            pnlDetailHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFilter
            // 
            pnlFilter.Controls.Add(btnFilter);
            pnlFilter.Controls.Add(txtSearch);
            pnlFilter.Controls.Add(cmbAlertType);
            pnlFilter.Controls.Add(lblAlertType);
            pnlFilter.Controls.Add(cmbYear);
            pnlFilter.Controls.Add(lblYear);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Location = new Point(0, 0);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Padding = new Padding(12, 0, 12, 0);
            pnlFilter.Size = new Size(1237, 52);
            pnlFilter.TabIndex = 0;
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(664, 12);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(80, 30);
            btnFilter.TabIndex = 5;
            btnFilter.Text = "Lọc";
            btnFilter.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(470, 13);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm kiếm tháng/năm...";
            txtSearch.Size = new Size(180, 29);
            txtSearch.TabIndex = 4;
            // 
            // cmbAlertType
            // 
            cmbAlertType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAlertType.FormattingEnabled = true;
            cmbAlertType.Items.AddRange(new object[] { "Tất cả", "Cảnh báo (≥80%)", "Vượt ngân sách (>100%)" });
            cmbAlertType.Location = new Point(274, 12);
            cmbAlertType.Name = "cmbAlertType";
            cmbAlertType.Size = new Size(180, 29);
            cmbAlertType.TabIndex = 3;
            // 
            // lblAlertType
            // 
            lblAlertType.AutoSize = true;
            lblAlertType.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAlertType.Location = new Point(174, 16);
            lblAlertType.Name = "lblAlertType";
            lblAlertType.Size = new Size(120, 21);
            lblAlertType.TabIndex = 2;
            lblAlertType.Text = "Loại cảnh báo:";
            // 
            // cmbYear
            // 
            cmbYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbYear.FormattingEnabled = true;
            cmbYear.Items.AddRange(new object[] { "2022", "2023", "2024", "2025", "2026", "2027", "2028" });
            cmbYear.Location = new Point(68, 12);
            cmbYear.Name = "cmbYear";
            cmbYear.Size = new Size(90, 29);
            cmbYear.TabIndex = 1;
            // 
            // lblYear
            // 
            lblYear.AutoSize = true;
            lblYear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblYear.Location = new Point(16, 16);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(51, 21);
            lblYear.TabIndex = 0;
            lblYear.Text = "Năm:";
            // 
            // pnlBottom
            // 
            pnlBottom.Controls.Add(btnMarkReviewed);
            pnlBottom.Controls.Add(btnClose);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 628);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Padding = new Padding(12, 0, 12, 0);
            pnlBottom.Size = new Size(1237, 52);
            pnlBottom.TabIndex = 2;
            //
            // btnMarkReviewed
            //
            btnMarkReviewed.Location = new Point(16, 11);
            btnMarkReviewed.Name = "btnMarkReviewed";
            btnMarkReviewed.Size = new Size(202, 32);
            btnMarkReviewed.TabIndex = 1;
            btnMarkReviewed.Text = "✔ Đánh dấu đã xem";
            btnMarkReviewed.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.Location = new Point(1145, 11);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(80, 32);
            btnClose.TabIndex = 2;
            btnClose.Text = "Đóng";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // tlpMain
            // 
            tlpMain.ColumnCount = 2;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpMain.Controls.Add(pnlLeft, 0, 0);
            tlpMain.Controls.Add(pnlDetail, 1, 0);
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.Location = new Point(0, 52);
            tlpMain.Margin = new Padding(0);
            tlpMain.Name = "tlpMain";
            tlpMain.Padding = new Padding(8, 4, 8, 4);
            tlpMain.RowCount = 1;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.Size = new Size(1237, 576);
            tlpMain.TabIndex = 1;
            // 
            // pnlLeft
            // 
            pnlLeft.Controls.Add(dgvAlerts);
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Location = new Point(8, 4);
            pnlLeft.Margin = new Padding(0, 0, 4, 0);
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(728, 568);
            pnlLeft.TabIndex = 0;
            // 
            // dgvAlerts
            // 
            dgvAlerts.AllowUserToAddRows = false;
            dgvAlerts.AllowUserToDeleteRows = false;
            dgvAlerts.AllowUserToResizeRows = false;
            dgvAlerts.ColumnHeadersHeight = 34;
            dgvAlerts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAlerts.Columns.AddRange(new DataGridViewColumn[] { colAlertTime, colAlertType, colAlertSpent, colAlertBudget, colAlertPercent, colAlertSeverity, colAlertDesc });
            dgvAlerts.Dock = DockStyle.Fill;
            dgvAlerts.Location = new Point(0, 0);
            dgvAlerts.Name = "dgvAlerts";
            dgvAlerts.ReadOnly = true;
            dgvAlerts.RowHeadersVisible = false;
            dgvAlerts.RowHeadersWidth = 51;
            dgvAlerts.RowTemplate.Height = 30;
            dgvAlerts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAlerts.Size = new Size(728, 568);
            dgvAlerts.TabIndex = 0;
            // 
            // colAlertTime
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colAlertTime.DefaultCellStyle = dataGridViewCellStyle1;
            colAlertTime.HeaderText = "Thời gian";
            colAlertTime.MinimumWidth = 6;
            colAlertTime.Name = "colAlertTime";
            colAlertTime.ReadOnly = true;
            colAlertTime.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colAlertType
            // 
            colAlertType.HeaderText = "Loại cảnh báo";
            colAlertType.MinimumWidth = 6;
            colAlertType.Name = "colAlertType";
            colAlertType.ReadOnly = true;
            colAlertType.SortMode = DataGridViewColumnSortMode.NotSortable;
            colAlertType.Width = 130;
            // 
            // colAlertSpent
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            colAlertSpent.DefaultCellStyle = dataGridViewCellStyle2;
            colAlertSpent.HeaderText = "Đã chi";
            colAlertSpent.MinimumWidth = 6;
            colAlertSpent.Name = "colAlertSpent";
            colAlertSpent.ReadOnly = true;
            colAlertSpent.SortMode = DataGridViewColumnSortMode.NotSortable;
            colAlertSpent.Width = 110;
            // 
            // colAlertBudget
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            colAlertBudget.DefaultCellStyle = dataGridViewCellStyle3;
            colAlertBudget.HeaderText = "Ngân sách";
            colAlertBudget.MinimumWidth = 6;
            colAlertBudget.Name = "colAlertBudget";
            colAlertBudget.ReadOnly = true;
            colAlertBudget.SortMode = DataGridViewColumnSortMode.NotSortable;
            colAlertBudget.Width = 110;
            // 
            // colAlertPercent
            // 
            colAlertPercent.HeaderText = "% sử dụng";
            colAlertPercent.MinimumWidth = 6;
            colAlertPercent.Name = "colAlertPercent";
            colAlertPercent.ReadOnly = true;
            colAlertPercent.SortMode = DataGridViewColumnSortMode.NotSortable;
            colAlertPercent.Width = 85;
            // 
            // colAlertSeverity
            // 
            colAlertSeverity.HeaderText = "Mức độ";
            colAlertSeverity.MinimumWidth = 6;
            colAlertSeverity.Name = "colAlertSeverity";
            colAlertSeverity.ReadOnly = true;
            colAlertSeverity.SortMode = DataGridViewColumnSortMode.NotSortable;
            colAlertSeverity.Width = 90;
            // 
            // colAlertDesc
            // 
            colAlertDesc.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colAlertDesc.HeaderText = "Mô tả";
            colAlertDesc.MinimumWidth = 6;
            colAlertDesc.Name = "colAlertDesc";
            colAlertDesc.ReadOnly = true;
            colAlertDesc.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // pnlDetail
            // 
            pnlDetail.Controls.Add(pnlDetailBody);
            pnlDetail.Controls.Add(pnlDetailHeader);
            pnlDetail.Dock = DockStyle.Fill;
            pnlDetail.Location = new Point(744, 4);
            pnlDetail.Margin = new Padding(4, 0, 0, 0);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Size = new Size(485, 568);
            pnlDetail.TabIndex = 1;
            // 
            // pnlDetailBody
            // 
            pnlDetailBody.AutoScroll = true;
            pnlDetailBody.Controls.Add(lblNoSelection);
            pnlDetailBody.Dock = DockStyle.Fill;
            pnlDetailBody.Location = new Point(0, 48);
            pnlDetailBody.Name = "pnlDetailBody";
            pnlDetailBody.Padding = new Padding(10, 8, 10, 8);
            pnlDetailBody.Size = new Size(485, 520);
            pnlDetailBody.TabIndex = 1;
            // 
            // lblNoSelection
            // 
            lblNoSelection.Dock = DockStyle.Fill;
            lblNoSelection.Font = new Font("Segoe UI", 9.5F);
            lblNoSelection.Location = new Point(10, 8);
            lblNoSelection.Name = "lblNoSelection";
            lblNoSelection.Size = new Size(465, 504);
            lblNoSelection.TabIndex = 0;
            lblNoSelection.Text = "Chọn một cảnh báo để xem chi tiết.";
            lblNoSelection.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlDetailHeader
            // 
            pnlDetailHeader.Controls.Add(lblDetailTitle);
            pnlDetailHeader.Dock = DockStyle.Top;
            pnlDetailHeader.Location = new Point(0, 0);
            pnlDetailHeader.Name = "pnlDetailHeader";
            pnlDetailHeader.Size = new Size(485, 48);
            pnlDetailHeader.TabIndex = 0;
            // 
            // lblDetailTitle
            // 
            lblDetailTitle.Dock = DockStyle.Fill;
            lblDetailTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetailTitle.Location = new Point(0, 0);
            lblDetailTitle.Name = "lblDetailTitle";
            lblDetailTitle.Padding = new Padding(10, 0, 0, 0);
            lblDetailTitle.Size = new Size(485, 48);
            lblDetailTitle.TabIndex = 0;
            lblDetailTitle.Text = "Chi tiết cảnh báo";
            lblDetailTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // BudgetAlertsForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1237, 680);
            Controls.Add(tlpMain);
            Controls.Add(pnlBottom);
            Controls.Add(pnlFilter);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(900, 560);
            Name = "BudgetAlertsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Tất cả cảnh báo ngân sách";
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            pnlBottom.ResumeLayout(false);
            tlpMain.ResumeLayout(false);
            pnlLeft.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAlerts).EndInit();
            pnlDetail.ResumeLayout(false);
            pnlDetailBody.ResumeLayout(false);
            pnlDetailHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel    pnlFilter;
        private Label    lblYear;
        private ComboBox cmbYear;
        private Label    lblAlertType;
        private ComboBox cmbAlertType;
        private TextBox  txtSearch;
        private Button   btnFilter;
        private Panel    pnlBottom;
        private Button   btnMarkReviewed;
        private Button   btnClose;
        private TableLayoutPanel tlpMain;
        private Panel    pnlLeft;
        private DataGridView dgvAlerts;
        private DataGridViewTextBoxColumn colAlertTime;
        private DataGridViewTextBoxColumn colAlertType;
        private DataGridViewTextBoxColumn colAlertSpent;
        private DataGridViewTextBoxColumn colAlertBudget;
        private DataGridViewTextBoxColumn colAlertPercent;
        private DataGridViewTextBoxColumn colAlertSeverity;
        private DataGridViewTextBoxColumn colAlertDesc;
        private Panel pnlDetail;
        private Panel pnlDetailHeader;
        private Label lblDetailTitle;
        private Panel pnlDetailBody;
        private Label lblNoSelection;
    }
}
