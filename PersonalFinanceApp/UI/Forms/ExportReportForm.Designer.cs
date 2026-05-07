namespace PersonalFinanceApp.UI.Forms
{
    partial class ExportReportForm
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
            pnlMain            = new Panel();
            lblTitle           = new Label();
            grpSections        = new GroupBox();
            chkSummary         = new CheckBox();
            chkDetailedReport  = new CheckBox();
            chkCharts          = new CheckBox();
            chkAnalytics       = new CheckBox();
            grpFilters         = new GroupBox();
            chkIncome          = new CheckBox();
            chkExpense         = new CheckBox();
            grpDateRange       = new GroupBox();
            lblFromDate        = new Label();
            dtpExportFrom      = new DateTimePicker();
            lblToDate          = new Label();
            dtpExportTo        = new DateTimePicker();
            grpExportType      = new GroupBox();
            radExcel           = new RadioButton();
            pnlButtons         = new Panel();
            btnExportNow       = new Button();
            btnCancel          = new Button();
            pnlMain.SuspendLayout();
            grpSections.SuspendLayout();
            grpFilters.SuspendLayout();
            grpDateRange.SuspendLayout();
            grpExportType.SuspendLayout();
            pnlButtons.SuspendLayout();
            SuspendLayout();

            // pnlMain
            pnlMain.Controls.Add(pnlButtons);
            pnlMain.Controls.Add(grpExportType);
            pnlMain.Controls.Add(grpDateRange);
            pnlMain.Controls.Add(grpFilters);
            pnlMain.Controls.Add(grpSections);
            pnlMain.Controls.Add(lblTitle);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Padding = new Padding(20);
            pnlMain.Size = new Size(460, 540);
            pnlMain.TabIndex = 0;

            // lblTitle
            lblTitle.AutoSize = false;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(420, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Xuất Báo Cáo Excel";

            // grpSections
            grpSections.Controls.Add(chkAnalytics);
            grpSections.Controls.Add(chkCharts);
            grpSections.Controls.Add(chkDetailedReport);
            grpSections.Controls.Add(chkSummary);
            grpSections.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            grpSections.Location = new Point(20, 68);
            grpSections.Name = "grpSections";
            grpSections.Size = new Size(420, 120);
            grpSections.TabIndex = 1;
            grpSections.Text = "Nội dung xuất";

            chkSummary.AutoSize = true;
            chkSummary.Checked = true;
            chkSummary.CheckState = CheckState.Checked;
            chkSummary.Font = new Font("Segoe UI", 9.5F);
            chkSummary.Location = new Point(16, 28);
            chkSummary.Name = "chkSummary";
            chkSummary.Size = new Size(90, 25);
            chkSummary.TabIndex = 0;
            chkSummary.Text = "Tổng quan";

            chkDetailedReport.AutoSize = true;
            chkDetailedReport.Checked = true;
            chkDetailedReport.CheckState = CheckState.Checked;
            chkDetailedReport.Font = new Font("Segoe UI", 9.5F);
            chkDetailedReport.Location = new Point(16, 58);
            chkDetailedReport.Name = "chkDetailedReport";
            chkDetailedReport.Size = new Size(140, 25);
            chkDetailedReport.TabIndex = 1;
            chkDetailedReport.Text = "Báo cáo chi tiết";

            chkCharts.AutoSize = true;
            chkCharts.Checked = true;
            chkCharts.CheckState = CheckState.Checked;
            chkCharts.Font = new Font("Segoe UI", 9.5F);
            chkCharts.Location = new Point(220, 28);
            chkCharts.Name = "chkCharts";
            chkCharts.Size = new Size(130, 25);
            chkCharts.TabIndex = 2;
            chkCharts.Text = "Dữ liệu biểu đồ";

            chkAnalytics.AutoSize = true;
            chkAnalytics.Checked = true;
            chkAnalytics.CheckState = CheckState.Checked;
            chkAnalytics.Font = new Font("Segoe UI", 9.5F);
            chkAnalytics.Location = new Point(220, 58);
            chkAnalytics.Name = "chkAnalytics";
            chkAnalytics.Size = new Size(80, 25);
            chkAnalytics.TabIndex = 3;
            chkAnalytics.Text = "Phân tích";

            // grpFilters
            grpFilters.Controls.Add(chkExpense);
            grpFilters.Controls.Add(chkIncome);
            grpFilters.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            grpFilters.Location = new Point(20, 200);
            grpFilters.Name = "grpFilters";
            grpFilters.Size = new Size(420, 72);
            grpFilters.TabIndex = 2;
            grpFilters.Text = "Bộ lọc giao dịch";

            chkIncome.AutoSize = true;
            chkIncome.Checked = true;
            chkIncome.CheckState = CheckState.Checked;
            chkIncome.Font = new Font("Segoe UI", 9.5F);
            chkIncome.Location = new Point(16, 30);
            chkIncome.Name = "chkIncome";
            chkIncome.Size = new Size(100, 25);
            chkIncome.TabIndex = 0;
            chkIncome.Text = "Thu nhập";

            chkExpense.AutoSize = true;
            chkExpense.Checked = true;
            chkExpense.CheckState = CheckState.Checked;
            chkExpense.Font = new Font("Segoe UI", 9.5F);
            chkExpense.Location = new Point(140, 30);
            chkExpense.Name = "chkExpense";
            chkExpense.Size = new Size(100, 25);
            chkExpense.TabIndex = 1;
            chkExpense.Text = "Chi tiêu";

            // grpDateRange
            grpDateRange.Controls.Add(dtpExportTo);
            grpDateRange.Controls.Add(lblToDate);
            grpDateRange.Controls.Add(dtpExportFrom);
            grpDateRange.Controls.Add(lblFromDate);
            grpDateRange.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            grpDateRange.Location = new Point(20, 284);
            grpDateRange.Name = "grpDateRange";
            grpDateRange.Size = new Size(420, 70);
            grpDateRange.TabIndex = 3;
            grpDateRange.Text = "Khoảng thời gian";

            lblFromDate.AutoSize = true;
            lblFromDate.Font = new Font("Segoe UI", 9.5F);
            lblFromDate.Location = new Point(16, 32);
            lblFromDate.Name = "lblFromDate";
            lblFromDate.Size = new Size(28, 21);
            lblFromDate.Text = "Từ:";

            dtpExportFrom.CustomFormat = "dd/MM/yyyy";
            dtpExportFrom.Font = new Font("Segoe UI", 9.5F);
            dtpExportFrom.Format = DateTimePickerFormat.Custom;
            dtpExportFrom.Location = new Point(48, 27);
            dtpExportFrom.Name = "dtpExportFrom";
            dtpExportFrom.Size = new Size(130, 27);
            dtpExportFrom.TabIndex = 0;

            lblToDate.AutoSize = true;
            lblToDate.Font = new Font("Segoe UI", 9.5F);
            lblToDate.Location = new Point(196, 32);
            lblToDate.Name = "lblToDate";
            lblToDate.Size = new Size(34, 21);
            lblToDate.Text = "Đến:";

            dtpExportTo.CustomFormat = "dd/MM/yyyy";
            dtpExportTo.Font = new Font("Segoe UI", 9.5F);
            dtpExportTo.Format = DateTimePickerFormat.Custom;
            dtpExportTo.Location = new Point(236, 27);
            dtpExportTo.Name = "dtpExportTo";
            dtpExportTo.Size = new Size(130, 27);
            dtpExportTo.TabIndex = 1;

            // grpExportType
            grpExportType.Controls.Add(radExcel);
            grpExportType.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            grpExportType.Location = new Point(20, 364);
            grpExportType.Name = "grpExportType";
            grpExportType.Size = new Size(420, 56);
            grpExportType.TabIndex = 4;
            grpExportType.Text = "Định dạng";

            radExcel.AutoSize = true;
            radExcel.Checked = true;
            radExcel.Font = new Font("Segoe UI", 9.5F);
            radExcel.Location = new Point(16, 24);
            radExcel.Name = "radExcel";
            radExcel.Size = new Size(120, 25);
            radExcel.TabIndex = 0;
            radExcel.TabStop = true;
            radExcel.Text = "Excel (.xlsx)";

            // pnlButtons
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Controls.Add(btnExportNow);
            pnlButtons.Location = new Point(20, 430);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(420, 50);
            pnlButtons.TabIndex = 5;

            btnExportNow.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnExportNow.Location = new Point(0, 8);
            btnExportNow.Name = "btnExportNow";
            btnExportNow.Size = new Size(190, 36);
            btnExportNow.TabIndex = 0;
            btnExportNow.Text = "📥 Xuất";
            btnExportNow.UseVisualStyleBackColor = true;

            btnCancel.Font = new Font("Segoe UI", 10.2F);
            btnCancel.Location = new Point(204, 8);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 36);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = true;

            // ExportReportForm
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 500);
            Controls.Add(pnlMain);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ExportReportForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Xuất Báo Cáo";

            pnlMain.ResumeLayout(false);
            grpSections.ResumeLayout(false);
            grpSections.PerformLayout();
            grpFilters.ResumeLayout(false);
            grpFilters.PerformLayout();
            grpDateRange.ResumeLayout(false);
            grpDateRange.PerformLayout();
            grpExportType.ResumeLayout(false);
            grpExportType.PerformLayout();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMain;
        private Label lblTitle;
        private GroupBox grpSections;
        private CheckBox chkSummary;
        private CheckBox chkDetailedReport;
        private CheckBox chkCharts;
        private CheckBox chkAnalytics;
        private GroupBox grpFilters;
        private CheckBox chkIncome;
        private CheckBox chkExpense;
        private GroupBox grpDateRange;
        private Label lblFromDate;
        private DateTimePicker dtpExportFrom;
        private Label lblToDate;
        private DateTimePicker dtpExportTo;
        private GroupBox grpExportType;
        private RadioButton radExcel;
        private Panel pnlButtons;
        private Button btnExportNow;
        private Button btnCancel;
    }
}
