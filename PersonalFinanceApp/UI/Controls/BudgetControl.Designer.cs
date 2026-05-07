namespace PersonalFinanceApp.UI.Controls
{
    partial class BudgetControl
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            pnlFilterBar = new Panel();
            btnExport = new Button();
            btnAddBudget = new Button();
            btnView = new Button();
            cmbYear = new ComboBox();
            cmbMonth = new ComboBox();
            cmbPeriodType = new ComboBox();
            lblPeriodLabel = new Label();
            pnlSummaryCards = new Panel();
            tlpCards = new TableLayoutPanel();
            pnlCard1 = new Panel();
            lblCard1Icon = new Label();
            lblCard1Title = new Label();
            lblCard1Value = new Label();
            lblCard1Sub = new Label();
            pnlCard2 = new Panel();
            lblCard2Icon = new Label();
            lblCard2Title = new Label();
            lblCard2Value = new Label();
            lblCard2Sub = new Label();
            pnlCard3 = new Panel();
            lblCard3Icon = new Label();
            lblCard3Title = new Label();
            lblCard3Value = new Label();
            lblCard3Sub = new Label();
            pnlCard4 = new Panel();
            lblCard4Icon = new Label();
            lblCard4Title = new Label();
            lblCard4Value = new Label();
            lblCard4Sub = new Label();
            pnlCard5 = new Panel();
            lblCard5Icon = new Label();
            lblCard5Title = new Label();
            lblCard5Value = new Label();
            lblCard5Sub = new Label();
            pnlMiddle = new Panel();
            tlpMiddle = new TableLayoutPanel();
            grpCategoryOverview = new GroupBox();
            dgvCategory = new DataGridView();
            colCatName = new DataGridViewTextBoxColumn();
            colCatBudget = new DataGridViewTextBoxColumn();
            colCatSpent = new DataGridViewTextBoxColumn();
            colCatRemain = new DataGridViewTextBoxColumn();
            colCatProgress = new DataGridViewTextBoxColumn();
            grpPieChart = new GroupBox();
            pnlPie = new Panel();
            grpWarnings = new GroupBox();
            pnlAlertList = new Panel();
            btnViewAllAlerts = new Button();
            pnlBottom = new Panel();
            tlpBottom = new TableLayoutPanel();
            grpBudgetList = new GroupBox();
            _lblNoBudgetList = new Label();
            dgvBudgetList = new DataGridView();
            colBudCategory = new DataGridViewTextBoxColumn();
            colBudAmount = new DataGridViewTextBoxColumn();
            colBudTimeRange = new DataGridViewTextBoxColumn();
            colBudSpent = new DataGridViewTextBoxColumn();
            colBudRemain = new DataGridViewTextBoxColumn();
            colBudProgress = new DataGridViewTextBoxColumn();
            colBudStatus = new DataGridViewTextBoxColumn();
            colBudEdit = new DataGridViewButtonColumn();
            colBudDelete = new DataGridViewButtonColumn();
            pnlListTools = new Panel();
            cmbStatusFilter = new ComboBox();
            txtSearch = new TextBox();
            grpHistory = new GroupBox();
            pnlHistoryList = new Panel();
            btnViewAllHistory = new Button();
            pnlFilterBar.SuspendLayout();
            pnlSummaryCards.SuspendLayout();
            tlpCards.SuspendLayout();
            pnlCard1.SuspendLayout();
            pnlCard2.SuspendLayout();
            pnlCard3.SuspendLayout();
            pnlCard4.SuspendLayout();
            pnlCard5.SuspendLayout();
            pnlMiddle.SuspendLayout();
            tlpMiddle.SuspendLayout();
            grpCategoryOverview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategory).BeginInit();
            grpPieChart.SuspendLayout();
            grpWarnings.SuspendLayout();
            pnlBottom.SuspendLayout();
            tlpBottom.SuspendLayout();
            grpBudgetList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBudgetList).BeginInit();
            pnlListTools.SuspendLayout();
            grpHistory.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFilterBar
            // 
            pnlFilterBar.Controls.Add(btnExport);
            pnlFilterBar.Controls.Add(btnAddBudget);
            pnlFilterBar.Controls.Add(btnView);
            pnlFilterBar.Controls.Add(cmbYear);
            pnlFilterBar.Controls.Add(cmbMonth);
            pnlFilterBar.Controls.Add(cmbPeriodType);
            pnlFilterBar.Controls.Add(lblPeriodLabel);
            pnlFilterBar.Dock = DockStyle.Top;
            pnlFilterBar.Location = new Point(0, 0);
            pnlFilterBar.Name = "pnlFilterBar";
            pnlFilterBar.Padding = new Padding(16, 0, 16, 0);
            pnlFilterBar.Size = new Size(1060, 52);
            pnlFilterBar.TabIndex = 0;
            // 
            // btnExport
            // 
            btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExport.Location = new Point(924, 13);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(120, 32);
            btnExport.TabIndex = 6;
            btnExport.Text = "Xuất Excel";
            btnExport.UseVisualStyleBackColor = true;
            // 
            // btnAddBudget
            // 
            btnAddBudget.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddBudget.Location = new Point(776, 13);
            btnAddBudget.Name = "btnAddBudget";
            btnAddBudget.Size = new Size(140, 32);
            btnAddBudget.TabIndex = 5;
            btnAddBudget.Text = "＋ Thêm ngân sách";
            btnAddBudget.UseVisualStyleBackColor = true;
            // 
            // btnView
            // 
            btnView.Location = new Point(422, 13);
            btnView.Name = "btnView";
            btnView.Size = new Size(80, 32);
            btnView.TabIndex = 4;
            btnView.Text = "Xem";
            btnView.UseVisualStyleBackColor = true;
            // 
            // cmbYear
            // 
            cmbYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbYear.FormattingEnabled = true;
            cmbYear.Items.AddRange(new object[] { "2022", "2023", "2024", "2025", "2026", "2027", "2028" });
            cmbYear.Location = new Point(330, 14);
            cmbYear.Name = "cmbYear";
            cmbYear.Size = new Size(80, 29);
            cmbYear.TabIndex = 3;
            // 
            // cmbMonth
            // 
            cmbMonth.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMonth.FormattingEnabled = true;
            cmbMonth.Items.AddRange(new object[] { "Tháng 01", "Tháng 02", "Tháng 03", "Tháng 04", "Tháng 05", "Tháng 06", "Tháng 07", "Tháng 08", "Tháng 09", "Tháng 10", "Tháng 11", "Tháng 12" });
            cmbMonth.Location = new Point(210, 14);
            cmbMonth.Name = "cmbMonth";
            cmbMonth.Size = new Size(110, 29);
            cmbMonth.TabIndex = 2;
            // 
            // cmbPeriodType
            // 
            cmbPeriodType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPeriodType.FormattingEnabled = true;
            cmbPeriodType.Items.AddRange(new object[] { "Tháng", "Năm" });
            cmbPeriodType.Location = new Point(100, 14);
            cmbPeriodType.Name = "cmbPeriodType";
            cmbPeriodType.Size = new Size(100, 29);
            cmbPeriodType.TabIndex = 1;
            // 
            // lblPeriodLabel
            // 
            lblPeriodLabel.AutoSize = true;
            lblPeriodLabel.Font = new Font("Segoe UI", 9.5F);
            lblPeriodLabel.Location = new Point(16, 18);
            lblPeriodLabel.Name = "lblPeriodLabel";
            lblPeriodLabel.Size = new Size(78, 21);
            lblPeriodLabel.TabIndex = 0;
            lblPeriodLabel.Text = "Thời gian:";
            // 
            // pnlSummaryCards
            // 
            pnlSummaryCards.Controls.Add(tlpCards);
            pnlSummaryCards.Dock = DockStyle.Top;
            pnlSummaryCards.Location = new Point(0, 52);
            pnlSummaryCards.Name = "pnlSummaryCards";
            pnlSummaryCards.Padding = new Padding(8);
            pnlSummaryCards.Size = new Size(1060, 136);
            pnlSummaryCards.TabIndex = 1;
            // 
            // tlpCards
            // 
            tlpCards.ColumnCount = 5;
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpCards.Controls.Add(pnlCard1, 0, 0);
            tlpCards.Controls.Add(pnlCard2, 1, 0);
            tlpCards.Controls.Add(pnlCard3, 2, 0);
            tlpCards.Controls.Add(pnlCard4, 3, 0);
            tlpCards.Controls.Add(pnlCard5, 4, 0);
            tlpCards.Dock = DockStyle.Fill;
            tlpCards.Location = new Point(8, 8);
            tlpCards.Margin = new Padding(0);
            tlpCards.Name = "tlpCards";
            tlpCards.RowCount = 1;
            tlpCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCards.Size = new Size(1044, 120);
            tlpCards.TabIndex = 0;
            // 
            // pnlCard1
            // 
            pnlCard1.Controls.Add(lblCard1Icon);
            pnlCard1.Controls.Add(lblCard1Title);
            pnlCard1.Controls.Add(lblCard1Value);
            pnlCard1.Controls.Add(lblCard1Sub);
            pnlCard1.Dock = DockStyle.Fill;
            pnlCard1.Location = new Point(4, 4);
            pnlCard1.Margin = new Padding(4);
            pnlCard1.Name = "pnlCard1";
            pnlCard1.Size = new Size(200, 112);
            pnlCard1.TabIndex = 0;
            // 
            // lblCard1Icon
            // 
            lblCard1Icon.AutoSize = true;
            lblCard1Icon.Font = new Font("Segoe UI", 18F);
            lblCard1Icon.Location = new Point(0, 0);
            lblCard1Icon.Name = "lblCard1Icon";
            lblCard1Icon.Size = new Size(59, 41);
            lblCard1Icon.TabIndex = 0;
            lblCard1Icon.Text = "💰";
            // 
            // lblCard1Title
            // 
            lblCard1Title.AutoSize = true;
            lblCard1Title.Font = new Font("Segoe UI", 8.5F);
            lblCard1Title.Location = new Point(65, 6);
            lblCard1Title.Name = "lblCard1Title";
            lblCard1Title.Size = new Size(113, 20);
            lblCard1Title.TabIndex = 1;
            lblCard1Title.Text = "Tổng ngân sách";
            // 
            // lblCard1Value
            // 
            lblCard1Value.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblCard1Value.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblCard1Value.Location = new Point(10, 41);
            lblCard1Value.Name = "lblCard1Value";
            lblCard1Value.Size = new Size(173, 28);
            lblCard1Value.TabIndex = 2;
            lblCard1Value.Text = "0 ₫";
            lblCard1Value.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCard1Sub
            // 
            lblCard1Sub.AutoSize = true;
            lblCard1Sub.Font = new Font("Segoe UI", 8F);
            lblCard1Sub.Location = new Point(10, 82);
            lblCard1Sub.Name = "lblCard1Sub";
            lblCard1Sub.Size = new Size(23, 19);
            lblCard1Sub.TabIndex = 3;
            lblCard1Sub.Text = "—";
            // 
            // pnlCard2
            // 
            pnlCard2.Controls.Add(lblCard2Icon);
            pnlCard2.Controls.Add(lblCard2Title);
            pnlCard2.Controls.Add(lblCard2Value);
            pnlCard2.Controls.Add(lblCard2Sub);
            pnlCard2.Dock = DockStyle.Fill;
            pnlCard2.Location = new Point(212, 4);
            pnlCard2.Margin = new Padding(4);
            pnlCard2.Name = "pnlCard2";
            pnlCard2.Size = new Size(200, 112);
            pnlCard2.TabIndex = 1;
            // 
            // lblCard2Icon
            // 
            lblCard2Icon.AutoSize = true;
            lblCard2Icon.Font = new Font("Segoe UI", 18F);
            lblCard2Icon.Location = new Point(0, 0);
            lblCard2Icon.Name = "lblCard2Icon";
            lblCard2Icon.Size = new Size(59, 41);
            lblCard2Icon.TabIndex = 4;
            lblCard2Icon.Text = "💸";
            // 
            // lblCard2Title
            // 
            lblCard2Title.AutoSize = true;
            lblCard2Title.Font = new Font("Segoe UI", 8.5F);
            lblCard2Title.Location = new Point(65, 6);
            lblCard2Title.Name = "lblCard2Title";
            lblCard2Title.Size = new Size(95, 20);
            lblCard2Title.TabIndex = 5;
            lblCard2Title.Text = "Tổng chi tiêu";
            // 
            // lblCard2Value
            // 
            lblCard2Value.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblCard2Value.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblCard2Value.Location = new Point(10, 41);
            lblCard2Value.Name = "lblCard2Value";
            lblCard2Value.Size = new Size(173, 28);
            lblCard2Value.TabIndex = 6;
            lblCard2Value.Text = "0 ₫";
            lblCard2Value.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCard2Sub
            // 
            lblCard2Sub.AutoSize = true;
            lblCard2Sub.Font = new Font("Segoe UI", 8F);
            lblCard2Sub.Location = new Point(10, 82);
            lblCard2Sub.Name = "lblCard2Sub";
            lblCard2Sub.Size = new Size(23, 19);
            lblCard2Sub.TabIndex = 7;
            lblCard2Sub.Text = "—";
            // 
            // pnlCard3
            // 
            pnlCard3.Controls.Add(lblCard3Icon);
            pnlCard3.Controls.Add(lblCard3Title);
            pnlCard3.Controls.Add(lblCard3Value);
            pnlCard3.Controls.Add(lblCard3Sub);
            pnlCard3.Dock = DockStyle.Fill;
            pnlCard3.Location = new Point(420, 4);
            pnlCard3.Margin = new Padding(4);
            pnlCard3.Name = "pnlCard3";
            pnlCard3.Size = new Size(200, 112);
            pnlCard3.TabIndex = 2;
            // 
            // lblCard3Icon
            // 
            lblCard3Icon.AutoSize = true;
            lblCard3Icon.Font = new Font("Segoe UI", 18F);
            lblCard3Icon.Location = new Point(3, 0);
            lblCard3Icon.Name = "lblCard3Icon";
            lblCard3Icon.Size = new Size(59, 41);
            lblCard3Icon.TabIndex = 8;
            lblCard3Icon.Text = "✅";
            // 
            // lblCard3Title
            // 
            lblCard3Title.AutoSize = true;
            lblCard3Title.Font = new Font("Segoe UI", 8.5F);
            lblCard3Title.Location = new Point(68, 6);
            lblCard3Title.Name = "lblCard3Title";
            lblCard3Title.Size = new Size(55, 20);
            lblCard3Title.TabIndex = 9;
            lblCard3Title.Text = "Còn lại";
            // 
            // lblCard3Value
            // 
            lblCard3Value.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblCard3Value.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblCard3Value.Location = new Point(10, 41);
            lblCard3Value.Name = "lblCard3Value";
            lblCard3Value.Size = new Size(173, 28);
            lblCard3Value.TabIndex = 10;
            lblCard3Value.Text = "0 ₫";
            lblCard3Value.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCard3Sub
            // 
            lblCard3Sub.AutoSize = true;
            lblCard3Sub.Font = new Font("Segoe UI", 8F);
            lblCard3Sub.Location = new Point(10, 82);
            lblCard3Sub.Name = "lblCard3Sub";
            lblCard3Sub.Size = new Size(23, 19);
            lblCard3Sub.TabIndex = 11;
            lblCard3Sub.Text = "—";
            // 
            // pnlCard4
            // 
            pnlCard4.Controls.Add(lblCard4Icon);
            pnlCard4.Controls.Add(lblCard4Title);
            pnlCard4.Controls.Add(lblCard4Value);
            pnlCard4.Controls.Add(lblCard4Sub);
            pnlCard4.Dock = DockStyle.Fill;
            pnlCard4.Location = new Point(628, 4);
            pnlCard4.Margin = new Padding(4);
            pnlCard4.Name = "pnlCard4";
            pnlCard4.Size = new Size(200, 112);
            pnlCard4.TabIndex = 3;
            // 
            // lblCard4Icon
            // 
            lblCard4Icon.AutoSize = true;
            lblCard4Icon.Font = new Font("Segoe UI", 18F);
            lblCard4Icon.Location = new Point(0, 0);
            lblCard4Icon.Name = "lblCard4Icon";
            lblCard4Icon.Size = new Size(59, 41);
            lblCard4Icon.TabIndex = 12;
            lblCard4Icon.Text = "⚠️";
            // 
            // lblCard4Title
            // 
            lblCard4Title.AutoSize = true;
            lblCard4Title.Font = new Font("Segoe UI", 8.5F);
            lblCard4Title.Location = new Point(65, 6);
            lblCard4Title.Name = "lblCard4Title";
            lblCard4Title.Size = new Size(111, 20);
            lblCard4Title.TabIndex = 13;
            lblCard4Title.Text = "Vượt ngân sách";
            // 
            // lblCard4Value
            // 
            lblCard4Value.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblCard4Value.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblCard4Value.Location = new Point(10, 41);
            lblCard4Value.Name = "lblCard4Value";
            lblCard4Value.Size = new Size(173, 28);
            lblCard4Value.TabIndex = 14;
            lblCard4Value.Text = "0 ₫";
            lblCard4Value.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCard4Sub
            // 
            lblCard4Sub.AutoSize = true;
            lblCard4Sub.Font = new Font("Segoe UI", 8F);
            lblCard4Sub.Location = new Point(10, 82);
            lblCard4Sub.Name = "lblCard4Sub";
            lblCard4Sub.Size = new Size(23, 19);
            lblCard4Sub.TabIndex = 15;
            lblCard4Sub.Text = "—";
            // 
            // pnlCard5
            // 
            pnlCard5.Controls.Add(lblCard5Icon);
            pnlCard5.Controls.Add(lblCard5Title);
            pnlCard5.Controls.Add(lblCard5Value);
            pnlCard5.Controls.Add(lblCard5Sub);
            pnlCard5.Dock = DockStyle.Fill;
            pnlCard5.Location = new Point(836, 4);
            pnlCard5.Margin = new Padding(4);
            pnlCard5.Name = "pnlCard5";
            pnlCard5.Size = new Size(204, 112);
            pnlCard5.TabIndex = 4;
            // 
            // lblCard5Icon
            // 
            lblCard5Icon.AutoSize = true;
            lblCard5Icon.Font = new Font("Segoe UI", 18F);
            lblCard5Icon.Location = new Point(0, 0);
            lblCard5Icon.Name = "lblCard5Icon";
            lblCard5Icon.Size = new Size(59, 41);
            lblCard5Icon.TabIndex = 16;
            lblCard5Icon.Text = "📊";
            // 
            // lblCard5Title
            // 
            lblCard5Title.AutoSize = true;
            lblCard5Title.Font = new Font("Segoe UI", 8.5F);
            lblCard5Title.Location = new Point(60, 6);
            lblCard5Title.Name = "lblCard5Title";
            lblCard5Title.Size = new Size(141, 20);
            lblCard5Title.TabIndex = 17;
            lblCard5Title.Text = "Danh mục cảnh báo";
            // 
            // lblCard5Value
            // 
            lblCard5Value.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblCard5Value.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblCard5Value.Location = new Point(10, 41);
            lblCard5Value.Name = "lblCard5Value";
            lblCard5Value.Size = new Size(176, 28);
            lblCard5Value.TabIndex = 18;
            lblCard5Value.Text = "0";
            lblCard5Value.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCard5Sub
            // 
            lblCard5Sub.AutoSize = true;
            lblCard5Sub.Font = new Font("Segoe UI", 8F);
            lblCard5Sub.Location = new Point(10, 82);
            lblCard5Sub.Name = "lblCard5Sub";
            lblCard5Sub.Size = new Size(70, 19);
            lblCard5Sub.TabIndex = 19;
            lblCard5Sub.Text = "danh mục";
            // 
            // pnlMiddle
            // 
            pnlMiddle.Controls.Add(tlpMiddle);
            pnlMiddle.Dock = DockStyle.Top;
            pnlMiddle.Location = new Point(0, 188);
            pnlMiddle.Name = "pnlMiddle";
            pnlMiddle.Padding = new Padding(8, 0, 8, 8);
            pnlMiddle.Size = new Size(1060, 277);
            pnlMiddle.TabIndex = 2;
            // 
            // tlpMiddle
            // 
            tlpMiddle.ColumnCount = 3;
            tlpMiddle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tlpMiddle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlpMiddle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpMiddle.Controls.Add(grpCategoryOverview, 0, 0);
            tlpMiddle.Controls.Add(grpPieChart, 1, 0);
            tlpMiddle.Controls.Add(grpWarnings, 2, 0);
            tlpMiddle.Dock = DockStyle.Fill;
            tlpMiddle.Location = new Point(8, 0);
            tlpMiddle.Margin = new Padding(0);
            tlpMiddle.Name = "tlpMiddle";
            tlpMiddle.RowCount = 1;
            tlpMiddle.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMiddle.Size = new Size(1044, 269);
            tlpMiddle.TabIndex = 0;
            // 
            // grpCategoryOverview
            // 
            grpCategoryOverview.Controls.Add(dgvCategory);
            grpCategoryOverview.Dock = DockStyle.Fill;
            grpCategoryOverview.Location = new Point(0, 0);
            grpCategoryOverview.Margin = new Padding(0, 0, 4, 0);
            grpCategoryOverview.Name = "grpCategoryOverview";
            grpCategoryOverview.Padding = new Padding(6, 4, 6, 6);
            grpCategoryOverview.Size = new Size(392, 269);
            grpCategoryOverview.TabIndex = 0;
            grpCategoryOverview.TabStop = false;
            grpCategoryOverview.Text = "Tổng quan theo danh mục";
            // 
            // dgvCategory
            // 
            dgvCategory.AllowUserToAddRows = false;
            dgvCategory.AllowUserToDeleteRows = false;
            dgvCategory.AllowUserToResizeRows = false;
            dgvCategory.ColumnHeadersHeight = 32;
            dgvCategory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCategory.Columns.AddRange(new DataGridViewColumn[] { colCatName, colCatBudget, colCatSpent, colCatRemain, colCatProgress });
            dgvCategory.Dock = DockStyle.Fill;
            dgvCategory.Location = new Point(6, 26);
            dgvCategory.Name = "dgvCategory";
            dgvCategory.ReadOnly = true;
            dgvCategory.RowHeadersVisible = false;
            dgvCategory.RowHeadersWidth = 51;
            dgvCategory.RowTemplate.Height = 28;
            dgvCategory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategory.Size = new Size(380, 237);
            dgvCategory.TabIndex = 0;
            // 
            // colCatName
            // 
            colCatName.HeaderText = "Danh mục";
            colCatName.MinimumWidth = 6;
            colCatName.Name = "colCatName";
            colCatName.ReadOnly = true;
            colCatName.SortMode = DataGridViewColumnSortMode.NotSortable;
            colCatName.Width = 130;
            // 
            // colCatBudget
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
            colCatBudget.DefaultCellStyle = dataGridViewCellStyle1;
            colCatBudget.HeaderText = "Ngân sách";
            colCatBudget.MinimumWidth = 6;
            colCatBudget.Name = "colCatBudget";
            colCatBudget.ReadOnly = true;
            colCatBudget.SortMode = DataGridViewColumnSortMode.NotSortable;
            colCatBudget.Width = 110;
            // 
            // colCatSpent
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            colCatSpent.DefaultCellStyle = dataGridViewCellStyle2;
            colCatSpent.HeaderText = "Đã chi";
            colCatSpent.MinimumWidth = 6;
            colCatSpent.Name = "colCatSpent";
            colCatSpent.ReadOnly = true;
            colCatSpent.SortMode = DataGridViewColumnSortMode.NotSortable;
            colCatSpent.Width = 110;
            // 
            // colCatRemain
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            colCatRemain.DefaultCellStyle = dataGridViewCellStyle3;
            colCatRemain.HeaderText = "Còn lại";
            colCatRemain.MinimumWidth = 6;
            colCatRemain.Name = "colCatRemain";
            colCatRemain.ReadOnly = true;
            colCatRemain.SortMode = DataGridViewColumnSortMode.NotSortable;
            colCatRemain.Width = 110;
            // 
            // colCatProgress
            // 
            colCatProgress.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colCatProgress.HeaderText = "Tiến độ";
            colCatProgress.MinimumWidth = 6;
            colCatProgress.Name = "colCatProgress";
            colCatProgress.ReadOnly = true;
            colCatProgress.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // grpPieChart
            // 
            grpPieChart.Controls.Add(pnlPie);
            grpPieChart.Dock = DockStyle.Fill;
            grpPieChart.Location = new Point(400, 0);
            grpPieChart.Margin = new Padding(4, 0, 4, 0);
            grpPieChart.Name = "grpPieChart";
            grpPieChart.Padding = new Padding(6, 4, 6, 6);
            grpPieChart.Size = new Size(284, 269);
            grpPieChart.TabIndex = 1;
            grpPieChart.TabStop = false;
            grpPieChart.Text = "Phân phối ngân sách";
            // 
            // pnlPie
            // 
            pnlPie.Dock = DockStyle.Fill;
            pnlPie.Location = new Point(6, 26);
            pnlPie.Name = "pnlPie";
            pnlPie.Size = new Size(272, 237);
            pnlPie.TabIndex = 0;
            // 
            // grpWarnings
            // 
            grpWarnings.Controls.Add(pnlAlertList);
            grpWarnings.Controls.Add(btnViewAllAlerts);
            grpWarnings.Dock = DockStyle.Fill;
            grpWarnings.Location = new Point(692, 0);
            grpWarnings.Margin = new Padding(4, 0, 0, 0);
            grpWarnings.Name = "grpWarnings";
            grpWarnings.Padding = new Padding(6, 4, 6, 6);
            grpWarnings.Size = new Size(352, 269);
            grpWarnings.TabIndex = 2;
            grpWarnings.TabStop = false;
            grpWarnings.Text = "Cảnh báo ngân sách";
            // 
            // pnlAlertList
            // 
            pnlAlertList.AutoScroll = true;
            pnlAlertList.Dock = DockStyle.Fill;
            pnlAlertList.Location = new Point(6, 26);
            pnlAlertList.Name = "pnlAlertList";
            pnlAlertList.Size = new Size(340, 207);
            pnlAlertList.TabIndex = 0;
            // 
            // btnViewAllAlerts
            // 
            btnViewAllAlerts.Dock = DockStyle.Bottom;
            btnViewAllAlerts.Location = new Point(6, 233);
            btnViewAllAlerts.Name = "btnViewAllAlerts";
            btnViewAllAlerts.Size = new Size(340, 30);
            btnViewAllAlerts.TabIndex = 1;
            btnViewAllAlerts.Text = "Xem tất cả cảnh báo";
            btnViewAllAlerts.UseVisualStyleBackColor = true;
            // 
            // pnlBottom
            // 
            pnlBottom.Controls.Add(tlpBottom);
            pnlBottom.Dock = DockStyle.Fill;
            pnlBottom.Location = new Point(0, 465);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Padding = new Padding(8, 0, 8, 8);
            pnlBottom.Size = new Size(1060, 235);
            pnlBottom.TabIndex = 3;
            // 
            // tlpBottom
            // 
            tlpBottom.ColumnCount = 2;
            tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65.90038F));
            tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34.099617F));
            tlpBottom.Controls.Add(grpBudgetList, 0, 0);
            tlpBottom.Controls.Add(grpHistory, 1, 0);
            tlpBottom.Dock = DockStyle.Fill;
            tlpBottom.Location = new Point(8, 0);
            tlpBottom.Margin = new Padding(0);
            tlpBottom.Name = "tlpBottom";
            tlpBottom.RowCount = 1;
            tlpBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBottom.Size = new Size(1044, 227);
            tlpBottom.TabIndex = 0;
            // 
            // grpBudgetList
            // 
            grpBudgetList.Controls.Add(dgvBudgetList);
            grpBudgetList.Controls.Add(pnlListTools);
            grpBudgetList.Controls.Add(_lblNoBudgetList);
            grpBudgetList.Dock = DockStyle.Fill;
            grpBudgetList.Location = new Point(0, 0);
            grpBudgetList.Margin = new Padding(0, 0, 4, 0);
            grpBudgetList.Name = "grpBudgetList";
            grpBudgetList.Padding = new Padding(6, 4, 6, 6);
            grpBudgetList.Size = new Size(684, 227);
            grpBudgetList.TabIndex = 0;
            grpBudgetList.TabStop = false;
            grpBudgetList.Text = "Danh sách ngân sách";
            //
            // _lblNoBudgetList
            //
            _lblNoBudgetList.Dock = DockStyle.Fill;
            _lblNoBudgetList.Font = new Font("Segoe UI", 9.5F);
            _lblNoBudgetList.Name = "_lblNoBudgetList";
            _lblNoBudgetList.TabIndex = 3;
            _lblNoBudgetList.Text = "Chưa đặt ngân sách cho kỳ này.\nNhấn \"＋ Thêm ngân sách\" để bắt đầu.";
            _lblNoBudgetList.TextAlign = ContentAlignment.MiddleCenter;
            _lblNoBudgetList.Visible = false;
            //
            // dgvBudgetList
            // 
            dgvBudgetList.AllowUserToAddRows = false;
            dgvBudgetList.AllowUserToDeleteRows = false;
            dgvBudgetList.AllowUserToResizeRows = false;
            dgvBudgetList.ColumnHeadersHeight = 32;
            dgvBudgetList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvBudgetList.Columns.AddRange(new DataGridViewColumn[] { colBudCategory, colBudAmount, colBudTimeRange, colBudSpent, colBudRemain, colBudProgress, colBudStatus, colBudEdit, colBudDelete });
            dgvBudgetList.Dock = DockStyle.Fill;
            dgvBudgetList.Location = new Point(6, 66);
            dgvBudgetList.Name = "dgvBudgetList";
            dgvBudgetList.RowHeadersVisible = false;
            dgvBudgetList.RowHeadersWidth = 51;
            dgvBudgetList.RowTemplate.Height = 30;
            dgvBudgetList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBudgetList.Size = new Size(672, 155);
            dgvBudgetList.TabIndex = 1;
            // 
            // colBudCategory
            // 
            colBudCategory.HeaderText = "Danh mục";
            colBudCategory.MinimumWidth = 6;
            colBudCategory.Name = "colBudCategory";
            colBudCategory.ReadOnly = true;
            colBudCategory.SortMode = DataGridViewColumnSortMode.NotSortable;
            colBudCategory.Width = 130;
            // 
            // colBudAmount
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            colBudAmount.DefaultCellStyle = dataGridViewCellStyle4;
            colBudAmount.HeaderText = "Ngân sách";
            colBudAmount.MinimumWidth = 6;
            colBudAmount.Name = "colBudAmount";
            colBudAmount.ReadOnly = true;
            colBudAmount.SortMode = DataGridViewColumnSortMode.NotSortable;
            colBudAmount.Width = 110;
            // 
            // colBudTimeRange
            // 
            colBudTimeRange.HeaderText = "Thời gian";
            colBudTimeRange.MinimumWidth = 6;
            colBudTimeRange.Name = "colBudTimeRange";
            colBudTimeRange.ReadOnly = true;
            colBudTimeRange.SortMode = DataGridViewColumnSortMode.NotSortable;
            colBudTimeRange.Width = 140;
            // 
            // colBudSpent
            // 
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleRight;
            colBudSpent.DefaultCellStyle = dataGridViewCellStyle5;
            colBudSpent.HeaderText = "Đã chi";
            colBudSpent.MinimumWidth = 6;
            colBudSpent.Name = "colBudSpent";
            colBudSpent.ReadOnly = true;
            colBudSpent.SortMode = DataGridViewColumnSortMode.NotSortable;
            colBudSpent.Width = 110;
            // 
            // colBudRemain
            // 
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleRight;
            colBudRemain.DefaultCellStyle = dataGridViewCellStyle6;
            colBudRemain.HeaderText = "Còn lại";
            colBudRemain.MinimumWidth = 6;
            colBudRemain.Name = "colBudRemain";
            colBudRemain.ReadOnly = true;
            colBudRemain.SortMode = DataGridViewColumnSortMode.NotSortable;
            colBudRemain.Width = 110;
            // 
            // colBudProgress
            // 
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colBudProgress.DefaultCellStyle = dataGridViewCellStyle7;
            colBudProgress.HeaderText = "Tiến độ";
            colBudProgress.MinimumWidth = 6;
            colBudProgress.Name = "colBudProgress";
            colBudProgress.ReadOnly = true;
            colBudProgress.SortMode = DataGridViewColumnSortMode.NotSortable;
            colBudProgress.Width = 90;
            // 
            // colBudStatus
            // 
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colBudStatus.DefaultCellStyle = dataGridViewCellStyle8;
            colBudStatus.HeaderText = "Trạng thái";
            colBudStatus.MinimumWidth = 6;
            colBudStatus.Name = "colBudStatus";
            colBudStatus.ReadOnly = true;
            colBudStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            colBudStatus.Width = 110;
            // 
            // colBudEdit
            // 
            colBudEdit.HeaderText = "Sửa";
            colBudEdit.MinimumWidth = 6;
            colBudEdit.Name = "colBudEdit";
            colBudEdit.Text = "Sửa";
            colBudEdit.UseColumnTextForButtonValue = true;
            colBudEdit.Width = 52;
            // 
            // colBudDelete
            // 
            colBudDelete.HeaderText = "Xóa";
            colBudDelete.MinimumWidth = 6;
            colBudDelete.Name = "colBudDelete";
            colBudDelete.Text = "Xóa";
            colBudDelete.UseColumnTextForButtonValue = true;
            colBudDelete.Width = 52;
            // 
            // pnlListTools
            // 
            pnlListTools.Controls.Add(cmbStatusFilter);
            pnlListTools.Controls.Add(txtSearch);
            pnlListTools.Dock = DockStyle.Top;
            pnlListTools.Location = new Point(6, 26);
            pnlListTools.Name = "pnlListTools";
            pnlListTools.Size = new Size(672, 40);
            pnlListTools.TabIndex = 0;
            // 
            // cmbStatusFilter
            // 
            cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatusFilter.FormattingEnabled = true;
            cmbStatusFilter.Items.AddRange(new object[] { "Tất cả", "Bình thường", "Cảnh báo", "Vượt ngân sách" });
            cmbStatusFilter.Location = new Point(170, 6);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(150, 29);
            cmbStatusFilter.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(0, 6);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Tìm kiếm...";
            txtSearch.Size = new Size(160, 29);
            txtSearch.TabIndex = 0;
            // 
            // grpHistory
            // 
            grpHistory.Controls.Add(pnlHistoryList);
            grpHistory.Controls.Add(btnViewAllHistory);
            grpHistory.Dock = DockStyle.Fill;
            grpHistory.Location = new Point(692, 0);
            grpHistory.Margin = new Padding(4, 0, 0, 0);
            grpHistory.Name = "grpHistory";
            grpHistory.Padding = new Padding(6, 4, 6, 6);
            grpHistory.Size = new Size(352, 227);
            grpHistory.TabIndex = 1;
            grpHistory.TabStop = false;
            grpHistory.Text = "Lịch sử thay đổi ngân sách";
            // 
            // pnlHistoryList
            // 
            pnlHistoryList.AutoScroll = true;
            pnlHistoryList.Dock = DockStyle.Fill;
            pnlHistoryList.Location = new Point(6, 26);
            pnlHistoryList.Name = "pnlHistoryList";
            pnlHistoryList.Size = new Size(340, 165);
            pnlHistoryList.TabIndex = 0;
            // 
            // btnViewAllHistory
            // 
            btnViewAllHistory.Dock = DockStyle.Bottom;
            btnViewAllHistory.Location = new Point(6, 191);
            btnViewAllHistory.Name = "btnViewAllHistory";
            btnViewAllHistory.Size = new Size(340, 30);
            btnViewAllHistory.TabIndex = 1;
            btnViewAllHistory.Text = "Xem tất cả lịch sử";
            btnViewAllHistory.UseVisualStyleBackColor = true;
            // 
            // BudgetControl
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(pnlBottom);
            Controls.Add(pnlMiddle);
            Controls.Add(pnlSummaryCards);
            Controls.Add(pnlFilterBar);
            Font = new Font("Segoe UI", 9.5F);
            Name = "BudgetControl";
            Size = new Size(1060, 700);
            pnlFilterBar.ResumeLayout(false);
            pnlFilterBar.PerformLayout();
            pnlSummaryCards.ResumeLayout(false);
            tlpCards.ResumeLayout(false);
            pnlCard1.ResumeLayout(false);
            pnlCard1.PerformLayout();
            pnlCard2.ResumeLayout(false);
            pnlCard2.PerformLayout();
            pnlCard3.ResumeLayout(false);
            pnlCard3.PerformLayout();
            pnlCard4.ResumeLayout(false);
            pnlCard4.PerformLayout();
            pnlCard5.ResumeLayout(false);
            pnlCard5.PerformLayout();
            pnlMiddle.ResumeLayout(false);
            tlpMiddle.ResumeLayout(false);
            grpCategoryOverview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCategory).EndInit();
            grpPieChart.ResumeLayout(false);
            grpWarnings.ResumeLayout(false);
            pnlBottom.ResumeLayout(false);
            tlpBottom.ResumeLayout(false);
            grpBudgetList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBudgetList).EndInit();
            pnlListTools.ResumeLayout(false);
            pnlListTools.PerformLayout();
            grpHistory.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        // ── Filter bar ─────────────────────────────────────────────────
        private Panel    pnlFilterBar;
        private Label    lblPeriodLabel;
        private ComboBox cmbPeriodType;
        private ComboBox cmbMonth;
        private ComboBox cmbYear;
        private Button   btnView;
        private Button   btnAddBudget;
        private Button   btnExport;
        // ── Summary cards ──────────────────────────────────────────────
        private Panel            pnlSummaryCards;
        private TableLayoutPanel tlpCards;
        private Panel pnlCard1;
        private Label lblCard1Icon, lblCard1Title, lblCard1Value, lblCard1Sub;
        private Panel pnlCard2;
        private Label lblCard2Icon, lblCard2Title, lblCard2Value, lblCard2Sub;
        private Panel pnlCard3;
        private Label lblCard3Icon, lblCard3Title, lblCard3Value, lblCard3Sub;
        private Panel pnlCard4;
        private Label lblCard4Icon, lblCard4Title, lblCard4Value, lblCard4Sub;
        private Panel pnlCard5;
        private Label lblCard5Icon, lblCard5Title, lblCard5Value, lblCard5Sub;
        // ── Middle section ─────────────────────────────────────────────
        private Panel            pnlMiddle;
        private TableLayoutPanel tlpMiddle;
        private GroupBox         grpCategoryOverview;
        private DataGridView     dgvCategory;
        private DataGridViewTextBoxColumn colCatName;
        private DataGridViewTextBoxColumn colCatBudget;
        private DataGridViewTextBoxColumn colCatSpent;
        private DataGridViewTextBoxColumn colCatRemain;
        private DataGridViewTextBoxColumn colCatProgress;
        private GroupBox grpPieChart;
        private Panel    pnlPie;
        private GroupBox grpWarnings;
        private Panel    pnlAlertList;
        private Button   btnViewAllAlerts;
        // ── Bottom section ─────────────────────────────────────────────
        private Panel            pnlBottom;
        private TableLayoutPanel tlpBottom;
        private GroupBox         grpBudgetList;
        private Panel            pnlListTools;
        private Label            _lblNoBudgetList;
        private TextBox          txtSearch;
        private ComboBox         cmbStatusFilter;
        private DataGridView     dgvBudgetList;
        private DataGridViewTextBoxColumn  colBudCategory;
        private DataGridViewTextBoxColumn  colBudTimeRange;
        private DataGridViewTextBoxColumn  colBudAmount;
        private DataGridViewTextBoxColumn  colBudSpent;
        private DataGridViewTextBoxColumn  colBudRemain;
        private DataGridViewTextBoxColumn  colBudProgress;
        private DataGridViewTextBoxColumn  colBudStatus;
        private DataGridViewButtonColumn   colBudEdit;
        private DataGridViewButtonColumn   colBudDelete;
        private GroupBox grpHistory;
        private Panel    pnlHistoryList;
        private Button   btnViewAllHistory;
    }
}
