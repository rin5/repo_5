namespace PersonalFinanceApp.UI.Controls
{
    partial class DashboardControl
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
            pnlKpiRow = new Panel();
            cardNetWorth = new Panel();
            lblNetWorthAmount = new Label();
            lblNetWorthTitle = new Label();
            cardBalance = new Panel();
            lblBalanceAmount = new Label();
            lblBalanceTitle = new Label();
            cardExpense = new Panel();
            lblExpenseAmount = new Label();
            lblExpenseTitle = new Label();
            cardIncome = new Panel();
            lblIncomeAmount = new Label();
            lblIncomeTitle = new Label();
            lblHealthBadge = new Label();
            lblHealthLabel = new Label();
            pnlMiddleRow = new Panel();
            pnlEvaluate = new Panel();
            lblEvaluateTip = new Label();
            lblEvaluateScore = new Label();
            lblEvaluate = new Label();
            pnlBudgetArea = new Panel();
            lblBudgetWarning = new Label();
            lblBudgetRemaining = new Label();
            lblBudgetAmount = new Label();
            pgbBudget = new ProgressBar();
            lblBudgetMonth = new Label();
            lblBudgetTitle = new Label();
            pnlChartArea = new Panel();
            picCategoryChart = new PictureBox();
            lblChartPeriod = new Label();
            lblChartTitle = new Label();
            pnlRecentTransactions = new Panel();
            grdRecentTransactions = new DataGridView();
            pnlRecentHeader = new Panel();
            btnRefresh = new Button();
            lblRecentTitle = new Label();
            pnlKpiRow.SuspendLayout();
            cardNetWorth.SuspendLayout();
            cardBalance.SuspendLayout();
            cardExpense.SuspendLayout();
            cardIncome.SuspendLayout();
            pnlMiddleRow.SuspendLayout();
            pnlEvaluate.SuspendLayout();
            pnlBudgetArea.SuspendLayout();
            pnlChartArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCategoryChart).BeginInit();
            pnlRecentTransactions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdRecentTransactions).BeginInit();
            pnlRecentHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlKpiRow
            // 
            pnlKpiRow.Controls.Add(cardNetWorth);
            pnlKpiRow.Controls.Add(cardBalance);
            pnlKpiRow.Controls.Add(cardExpense);
            pnlKpiRow.Controls.Add(cardIncome);
            pnlKpiRow.Dock = DockStyle.Top;
            pnlKpiRow.Location = new Point(0, 0);
            pnlKpiRow.Name = "pnlKpiRow";
            pnlKpiRow.Size = new Size(1020, 122);
            pnlKpiRow.TabIndex = 0;
            // 
            // cardNetWorth
            // 
            cardNetWorth.Controls.Add(lblNetWorthAmount);
            cardNetWorth.Controls.Add(lblNetWorthTitle);
            cardNetWorth.Location = new Point(756, 0);
            cardNetWorth.Name = "cardNetWorth";
            cardNetWorth.Size = new Size(240, 108);
            cardNetWorth.TabIndex = 4;
            // 
            // lblNetWorthAmount
            // 
            lblNetWorthAmount.AutoSize = true;
            lblNetWorthAmount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblNetWorthAmount.Location = new Point(16, 52);
            lblNetWorthAmount.Name = "lblNetWorthAmount";
            lblNetWorthAmount.Size = new Size(54, 46);
            lblNetWorthAmount.TabIndex = 1;
            lblNetWorthAmount.Text = "—";
            // 
            // lblNetWorthTitle
            // 
            lblNetWorthTitle.AutoSize = true;
            lblNetWorthTitle.Location = new Point(16, 16);
            lblNetWorthTitle.Name = "lblNetWorthTitle";
            lblNetWorthTitle.Size = new Size(88, 20);
            lblNetWorthTitle.TabIndex = 0;
            lblNetWorthTitle.Text = "Tài sản ròng";
            // 
            // cardBalance
            // 
            cardBalance.Controls.Add(lblBalanceAmount);
            cardBalance.Controls.Add(lblBalanceTitle);
            cardBalance.Location = new Point(504, 0);
            cardBalance.Name = "cardBalance";
            cardBalance.Size = new Size(240, 108);
            cardBalance.TabIndex = 3;
            // 
            // lblBalanceAmount
            // 
            lblBalanceAmount.AutoSize = true;
            lblBalanceAmount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblBalanceAmount.Location = new Point(16, 52);
            lblBalanceAmount.Name = "lblBalanceAmount";
            lblBalanceAmount.Size = new Size(54, 46);
            lblBalanceAmount.TabIndex = 1;
            lblBalanceAmount.Text = "—";
            // 
            // lblBalanceTitle
            // 
            lblBalanceTitle.AutoSize = true;
            lblBalanceTitle.Location = new Point(16, 16);
            lblBalanceTitle.Name = "lblBalanceTitle";
            lblBalanceTitle.Size = new Size(101, 20);
            lblBalanceTitle.TabIndex = 0;
            lblBalanceTitle.Text = "Số dư hiện tại";
            // 
            // cardExpense
            // 
            cardExpense.Controls.Add(lblExpenseAmount);
            cardExpense.Controls.Add(lblExpenseTitle);
            cardExpense.Location = new Point(252, 0);
            cardExpense.Name = "cardExpense";
            cardExpense.Size = new Size(240, 108);
            cardExpense.TabIndex = 2;
            // 
            // lblExpenseAmount
            // 
            lblExpenseAmount.AutoSize = true;
            lblExpenseAmount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblExpenseAmount.Location = new Point(16, 52);
            lblExpenseAmount.Name = "lblExpenseAmount";
            lblExpenseAmount.Size = new Size(54, 46);
            lblExpenseAmount.TabIndex = 1;
            lblExpenseAmount.Text = "—";
            // 
            // lblExpenseTitle
            // 
            lblExpenseTitle.AutoSize = true;
            lblExpenseTitle.Location = new Point(16, 16);
            lblExpenseTitle.Name = "lblExpenseTitle";
            lblExpenseTitle.Size = new Size(66, 20);
            lblExpenseTitle.TabIndex = 0;
            lblExpenseTitle.Text = "Tổng chi";
            // 
            // cardIncome
            // 
            cardIncome.Controls.Add(lblIncomeAmount);
            cardIncome.Controls.Add(lblIncomeTitle);
            cardIncome.Location = new Point(0, 0);
            cardIncome.Name = "cardIncome";
            cardIncome.Size = new Size(240, 108);
            cardIncome.TabIndex = 0;
            // 
            // lblIncomeAmount
            // 
            lblIncomeAmount.AutoSize = true;
            lblIncomeAmount.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblIncomeAmount.Location = new Point(16, 52);
            lblIncomeAmount.Name = "lblIncomeAmount";
            lblIncomeAmount.Size = new Size(54, 46);
            lblIncomeAmount.TabIndex = 1;
            lblIncomeAmount.Text = "—";
            // 
            // lblIncomeTitle
            // 
            lblIncomeTitle.AutoSize = true;
            lblIncomeTitle.Location = new Point(16, 16);
            lblIncomeTitle.Name = "lblIncomeTitle";
            lblIncomeTitle.Size = new Size(68, 20);
            lblIncomeTitle.TabIndex = 0;
            lblIncomeTitle.Text = "Tổng thu";
            // 
            // lblHealthBadge
            // 
            lblHealthBadge.Font = new Font("Segoe UI", 48F, FontStyle.Bold);
            lblHealthBadge.Location = new Point(14, 36);
            lblHealthBadge.Name = "lblHealthBadge";
            lblHealthBadge.Size = new Size(90, 80);
            lblHealthBadge.TabIndex = 2;
            lblHealthBadge.Text = "—";
            lblHealthBadge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblHealthLabel
            // 
            lblHealthLabel.AutoSize = true;
            lblHealthLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblHealthLabel.Location = new Point(108, 56);
            lblHealthLabel.Name = "lblHealthLabel";
            lblHealthLabel.Size = new Size(83, 23);
            lblHealthLabel.TabIndex = 3;
            lblHealthLabel.Text = "Sức khỏe";
            // 
            // pnlMiddleRow
            // 
            pnlMiddleRow.Controls.Add(pnlEvaluate);
            pnlMiddleRow.Controls.Add(pnlBudgetArea);
            pnlMiddleRow.Controls.Add(pnlChartArea);
            pnlMiddleRow.Dock = DockStyle.Top;
            pnlMiddleRow.Location = new Point(0, 122);
            pnlMiddleRow.Name = "pnlMiddleRow";
            pnlMiddleRow.Size = new Size(1020, 260);
            pnlMiddleRow.TabIndex = 1;
            // 
            // pnlEvaluate
            // 
            pnlEvaluate.Controls.Add(lblEvaluateTip);
            pnlEvaluate.Controls.Add(lblEvaluateScore);
            pnlEvaluate.Controls.Add(lblEvaluate);
            pnlEvaluate.Controls.Add(lblHealthBadge);
            pnlEvaluate.Controls.Add(lblHealthLabel);
            pnlEvaluate.Dock = DockStyle.Right;
            pnlEvaluate.Location = new Point(756, 0);
            pnlEvaluate.Name = "pnlEvaluate";
            pnlEvaluate.Size = new Size(264, 260);
            pnlEvaluate.TabIndex = 2;
            // 
            // lblEvaluateTip
            // 
            lblEvaluateTip.Font = new Font("Segoe UI", 8F);
            lblEvaluateTip.Location = new Point(14, 130);
            lblEvaluateTip.Name = "lblEvaluateTip";
            lblEvaluateTip.Size = new Size(236, 120);
            lblEvaluateTip.TabIndex = 6;
            lblEvaluateTip.Text = "Xem chi tiết tại tab Phân tích trong mục Báo cáo.";
            // 
            // lblEvaluateScore
            // 
            lblEvaluateScore.AutoSize = true;
            lblEvaluateScore.Font = new Font("Segoe UI", 8.5F);
            lblEvaluateScore.Location = new Point(108, 78);
            lblEvaluateScore.Name = "lblEvaluateScore";
            lblEvaluateScore.Size = new Size(67, 20);
            lblEvaluateScore.TabIndex = 5;
            lblEvaluateScore.Text = "Điểm: —";
            // 
            // lblEvaluate
            // 
            lblEvaluate.AutoSize = true;
            lblEvaluate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEvaluate.Location = new Point(14, 12);
            lblEvaluate.Name = "lblEvaluate";
            lblEvaluate.Size = new Size(136, 20);
            lblEvaluate.TabIndex = 4;
            lblEvaluate.Text = "Sức khoẻ tài chính";
            // 
            // pnlBudgetArea
            // 
            pnlBudgetArea.Controls.Add(lblBudgetWarning);
            pnlBudgetArea.Controls.Add(lblBudgetRemaining);
            pnlBudgetArea.Controls.Add(lblBudgetAmount);
            pnlBudgetArea.Controls.Add(pgbBudget);
            pnlBudgetArea.Controls.Add(lblBudgetMonth);
            pnlBudgetArea.Controls.Add(lblBudgetTitle);
            pnlBudgetArea.Location = new Point(340, 0);
            pnlBudgetArea.Name = "pnlBudgetArea";
            pnlBudgetArea.Size = new Size(410, 260);
            pnlBudgetArea.TabIndex = 1;
            // 
            // lblBudgetWarning
            // 
            lblBudgetWarning.AutoSize = true;
            lblBudgetWarning.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBudgetWarning.ForeColor = Color.Red;
            lblBudgetWarning.Location = new Point(14, 134);
            lblBudgetWarning.Name = "lblBudgetWarning";
            lblBudgetWarning.Size = new Size(170, 20);
            lblBudgetWarning.TabIndex = 4;
            lblBudgetWarning.Text = "⚠ Đã vượt ngân sách!";
            lblBudgetWarning.Visible = false;
            // 
            // lblBudgetRemaining
            // 
            lblBudgetRemaining.AutoSize = true;
            lblBudgetRemaining.Font = new Font("Segoe UI", 8.5F);
            lblBudgetRemaining.Location = new Point(14, 112);
            lblBudgetRemaining.Name = "lblBudgetRemaining";
            lblBudgetRemaining.Size = new Size(77, 20);
            lblBudgetRemaining.TabIndex = 5;
            lblBudgetRemaining.Text = "Còn lại: —";
            // 
            // lblBudgetAmount
            // 
            lblBudgetAmount.AutoSize = true;
            lblBudgetAmount.Location = new Point(14, 88);
            lblBudgetAmount.Name = "lblBudgetAmount";
            lblBudgetAmount.Size = new Size(139, 20);
            lblBudgetAmount.TabIndex = 3;
            lblBudgetAmount.Text = "Chưa đặt ngân sách";
            // 
            // pgbBudget
            // 
            pgbBudget.Location = new Point(14, 68);
            pgbBudget.Name = "pgbBudget";
            pgbBudget.Size = new Size(240, 14);
            pgbBudget.TabIndex = 2;
            // 
            // lblBudgetMonth
            // 
            lblBudgetMonth.AutoSize = true;
            lblBudgetMonth.Location = new Point(14, 40);
            lblBudgetMonth.Name = "lblBudgetMonth";
            lblBudgetMonth.Size = new Size(108, 20);
            lblBudgetMonth.TabIndex = 1;
            lblBudgetMonth.Text = "Tháng 01/2025";
            // 
            // lblBudgetTitle
            // 
            lblBudgetTitle.AutoSize = true;
            lblBudgetTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblBudgetTitle.Location = new Point(14, 12);
            lblBudgetTitle.Name = "lblBudgetTitle";
            lblBudgetTitle.Size = new Size(198, 25);
            lblBudgetTitle.TabIndex = 0;
            lblBudgetTitle.Text = "Ngân sách tháng này";
            // 
            // pnlChartArea
            // 
            pnlChartArea.Controls.Add(picCategoryChart);
            pnlChartArea.Controls.Add(lblChartPeriod);
            pnlChartArea.Controls.Add(lblChartTitle);
            pnlChartArea.Dock = DockStyle.Left;
            pnlChartArea.Location = new Point(0, 0);
            pnlChartArea.Name = "pnlChartArea";
            pnlChartArea.Size = new Size(334, 260);
            pnlChartArea.TabIndex = 0;
            // 
            // picCategoryChart
            // 
            picCategoryChart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            picCategoryChart.Location = new Point(3, 59);
            picCategoryChart.Name = "picCategoryChart";
            picCategoryChart.Size = new Size(328, 197);
            picCategoryChart.TabIndex = 1;
            picCategoryChart.TabStop = false;
            // 
            // lblChartPeriod
            // 
            lblChartPeriod.AutoSize = true;
            lblChartPeriod.Font = new Font("Segoe UI", 8.5F);
            lblChartPeriod.Location = new Point(14, 36);
            lblChartPeriod.Name = "lblChartPeriod";
            lblChartPeriod.Size = new Size(77, 20);
            lblChartPeriod.TabIndex = 2;
            lblChartPeriod.Text = "Tháng này";
            // 
            // lblChartTitle
            // 
            lblChartTitle.AutoSize = true;
            lblChartTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblChartTitle.Location = new Point(14, 12);
            lblChartTitle.Name = "lblChartTitle";
            lblChartTitle.Size = new Size(217, 25);
            lblChartTitle.TabIndex = 0;
            lblChartTitle.Text = "Chi tiêu theo danh mục";
            // 
            // pnlRecentTransactions
            // 
            pnlRecentTransactions.Controls.Add(grdRecentTransactions);
            pnlRecentTransactions.Controls.Add(pnlRecentHeader);
            pnlRecentTransactions.Dock = DockStyle.Fill;
            pnlRecentTransactions.Location = new Point(0, 382);
            pnlRecentTransactions.Name = "pnlRecentTransactions";
            pnlRecentTransactions.Size = new Size(1020, 264);
            pnlRecentTransactions.TabIndex = 2;
            // 
            // grdRecentTransactions
            // 
            grdRecentTransactions.AllowUserToAddRows = false;
            grdRecentTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdRecentTransactions.Dock = DockStyle.Fill;
            grdRecentTransactions.Location = new Point(0, 52);
            grdRecentTransactions.Name = "grdRecentTransactions";
            grdRecentTransactions.ReadOnly = true;
            grdRecentTransactions.RowHeadersVisible = false;
            grdRecentTransactions.RowHeadersWidth = 51;
            grdRecentTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdRecentTransactions.Size = new Size(1020, 212);
            grdRecentTransactions.TabIndex = 1;
            // 
            // pnlRecentHeader
            // 
            pnlRecentHeader.Controls.Add(btnRefresh);
            pnlRecentHeader.Controls.Add(lblRecentTitle);
            pnlRecentHeader.Dock = DockStyle.Top;
            pnlRecentHeader.Location = new Point(0, 0);
            pnlRecentHeader.Name = "pnlRecentHeader";
            pnlRecentHeader.Size = new Size(1020, 52);
            pnlRecentHeader.TabIndex = 0;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.Location = new Point(620, 8);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(108, 32);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "↻ Làm mới";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // lblRecentTitle
            // 
            lblRecentTitle.AutoSize = true;
            lblRecentTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRecentTitle.Location = new Point(16, 12);
            lblRecentTitle.Name = "lblRecentTitle";
            lblRecentTitle.Size = new Size(171, 25);
            lblRecentTitle.TabIndex = 0;
            lblRecentTitle.Text = "Giao dịch gần đây";
            // 
            // DashboardControl
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlRecentTransactions);
            Controls.Add(pnlMiddleRow);
            Controls.Add(pnlKpiRow);
            Name = "DashboardControl";
            Size = new Size(1020, 646);
            pnlKpiRow.ResumeLayout(false);
            cardNetWorth.ResumeLayout(false);
            cardNetWorth.PerformLayout();
            cardBalance.ResumeLayout(false);
            cardBalance.PerformLayout();
            cardExpense.ResumeLayout(false);
            cardExpense.PerformLayout();
            cardIncome.ResumeLayout(false);
            cardIncome.PerformLayout();
            pnlMiddleRow.ResumeLayout(false);
            pnlEvaluate.ResumeLayout(false);
            pnlEvaluate.PerformLayout();
            pnlBudgetArea.ResumeLayout(false);
            pnlBudgetArea.PerformLayout();
            pnlChartArea.ResumeLayout(false);
            pnlChartArea.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picCategoryChart).EndInit();
            pnlRecentTransactions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grdRecentTransactions).EndInit();
            pnlRecentHeader.ResumeLayout(false);
            pnlRecentHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlKpiRow;
        private Panel cardIncome;
        private Label lblIncomeTitle;
        private Label lblIncomeAmount;
        private Panel cardNetWorth;
        private Label lblNetWorthAmount;
        private Label lblNetWorthTitle;
        private Label lblHealthBadge;
        private Label lblHealthLabel;
        private Panel cardBalance;
        private Label lblBalanceAmount;
        private Label lblBalanceTitle;
        private Panel cardExpense;
        private Label lblExpenseAmount;
        private Label lblExpenseTitle;
        private Panel pnlMiddleRow;
        private Panel pnlBudgetArea;
        private Label lblBudgetTitle;
        private Panel pnlChartArea;
        private Label lblChartTitle;
        private Label lblChartPeriod;
        private PictureBox picCategoryChart;
        private Label lblBudgetAmount;
        private Label lblBudgetRemaining;
        private ProgressBar pgbBudget;
        private Label lblBudgetMonth;
        private Label lblBudgetWarning;
        private Panel pnlRecentTransactions;
        private DataGridView grdRecentTransactions;
        private Panel pnlRecentHeader;
        private Button btnRefresh;
        private Label lblRecentTitle;
        private Label lblEvaluate;
        private Label lblEvaluateScore;
        private Label lblEvaluateTip;
        private Panel pnlEvaluate;
    }
}
