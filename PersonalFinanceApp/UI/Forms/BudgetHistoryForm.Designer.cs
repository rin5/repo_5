namespace PersonalFinanceApp.UI.Forms
{
    partial class BudgetHistoryForm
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
            cmbYear = new ComboBox();
            lblYear = new Label();
            pnlBottom = new Panel();
            btnClose = new Button();
            dgvHistory = new DataGridView();
            colHistTime = new DataGridViewTextBoxColumn();
            colHistAction = new DataGridViewTextBoxColumn();
            colHistCategory = new DataGridViewTextBoxColumn();
            colHistOldValue = new DataGridViewTextBoxColumn();
            colHistNewValue = new DataGridViewTextBoxColumn();
            colHistDelta = new DataGridViewTextBoxColumn();
            colHistUser = new DataGridViewTextBoxColumn();
            pnlFilter.SuspendLayout();
            pnlBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            SuspendLayout();
            //
            // pnlFilter
            //
            pnlFilter.Controls.Add(btnFilter);
            pnlFilter.Controls.Add(cmbYear);
            pnlFilter.Controls.Add(lblYear);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Location = new Point(0, 0);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Padding = new Padding(12, 0, 12, 0);
            pnlFilter.Size = new Size(900, 52);
            pnlFilter.TabIndex = 0;
            //
            // lblYear
            //
            lblYear.AutoSize = true;
            lblYear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblYear.Location = new Point(16, 16);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(36, 21);
            lblYear.TabIndex = 0;
            lblYear.Text = "Năm:";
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
            // btnFilter
            //
            btnFilter.Location = new Point(172, 12);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(80, 30);
            btnFilter.TabIndex = 2;
            btnFilter.Text = "Lọc";
            btnFilter.UseVisualStyleBackColor = true;
            //
            // pnlBottom
            //
            pnlBottom.Controls.Add(btnClose);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 528);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Padding = new Padding(12, 0, 12, 0);
            pnlBottom.Size = new Size(900, 52);
            pnlBottom.TabIndex = 2;
            //
            // btnClose
            //
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.Location = new Point(808, 11);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(80, 32);
            btnClose.TabIndex = 0;
            btnClose.Text = "Đóng";
            btnClose.UseVisualStyleBackColor = true;
            //
            // dgvHistory
            //
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.AllowUserToResizeRows = false;
            dgvHistory.ColumnHeadersHeight = 34;
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvHistory.Columns.AddRange(new DataGridViewColumn[] { colHistTime, colHistAction, colHistCategory, colHistOldValue, colHistNewValue, colHistDelta, colHistUser });
            dgvHistory.Dock = DockStyle.Fill;
            dgvHistory.Location = new Point(0, 52);
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.RowHeadersWidth = 51;
            dgvHistory.RowTemplate.Height = 30;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.Size = new Size(900, 476);
            dgvHistory.TabIndex = 1;
            //
            // colHistTime
            //
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colHistTime.DefaultCellStyle = dataGridViewCellStyle1;
            colHistTime.HeaderText = "Thời gian";
            colHistTime.Name = "colHistTime";
            colHistTime.ReadOnly = true;
            colHistTime.SortMode = DataGridViewColumnSortMode.NotSortable;
            colHistTime.Width = 100;
            //
            // colHistAction
            //
            colHistAction.HeaderText = "Hành động";
            colHistAction.Name = "colHistAction";
            colHistAction.ReadOnly = true;
            colHistAction.SortMode = DataGridViewColumnSortMode.NotSortable;
            colHistAction.Width = 140;
            //
            // colHistCategory
            //
            colHistCategory.HeaderText = "Danh mục";
            colHistCategory.Name = "colHistCategory";
            colHistCategory.ReadOnly = true;
            colHistCategory.SortMode = DataGridViewColumnSortMode.NotSortable;
            colHistCategory.Width = 110;
            //
            // colHistOldValue
            //
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            colHistOldValue.DefaultCellStyle = dataGridViewCellStyle2;
            colHistOldValue.HeaderText = "Giá trị cũ";
            colHistOldValue.Name = "colHistOldValue";
            colHistOldValue.ReadOnly = true;
            colHistOldValue.SortMode = DataGridViewColumnSortMode.NotSortable;
            colHistOldValue.Width = 130;
            //
            // colHistNewValue
            //
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            colHistNewValue.DefaultCellStyle = dataGridViewCellStyle3;
            colHistNewValue.HeaderText = "Giá trị mới";
            colHistNewValue.Name = "colHistNewValue";
            colHistNewValue.ReadOnly = true;
            colHistNewValue.SortMode = DataGridViewColumnSortMode.NotSortable;
            colHistNewValue.Width = 130;
            //
            // colHistDelta
            //
            colHistDelta.HeaderText = "Thay đổi";
            colHistDelta.Name = "colHistDelta";
            colHistDelta.ReadOnly = true;
            colHistDelta.SortMode = DataGridViewColumnSortMode.NotSortable;
            colHistDelta.Width = 110;
            //
            // colHistUser
            //
            colHistUser.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colHistUser.HeaderText = "Người thực hiện";
            colHistUser.Name = "colHistUser";
            colHistUser.ReadOnly = true;
            colHistUser.SortMode = DataGridViewColumnSortMode.NotSortable;
            //
            // BudgetHistoryForm
            //
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 580);
            Controls.Add(dgvHistory);
            Controls.Add(pnlBottom);
            Controls.Add(pnlFilter);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(750, 480);
            Name = "BudgetHistoryForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Lịch sử thay đổi ngân sách";
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            pnlBottom.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel  pnlFilter;
        private Label  lblYear;
        private ComboBox cmbYear;
        private Button btnFilter;
        private Panel  pnlBottom;
        private Button btnClose;
        private DataGridView dgvHistory;
        private DataGridViewTextBoxColumn colHistTime;
        private DataGridViewTextBoxColumn colHistAction;
        private DataGridViewTextBoxColumn colHistCategory;
        private DataGridViewTextBoxColumn colHistOldValue;
        private DataGridViewTextBoxColumn colHistNewValue;
        private DataGridViewTextBoxColumn colHistDelta;
        private DataGridViewTextBoxColumn colHistUser;
    }
}
