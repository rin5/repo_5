namespace PersonalFinanceApp.UI.Controls
{
    partial class RecurringControl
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            lblTitle = new Label();
            btnAdd = new Button();
            pnlActionBar = new Panel();
            btnEdit = new Button();
            btnToggle = new Button();
            btnDelete = new Button();
            lblCount = new Label();
            grdRecurring = new DataGridView();
            colType = new DataGridViewTextBoxColumn();
            colAccount = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colAmount = new DataGridViewTextBoxColumn();
            colFrequency = new DataGridViewTextBoxColumn();
            colStartDate = new DataGridViewTextBoxColumn();
            colNextRun = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlHeader.SuspendLayout();
            pnlActionBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdRecurring).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(btnAdd);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1020, 60);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(4, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(260, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🔄  Giao dịch định kỳ";
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdd.Location = new Point(883, 14);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 34);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "＋  Thêm mới";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // pnlActionBar
            // 
            pnlActionBar.Controls.Add(lblCount);
            pnlActionBar.Controls.Add(btnDelete);
            pnlActionBar.Controls.Add(btnToggle);
            pnlActionBar.Controls.Add(btnEdit);
            pnlActionBar.Dock = DockStyle.Top;
            pnlActionBar.Location = new Point(0, 60);
            pnlActionBar.Name = "pnlActionBar";
            pnlActionBar.Size = new Size(1020, 44);
            pnlActionBar.TabIndex = 1;
            // 
            // btnEdit
            // 
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.Enabled = false;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 9F);
            btnEdit.Location = new Point(0, 6);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(95, 32);
            btnEdit.TabIndex = 0;
            btnEdit.Text = "✏️  Sửa";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnToggle
            // 
            btnToggle.Cursor = Cursors.Hand;
            btnToggle.Enabled = false;
            btnToggle.FlatAppearance.BorderSize = 0;
            btnToggle.FlatStyle = FlatStyle.Flat;
            btnToggle.Font = new Font("Segoe UI", 9F);
            btnToggle.Location = new Point(101, 6);
            btnToggle.Name = "btnToggle";
            btnToggle.Size = new Size(95, 32);
            btnToggle.TabIndex = 1;
            btnToggle.Text = "⏸  Bật/Tắt";
            btnToggle.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Enabled = false;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F);
            btnDelete.Location = new Point(202, 6);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(95, 32);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "🗑  Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // lblCount
            // 
            lblCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 9F);
            lblCount.Location = new Point(303, 12);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(0, 20);
            lblCount.TabIndex = 3;
            // 
            // grdRecurring
            // 
            grdRecurring.AllowUserToAddRows = false;
            grdRecurring.AllowUserToDeleteRows = false;
            grdRecurring.AllowUserToResizeRows = false;
            grdRecurring.BorderStyle = BorderStyle.None;
            grdRecurring.ColumnHeadersHeight = 36;
            grdRecurring.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grdRecurring.Columns.AddRange(new DataGridViewColumn[] { colType, colAccount, colCategory, colAmount, colFrequency, colStartDate, colNextRun, colStatus });
            grdRecurring.Dock = DockStyle.Fill;
            grdRecurring.Location = new Point(0, 104);
            grdRecurring.MultiSelect = false;
            grdRecurring.Name = "grdRecurring";
            grdRecurring.ReadOnly = true;
            grdRecurring.RowHeadersVisible = false;
            grdRecurring.RowHeadersWidth = 51;
            grdRecurring.RowTemplate.Height = 36;
            grdRecurring.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdRecurring.Size = new Size(1020, 542);
            grdRecurring.TabIndex = 2;
            // 
            // colType
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colType.DefaultCellStyle = dataGridViewCellStyle1;
            colType.HeaderText = "Loại";
            colType.MinimumWidth = 6;
            colType.Name = "colType";
            colType.ReadOnly = true;
            // 
            // colAccount
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colAccount.DefaultCellStyle = dataGridViewCellStyle2;
            colAccount.HeaderText = "Tài khoản";
            colAccount.MinimumWidth = 6;
            colAccount.Name = "colAccount";
            colAccount.ReadOnly = true;
            colAccount.Width = 160;
            // 
            // colCategory
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colCategory.DefaultCellStyle = dataGridViewCellStyle3;
            colCategory.HeaderText = "Danh mục";
            colCategory.MinimumWidth = 6;
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            colCategory.Width = 130;
            // 
            // colAmount
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            colAmount.DefaultCellStyle = dataGridViewCellStyle4;
            colAmount.HeaderText = "Số tiền";
            colAmount.MinimumWidth = 6;
            colAmount.Name = "colAmount";
            colAmount.ReadOnly = true;
            colAmount.Width = 140;
            // 
            // colFrequency
            // 
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colFrequency.DefaultCellStyle = dataGridViewCellStyle5;
            colFrequency.HeaderText = "Tần suất";
            colFrequency.MinimumWidth = 6;
            colFrequency.Name = "colFrequency";
            colFrequency.ReadOnly = true;
            colFrequency.Width = 110;
            // 
            // colStartDate
            // 
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colStartDate.DefaultCellStyle = dataGridViewCellStyle6;
            colStartDate.HeaderText = "Bắt đầu";
            colStartDate.MinimumWidth = 6;
            colStartDate.Name = "colStartDate";
            colStartDate.ReadOnly = true;
            // 
            // colNextRun
            // 
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colNextRun.DefaultCellStyle = dataGridViewCellStyle7;
            colNextRun.HeaderText = "Chạy tiếp theo";
            colNextRun.MinimumWidth = 6;
            colNextRun.Name = "colNextRun";
            colNextRun.ReadOnly = true;
            colNextRun.Width = 130;
            // 
            // colStatus
            // 
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colStatus.DefaultCellStyle = dataGridViewCellStyle8;
            colStatus.HeaderText = "Trạng thái";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.Width = 110;
            // 
            // RecurringControl
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grdRecurring);
            Controls.Add(pnlActionBar);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.5F);
            Name = "RecurringControl";
            Size = new Size(1020, 646);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlActionBar.ResumeLayout(false);
            pnlActionBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grdRecurring).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Button btnAdd;
        private Label lblTitle;
        private Panel pnlActionBar;
        private Button btnEdit;
        private Label lblCount;
        private Button btnDelete;
        private Button btnToggle;
        private DataGridView grdRecurring;
        private DataGridViewTextBoxColumn colType;
        private DataGridViewTextBoxColumn colAccount;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colAmount;
        private DataGridViewTextBoxColumn colFrequency;
        private DataGridViewTextBoxColumn colStartDate;
        private DataGridViewTextBoxColumn colNextRun;
        private DataGridViewTextBoxColumn colStatus;
    }
}
