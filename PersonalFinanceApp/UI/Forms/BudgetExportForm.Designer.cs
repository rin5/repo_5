namespace PersonalFinanceApp.UI.Forms
{
    partial class BudgetExportForm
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
            pnlHeader = new Panel();
            lblTitle = new Label();
            pnlBody = new Panel();
            cmbYear = new ComboBox();
            lblYear = new Label();
            lblContent = new Label();
            chkBudgetList = new CheckBox();
            chkAlerts = new CheckBox();
            chkHistory = new CheckBox();
            pnlButtons = new Panel();
            btnExportNow = new Button();
            btnCancel = new Button();
            pnlHeader.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(440, 52);
            pnlHeader.TabIndex = 0;
            //
            // lblTitle
            //
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(14, 0, 0, 0);
            lblTitle.Size = new Size(440, 52);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Xuất dữ liệu ngân sách";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlBody
            //
            pnlBody.Controls.Add(chkHistory);
            pnlBody.Controls.Add(chkAlerts);
            pnlBody.Controls.Add(chkBudgetList);
            pnlBody.Controls.Add(lblContent);
            pnlBody.Controls.Add(cmbYear);
            pnlBody.Controls.Add(lblYear);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 52);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(14, 12, 14, 0);
            pnlBody.Size = new Size(440, 175);
            pnlBody.TabIndex = 1;
            //
            // lblYear
            //
            lblYear.AutoSize = true;
            lblYear.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblYear.Location = new Point(14, 14);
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
            cmbYear.Location = new Point(68, 10);
            cmbYear.Name = "cmbYear";
            cmbYear.Size = new Size(90, 29);
            cmbYear.TabIndex = 1;
            //
            // lblContent
            //
            lblContent.AutoSize = true;
            lblContent.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblContent.Location = new Point(14, 52);
            lblContent.Name = "lblContent";
            lblContent.Size = new Size(103, 21);
            lblContent.TabIndex = 2;
            lblContent.Text = "Nội dung xuất:";
            //
            // chkBudgetList
            //
            chkBudgetList.AutoSize = true;
            chkBudgetList.Checked = true;
            chkBudgetList.CheckState = CheckState.Checked;
            chkBudgetList.Font = new Font("Segoe UI", 9.5F);
            chkBudgetList.Location = new Point(14, 82);
            chkBudgetList.Name = "chkBudgetList";
            chkBudgetList.Size = new Size(247, 25);
            chkBudgetList.TabIndex = 3;
            chkBudgetList.Text = "Danh sách ngân sách theo tháng";
            chkBudgetList.UseVisualStyleBackColor = true;
            //
            // chkAlerts
            //
            chkAlerts.AutoSize = true;
            chkAlerts.Checked = true;
            chkAlerts.CheckState = CheckState.Checked;
            chkAlerts.Font = new Font("Segoe UI", 9.5F);
            chkAlerts.Location = new Point(14, 114);
            chkAlerts.Name = "chkAlerts";
            chkAlerts.Size = new Size(175, 25);
            chkAlerts.TabIndex = 4;
            chkAlerts.Text = "Cảnh báo ngân sách";
            chkAlerts.UseVisualStyleBackColor = true;
            //
            // chkHistory
            //
            chkHistory.AutoSize = true;
            chkHistory.Checked = true;
            chkHistory.CheckState = CheckState.Checked;
            chkHistory.Font = new Font("Segoe UI", 9.5F);
            chkHistory.Location = new Point(14, 146);
            chkHistory.Name = "chkHistory";
            chkHistory.Size = new Size(185, 25);
            chkHistory.TabIndex = 5;
            chkHistory.Text = "Lịch sử thay đổi ngân sách";
            chkHistory.UseVisualStyleBackColor = true;
            //
            // pnlButtons
            //
            pnlButtons.Controls.Add(btnExportNow);
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 227);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(440, 52);
            pnlButtons.TabIndex = 2;
            //
            // btnExportNow
            //
            btnExportNow.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExportNow.Cursor = Cursors.Hand;
            btnExportNow.FlatAppearance.BorderSize = 0;
            btnExportNow.FlatStyle = FlatStyle.Flat;
            btnExportNow.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnExportNow.Location = new Point(240, 10);
            btnExportNow.Name = "btnExportNow";
            btnExportNow.Size = new Size(100, 32);
            btnExportNow.TabIndex = 0;
            btnExportNow.Text = "📥 Xuất";
            //
            // btnCancel
            //
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.5F);
            btnCancel.Location = new Point(350, 10);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(76, 32);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Đóng";
            //
            // BudgetExportForm
            //
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(440, 279);
            Controls.Add(pnlBody);
            Controls.Add(pnlButtons);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "BudgetExportForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Xuất dữ liệu ngân sách";
            pnlHeader.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel    pnlHeader;
        private Label    lblTitle;
        private Panel    pnlBody;
        private Label    lblYear;
        private ComboBox cmbYear;
        private Label    lblContent;
        private CheckBox chkBudgetList;
        private CheckBox chkAlerts;
        private CheckBox chkHistory;
        private Panel    pnlButtons;
        private Button   btnExportNow;
        private Button   btnCancel;
    }
}
