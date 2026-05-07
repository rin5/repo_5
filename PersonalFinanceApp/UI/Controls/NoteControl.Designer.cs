namespace PersonalFinanceApp.UI.Controls
{
    partial class NoteControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            pnlHeader = new Panel();
            btnRefresh = new Button();
            btnAdd = new Button();
            lblTitle = new Label();
            pnlActionBar = new Panel();
            lblCount = new Label();
            btnDelete = new Button();
            btnEdit = new Button();
            grdNotes = new DataGridView();
            colNoteDate = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colNoteTitle = new DataGridViewTextBoxColumn();
            colContent = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            btnMarkRead = new Button();
            pnlHeader.SuspendLayout();
            pnlActionBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdNotes).BeginInit();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(btnRefresh);
            pnlHeader.Controls.Add(btnAdd);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1020, 60);
            pnlHeader.TabIndex = 0;
            // 
            // btnRefresh
            // 
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.Location = new Point(886, 14);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(120, 34);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "↻  Làm mới";
            // 
            // btnAdd
            // 
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdd.Location = new Point(760, 14);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 34);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "＋  Thêm mới";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(4, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(256, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📝  Ghi chú kế hoạch";
            // 
            // pnlActionBar
            // 
            pnlActionBar.Controls.Add(btnMarkRead);
            pnlActionBar.Controls.Add(lblCount);
            pnlActionBar.Controls.Add(btnDelete);
            pnlActionBar.Controls.Add(btnEdit);
            pnlActionBar.Dock = DockStyle.Top;
            pnlActionBar.Location = new Point(0, 60);
            pnlActionBar.Name = "pnlActionBar";
            pnlActionBar.Size = new Size(1020, 44);
            pnlActionBar.TabIndex = 1;
            // 
            // lblCount
            // 
            lblCount.AutoSize = true;
            lblCount.Font = new Font("Segoe UI", 9F);
            lblCount.Location = new Point(356, 13);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(0, 20);
            lblCount.TabIndex = 3;
            // 
            // btnDelete
            // 
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.Enabled = false;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Location = new Point(96, 6);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(90, 32);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "🗑  Xóa";
            // 
            // btnEdit
            // 
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.Enabled = false;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Location = new Point(0, 6);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(90, 32);
            btnEdit.TabIndex = 0;
            btnEdit.Text = "✏️  Sửa";
            // 
            // grdNotes
            // 
            grdNotes.AllowUserToAddRows = false;
            grdNotes.AllowUserToDeleteRows = false;
            grdNotes.AllowUserToResizeRows = false;
            grdNotes.BorderStyle = BorderStyle.None;
            grdNotes.ColumnHeadersHeight = 36;
            grdNotes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grdNotes.Columns.AddRange(new DataGridViewColumn[] { colNoteDate, colCategory, colNoteTitle, colContent, colStatus });
            grdNotes.Dock = DockStyle.Fill;
            grdNotes.Location = new Point(0, 104);
            grdNotes.MultiSelect = false;
            grdNotes.Name = "grdNotes";
            grdNotes.ReadOnly = true;
            grdNotes.RowHeadersVisible = false;
            grdNotes.RowHeadersWidth = 51;
            grdNotes.RowTemplate.Height = 36;
            grdNotes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdNotes.Size = new Size(1020, 542);
            grdNotes.TabIndex = 2;
            // 
            // colNoteDate
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colNoteDate.DefaultCellStyle = dataGridViewCellStyle3;
            colNoteDate.HeaderText = "Ngày";
            colNoteDate.MinimumWidth = 6;
            colNoteDate.Name = "colNoteDate";
            colNoteDate.ReadOnly = true;
            colNoteDate.Width = 110;
            // 
            // colCategory
            // 
            colCategory.HeaderText = "Danh mục";
            colCategory.MinimumWidth = 6;
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            colCategory.Width = 150;
            // 
            // colNoteTitle
            // 
            colNoteTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colNoteTitle.HeaderText = "Tiêu đề";
            colNoteTitle.MinimumWidth = 6;
            colNoteTitle.Name = "colNoteTitle";
            colNoteTitle.ReadOnly = true;
            // 
            // colContent
            // 
            colContent.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colContent.HeaderText = "Nội dung";
            colContent.MinimumWidth = 6;
            colContent.Name = "colContent";
            colContent.ReadOnly = true;
            // 
            // colStatus
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colStatus.DefaultCellStyle = dataGridViewCellStyle4;
            colStatus.HeaderText = "Trạng thái";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.Width = 120;
            // 
            // btnMarkRead
            // 
            btnMarkRead.Cursor = Cursors.Hand;
            btnMarkRead.Enabled = false;
            btnMarkRead.FlatAppearance.BorderSize = 0;
            btnMarkRead.FlatStyle = FlatStyle.Flat;
            btnMarkRead.Location = new Point(192, 6);
            btnMarkRead.Name = "btnMarkRead";
            btnMarkRead.Size = new Size(158, 32);
            btnMarkRead.TabIndex = 4;
            btnMarkRead.Text = "✓  Đánh dấu đã đọc";
            // 
            // NoteControl
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(grdNotes);
            Controls.Add(pnlActionBar);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.5F);
            Name = "NoteControl";
            Size = new Size(1020, 646);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlActionBar.ResumeLayout(false);
            pnlActionBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grdNotes).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel              pnlHeader;
        private Label              lblTitle;
        private Button             btnAdd;
        private Panel              pnlActionBar;
        private Button             btnEdit;
        private Button             btnDelete;
        private Label              lblCount;
        private DataGridView       grdNotes;
        private DataGridViewTextBoxColumn colNoteDate;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colNoteTitle;
        private DataGridViewTextBoxColumn colContent;
        private DataGridViewTextBoxColumn colStatus;
        private Button btnRefresh;
        private Button btnMarkRead;
    }
}
