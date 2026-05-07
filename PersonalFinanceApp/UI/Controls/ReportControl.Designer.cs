namespace PersonalFinanceApp.UI.Controls
{
    partial class ReportControl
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
            pnlTopFilter = new Panel();
            flpFilter = new FlowLayoutPanel();
            lblPeriodType = new Label();
            cmbPeriodType = new ComboBox();
            cmbMonth = new ComboBox();
            cmbYear = new ComboBox();
            pnlDateRange = new Panel();
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            btnGenerate = new Button();
            btnExport = new Button();
            pnlSummary = new Panel();
            cardSaving = new Panel();
            cardBalance = new Panel();
            cardExpense = new Panel();
            cardIncome = new Panel();
            lblIncomeTxt = new Label();
            lblIncomeAmt = new Label();
            lblExpenseTxt = new Label();
            lblExpenseAmt = new Label();
            lblBalanceTxt = new Label();
            lblBalanceAmt = new Label();
            lblSavingTxt = new Label();
            lblSavingAmt = new Label();
            tabMain = new TabControl();
            tabOverview = new TabPage();
            pnlOverviewContent = new Panel();
            pnlTopCats = new Panel();
            grdTopCategories = new DataGridView();
            lblTopCatsTitle = new Label();
            pnlQuickStats = new Panel();
            lblStatAvgExpense = new Label();
            lblStatTopCat = new Label();
            lblStatTxCount = new Label();
            tabDetailedReport = new TabPage();
            grdDetailedReport = new DataGridView();
            tabCharts = new TabPage();
            pnlChartArea = new Panel();
            tabSubCharts = new TabControl();
            tabPie = new TabPage();
            picPie = new PictureBox();
            tabColumn = new TabPage();
            picColumn = new PictureBox();
            tabLine = new TabPage();
            picLine = new PictureBox();
            tabNetWorth = new TabPage();
            picNetWorth = new PictureBox();
            tabAnalytics = new TabPage();
            pnlAnalyticsBody = new Panel();
            pnlAnalyticsForecastRow = new Panel();
            lblAnalyticsForecastNote = new Label();
            lblAnalyticsForecastCompare = new Label();
            lblAnalyticsForecastCI = new Label();
            lblAnalyticsForecastAmount = new Label();
            lblAnalyticsForecastTitle = new Label();
            tblAnalyticsMid = new TableLayoutPanel();
            pnlAnalyticsCatSection = new Panel();
            grdAnalyticsCategories = new DataGridView();
            lblAnalyticsCatTitle = new Label();
            pnlAnalyticsBudgetSection = new Panel();
            lblAnalyticsBudgetTitle = new Label();
            pnlAnalyticsTopRow = new Panel();
            pnlAnalyticsInsights = new Panel();
            flpAnalyticsInsights = new FlowLayoutPanel();
            lblAnalyticsInsightTitle = new Label();
            pnlAnalyticsScore = new Panel();
            lblAnalyticsScoreDetails = new Label();
            lblAnalyticsGrade = new Label();
            lblAnalyticsScore = new Label();
            lblAnalyticsScoreTitle = new Label();
            pnlAnalyticsCompare = new Panel();
            grdCompareResult = new DataGridView();
            pnlCompareHeader = new Panel();
            btnCompare = new Button();
            cmbCompareBYear = new ComboBox();
            cmbCompareBMonth = new ComboBox();
            lblCompareB = new Label();
            lblCompareVs = new Label();
            cmbCompareAYear = new ComboBox();
            cmbCompareAMonth = new ComboBox();
            lblCompareA = new Label();
            lblCompareTitle = new Label();
            pnlAnalyticsHeader = new Panel();
            btnRunAnalysis = new Button();
            cmbAnalysisYear = new ComboBox();
            cmbAnalysisMonth = new ComboBox();
            lblAnalyticsPeriod = new Label();
            lblAnalyticsBudgetContent = new Label();
            pnlTopFilter.SuspendLayout();
            flpFilter.SuspendLayout();
            pnlDateRange.SuspendLayout();
            pnlSummary.SuspendLayout();
            tabMain.SuspendLayout();
            tabOverview.SuspendLayout();
            pnlOverviewContent.SuspendLayout();
            pnlTopCats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdTopCategories).BeginInit();
            pnlQuickStats.SuspendLayout();
            tabDetailedReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdDetailedReport).BeginInit();
            tabCharts.SuspendLayout();
            pnlChartArea.SuspendLayout();
            tabSubCharts.SuspendLayout();
            tabPie.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPie).BeginInit();
            tabColumn.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picColumn).BeginInit();
            tabLine.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLine).BeginInit();
            tabNetWorth.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picNetWorth).BeginInit();
            tabAnalytics.SuspendLayout();
            pnlAnalyticsBody.SuspendLayout();
            pnlAnalyticsForecastRow.SuspendLayout();
            tblAnalyticsMid.SuspendLayout();
            pnlAnalyticsCatSection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdAnalyticsCategories).BeginInit();
            pnlAnalyticsBudgetSection.SuspendLayout();
            pnlAnalyticsTopRow.SuspendLayout();
            pnlAnalyticsInsights.SuspendLayout();
            pnlAnalyticsScore.SuspendLayout();
            pnlAnalyticsCompare.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdCompareResult).BeginInit();
            pnlCompareHeader.SuspendLayout();
            pnlAnalyticsHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTopFilter
            // 
            pnlTopFilter.Controls.Add(flpFilter);
            pnlTopFilter.Dock = DockStyle.Top;
            pnlTopFilter.Location = new Point(0, 0);
            pnlTopFilter.Name = "pnlTopFilter";
            pnlTopFilter.Size = new Size(1020, 56);
            pnlTopFilter.TabIndex = 0;
            // 
            // flpFilter
            // 
            flpFilter.Controls.Add(lblPeriodType);
            flpFilter.Controls.Add(cmbPeriodType);
            flpFilter.Controls.Add(cmbMonth);
            flpFilter.Controls.Add(cmbYear);
            flpFilter.Controls.Add(pnlDateRange);
            flpFilter.Controls.Add(btnGenerate);
            flpFilter.Controls.Add(btnExport);
            flpFilter.Dock = DockStyle.Fill;
            flpFilter.Location = new Point(0, 0);
            flpFilter.Name = "flpFilter";
            flpFilter.Padding = new Padding(12, 10, 12, 10);
            flpFilter.Size = new Size(1020, 56);
            flpFilter.TabIndex = 0;
            flpFilter.WrapContents = false;
            // 
            // lblPeriodType
            // 
            lblPeriodType.AutoSize = true;
            lblPeriodType.Font = new Font("Segoe UI", 10.2F);
            lblPeriodType.Location = new Point(12, 17);
            lblPeriodType.Margin = new Padding(0, 7, 6, 0);
            lblPeriodType.Name = "lblPeriodType";
            lblPeriodType.Size = new Size(31, 23);
            lblPeriodType.TabIndex = 0;
            lblPeriodType.Text = "Kỳ:";
            // 
            // cmbPeriodType
            // 
            cmbPeriodType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPeriodType.Font = new Font("Segoe UI", 10.2F);
            cmbPeriodType.FormattingEnabled = true;
            cmbPeriodType.Items.AddRange(new object[] { "Tháng", "Năm", "3 tháng", "6 tháng", "Tùy chỉnh" });
            cmbPeriodType.Location = new Point(49, 16);
            cmbPeriodType.Margin = new Padding(0, 6, 8, 0);
            cmbPeriodType.Name = "cmbPeriodType";
            cmbPeriodType.Size = new Size(120, 31);
            cmbPeriodType.TabIndex = 1;
            // 
            // cmbMonth
            // 
            cmbMonth.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMonth.Font = new Font("Segoe UI", 10.2F);
            cmbMonth.FormattingEnabled = true;
            cmbMonth.Items.AddRange(new object[] { "Tháng 01", "Tháng 02", "Tháng 03", "Tháng 04", "Tháng 05", "Tháng 06", "Tháng 07", "Tháng 08", "Tháng 09", "Tháng 10", "Tháng 11", "Tháng 12" });
            cmbMonth.Location = new Point(177, 16);
            cmbMonth.Margin = new Padding(0, 6, 8, 0);
            cmbMonth.Name = "cmbMonth";
            cmbMonth.Size = new Size(110, 31);
            cmbMonth.TabIndex = 2;
            // 
            // cmbYear
            // 
            cmbYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbYear.Font = new Font("Segoe UI", 10.2F);
            cmbYear.FormattingEnabled = true;
            cmbYear.Items.AddRange(new object[] { "2022", "2023", "2024", "2025", "2026", "2027", "2028", "2029", "2030" });
            cmbYear.Location = new Point(295, 16);
            cmbYear.Margin = new Padding(0, 6, 8, 0);
            cmbYear.Name = "cmbYear";
            cmbYear.Size = new Size(80, 31);
            cmbYear.TabIndex = 3;
            // 
            // pnlDateRange
            // 
            pnlDateRange.Controls.Add(lblFrom);
            pnlDateRange.Controls.Add(dtpFrom);
            pnlDateRange.Controls.Add(lblTo);
            pnlDateRange.Controls.Add(dtpTo);
            pnlDateRange.Location = new Point(383, 14);
            pnlDateRange.Margin = new Padding(0, 4, 8, 0);
            pnlDateRange.Name = "pnlDateRange";
            pnlDateRange.Size = new Size(290, 38);
            pnlDateRange.TabIndex = 4;
            pnlDateRange.Visible = false;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Font = new Font("Segoe UI", 9.5F);
            lblFrom.Location = new Point(0, 10);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(30, 21);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "Từ:";
            // 
            // dtpFrom
            // 
            dtpFrom.CustomFormat = "dd/MM/yyyy";
            dtpFrom.Font = new Font("Segoe UI", 9.5F);
            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.Location = new Point(32, 5);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(116, 29);
            dtpFrom.TabIndex = 0;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Font = new Font("Segoe UI", 9.5F);
            lblTo.Location = new Point(154, 10);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(41, 21);
            lblTo.TabIndex = 1;
            lblTo.Text = "Đến:";
            // 
            // dtpTo
            // 
            dtpTo.CustomFormat = "dd/MM/yyyy";
            dtpTo.Font = new Font("Segoe UI", 9.5F);
            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.Location = new Point(192, 5);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(96, 29);
            dtpTo.TabIndex = 1;
            // 
            // btnGenerate
            // 
            btnGenerate.Font = new Font("Segoe UI", 10.2F);
            btnGenerate.Location = new Point(681, 16);
            btnGenerate.Margin = new Padding(0, 6, 8, 0);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(120, 30);
            btnGenerate.TabIndex = 5;
            btnGenerate.Text = "Tạo báo cáo";
            btnGenerate.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            btnExport.Font = new Font("Segoe UI", 10.2F);
            btnExport.Location = new Point(809, 16);
            btnExport.Margin = new Padding(0, 6, 0, 0);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(130, 30);
            btnExport.TabIndex = 6;
            btnExport.Text = "📥 Xuất Excel";
            btnExport.UseVisualStyleBackColor = true;
            // ── pnlSummary ────────────────────────────────────────────────
            pnlSummary.Controls.Add(cardSaving);
            pnlSummary.Controls.Add(cardBalance);
            pnlSummary.Controls.Add(cardExpense);
            pnlSummary.Controls.Add(cardIncome);
            pnlSummary.Dock     = DockStyle.Top;
            pnlSummary.Location = new Point(0, 56);
            pnlSummary.Name     = "pnlSummary";
            pnlSummary.Padding  = new Padding(12, 8, 12, 8);
            pnlSummary.Size     = new Size(1020, 90);
            pnlSummary.TabIndex = 1;

            // Khởi tạo đúng tên cho labels (SetupCard dùng .Name)
            lblIncomeTxt.Name  = "lblIncomeTxt";  lblIncomeAmt.Name  = "lblIncomeAmt";
            lblExpenseTxt.Name = "lblExpenseTxt"; lblExpenseAmt.Name = "lblExpenseAmt";
            lblBalanceTxt.Name = "lblBalanceTxt"; lblBalanceAmt.Name = "lblBalanceAmt";
            lblSavingTxt.Name  = "lblSavingTxt";  lblSavingAmt.Name  = "lblSavingAmt";

            // SetupCard đặt vị trí, kích thước, font, text và thêm label vào card
            SetupCard(cardIncome,  lblIncomeTxt,  lblIncomeAmt,  "Tổng thu nhập",    new Point(12,  8));
            SetupCard(cardExpense, lblExpenseTxt, lblExpenseAmt, "Tổng chi tiêu",    new Point(252, 8));
            SetupCard(cardBalance, lblBalanceTxt, lblBalanceAmt, "Số tiền hiện có",  new Point(492, 8));
            SetupCard(cardSaving,  lblSavingTxt,  lblSavingAmt,  "Tỷ lệ tiết kiệm", new Point(732, 8));

            // Anchor giúp card cuối co giãn theo chiều rộng cửa sổ
            cardIncome.Anchor  = AnchorStyles.Top | AnchorStyles.Left;
            cardExpense.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            cardBalance.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            cardSaving.Anchor  = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabOverview);
            tabMain.Controls.Add(tabDetailedReport);
            tabMain.Controls.Add(tabCharts);
            tabMain.Controls.Add(tabAnalytics);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 163);
            tabMain.Location = new Point(0, 146);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1020, 500);
            tabMain.TabIndex = 2;
            // 
            // tabOverview
            // 
            tabOverview.Controls.Add(pnlOverviewContent);
            tabOverview.Location = new Point(4, 32);
            tabOverview.Name = "tabOverview";
            tabOverview.Padding = new Padding(3);
            tabOverview.Size = new Size(1012, 464);
            tabOverview.TabIndex = 0;
            tabOverview.Text = "📋 Tổng quan";
            tabOverview.UseVisualStyleBackColor = true;
            // 
            // pnlOverviewContent
            // 
            pnlOverviewContent.Controls.Add(pnlTopCats);
            pnlOverviewContent.Controls.Add(pnlQuickStats);
            pnlOverviewContent.Dock = DockStyle.Fill;
            pnlOverviewContent.Location = new Point(3, 3);
            pnlOverviewContent.Name = "pnlOverviewContent";
            pnlOverviewContent.Size = new Size(1006, 458);
            pnlOverviewContent.TabIndex = 0;
            // 
            // pnlTopCats
            // 
            pnlTopCats.Controls.Add(grdTopCategories);
            pnlTopCats.Controls.Add(lblTopCatsTitle);
            pnlTopCats.Dock = DockStyle.Fill;
            pnlTopCats.Location = new Point(0, 72);
            pnlTopCats.Name = "pnlTopCats";
            pnlTopCats.Padding = new Padding(12, 0, 12, 8);
            pnlTopCats.Size = new Size(1006, 386);
            pnlTopCats.TabIndex = 1;
            // 
            // grdTopCategories
            // 
            grdTopCategories.AllowUserToAddRows = false;
            grdTopCategories.AllowUserToDeleteRows = false;
            grdTopCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdTopCategories.Dock = DockStyle.Fill;
            grdTopCategories.Location = new Point(12, 32);
            grdTopCategories.Name = "grdTopCategories";
            grdTopCategories.ReadOnly = true;
            grdTopCategories.RowHeadersVisible = false;
            grdTopCategories.RowHeadersWidth = 51;
            grdTopCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdTopCategories.Size = new Size(982, 346);
            grdTopCategories.TabIndex = 1;
            // 
            // lblTopCatsTitle
            // 
            lblTopCatsTitle.Dock = DockStyle.Top;
            lblTopCatsTitle.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            lblTopCatsTitle.Location = new Point(12, 0);
            lblTopCatsTitle.Name = "lblTopCatsTitle";
            lblTopCatsTitle.Padding = new Padding(0, 6, 0, 6);
            lblTopCatsTitle.Size = new Size(982, 32);
            lblTopCatsTitle.TabIndex = 0;
            lblTopCatsTitle.Text = "Top Danh Mục Chi Tiêu";
            // 
            // pnlQuickStats
            // 
            pnlQuickStats.Controls.Add(lblStatAvgExpense);
            pnlQuickStats.Controls.Add(lblStatTopCat);
            pnlQuickStats.Controls.Add(lblStatTxCount);
            pnlQuickStats.Dock = DockStyle.Top;
            pnlQuickStats.Controls.Add(lblStatAvgExpense);
            pnlQuickStats.Controls.Add(lblStatTopCat);
            pnlQuickStats.Controls.Add(lblStatTxCount);
            pnlQuickStats.Dock     = DockStyle.Top;
            pnlQuickStats.Location = new Point(0, 0);
            pnlQuickStats.Name     = "pnlQuickStats";
            pnlQuickStats.Padding  = new Padding(12, 8, 12, 8);
            pnlQuickStats.Size     = new Size(1006, 72);
            pnlQuickStats.TabIndex = 0;

            lblStatTxCount.Name    = "lblStatTxCount";
            lblStatTopCat.Name     = "lblStatTopCat";
            lblStatAvgExpense.Name = "lblStatAvgExpense";

            SetupStatLabel(lblStatTxCount,    new Point(12,  22), "Số giao dịch: —");
            SetupStatLabel(lblStatTopCat,     new Point(260, 22), "Danh mục lớn nhất: —");
            SetupStatLabel(lblStatAvgExpense, new Point(600, 22), "Chi tiêu TB/tháng: —");
            // 
            // tabDetailedReport
            // 
            tabDetailedReport.Controls.Add(grdDetailedReport);
            tabDetailedReport.Location = new Point(4, 32);
            tabDetailedReport.Name = "tabDetailedReport";
            tabDetailedReport.Padding = new Padding(3);
            tabDetailedReport.Size = new Size(1012, 464);
            tabDetailedReport.TabIndex = 1;
            tabDetailedReport.Text = "📄 Báo cáo chi tiết";
            tabDetailedReport.UseVisualStyleBackColor = true;
            // 
            // grdDetailedReport
            // 
            grdDetailedReport.AllowUserToAddRows = false;
            grdDetailedReport.AllowUserToDeleteRows = false;
            grdDetailedReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdDetailedReport.Dock = DockStyle.Fill;
            grdDetailedReport.Location = new Point(3, 3);
            grdDetailedReport.Name = "grdDetailedReport";
            grdDetailedReport.ReadOnly = true;
            grdDetailedReport.RowHeadersVisible = false;
            grdDetailedReport.RowHeadersWidth = 51;
            grdDetailedReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdDetailedReport.Size = new Size(1006, 458);
            grdDetailedReport.TabIndex = 0;
            // 
            // tabCharts
            // 
            tabCharts.Controls.Add(pnlChartArea);
            tabCharts.Location = new Point(4, 32);
            tabCharts.Name = "tabCharts";
            tabCharts.Padding = new Padding(3);
            tabCharts.Size = new Size(1012, 464);
            tabCharts.TabIndex = 2;
            tabCharts.Text = "📈 Biểu đồ";
            tabCharts.UseVisualStyleBackColor = true;
            // 
            // pnlChartArea
            // 
            pnlChartArea.Controls.Add(tabSubCharts);
            pnlChartArea.Dock = DockStyle.Fill;
            pnlChartArea.Location = new Point(3, 3);
            pnlChartArea.Name = "pnlChartArea";
            pnlChartArea.Size = new Size(1006, 458);
            pnlChartArea.TabIndex = 0;
            // 
            // tabSubCharts
            // 
            tabSubCharts.Controls.Add(tabPie);
            tabSubCharts.Controls.Add(tabColumn);
            tabSubCharts.Controls.Add(tabLine);
            tabSubCharts.Controls.Add(tabNetWorth);
            tabSubCharts.Dock = DockStyle.Fill;
            tabSubCharts.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            tabSubCharts.Location = new Point(0, 44);
            tabSubCharts.Name = "tabSubCharts";
            tabSubCharts.SelectedIndex = 0;
            tabSubCharts.Size = new Size(1006, 414);
            tabSubCharts.TabIndex = 0;
            // 
            // tabPie
            // 
            tabPie.Controls.Add(picPie);
            tabPie.Location = new Point(4, 30);
            tabPie.Name = "tabPie";
            tabPie.Padding = new Padding(3);
            tabPie.Size = new Size(998, 380);
            tabPie.TabIndex = 0;
            tabPie.Text = "\U0001f967 Tỷ lệ chi tiêu";
            tabPie.UseVisualStyleBackColor = true;
            // 
            // picPie
            // 
            picPie.Dock = DockStyle.Fill;
            picPie.Location = new Point(3, 3);
            picPie.Name = "picPie";
            picPie.Size = new Size(992, 374);
            picPie.TabIndex = 0;
            picPie.TabStop = false;
            // 
            // tabColumn
            // 
            tabColumn.Controls.Add(picColumn);
            tabColumn.Location = new Point(4, 30);
            tabColumn.Name = "tabColumn";
            tabColumn.Padding = new Padding(3);
            tabColumn.Size = new Size(998, 380);
            tabColumn.TabIndex = 1;
            tabColumn.Text = "📊 Chi tiêu theo tháng";
            tabColumn.UseVisualStyleBackColor = true;
            // 
            // picColumn
            // 
            picColumn.Dock = DockStyle.Fill;
            picColumn.Location = new Point(3, 3);
            picColumn.Name = "picColumn";
            picColumn.Size = new Size(992, 374);
            picColumn.TabIndex = 0;
            picColumn.TabStop = false;
            // 
            // tabLine
            // 
            tabLine.Controls.Add(picLine);
            tabLine.Location = new Point(4, 30);
            tabLine.Name = "tabLine";
            tabLine.Padding = new Padding(3);
            tabLine.Size = new Size(998, 380);
            tabLine.TabIndex = 2;
            tabLine.Text = "📈 Xu hướng";
            tabLine.UseVisualStyleBackColor = true;
            // 
            // picLine
            // 
            picLine.Dock = DockStyle.Fill;
            picLine.Location = new Point(3, 3);
            picLine.Name = "picLine";
            picLine.Size = new Size(992, 374);
            picLine.TabIndex = 0;
            picLine.TabStop = false;
            // 
            // tabNetWorth
            // 
            tabNetWorth.Controls.Add(picNetWorth);
            tabNetWorth.Location = new Point(4, 30);
            tabNetWorth.Name = "tabNetWorth";
            tabNetWorth.Padding = new Padding(3);
            tabNetWorth.Size = new Size(998, 380);
            tabNetWorth.TabIndex = 3;
            tabNetWorth.Text = "📉 Tài sản ròng";
            tabNetWorth.UseVisualStyleBackColor = true;
            // 
            // picNetWorth
            // 
            picNetWorth.Dock = DockStyle.Fill;
            picNetWorth.Location = new Point(3, 3);
            picNetWorth.Name = "picNetWorth";
            picNetWorth.Size = new Size(992, 374);
            picNetWorth.TabIndex = 0;
            picNetWorth.TabStop = false;
            //
            // tabAnalytics
            // 
            tabAnalytics.Controls.Add(pnlAnalyticsBody);
            tabAnalytics.Controls.Add(pnlAnalyticsHeader);
            tabAnalytics.Location = new Point(4, 32);
            tabAnalytics.Name = "tabAnalytics";
            tabAnalytics.Size = new Size(1012, 464);
            tabAnalytics.TabIndex = 3;
            tabAnalytics.Text = "🔍 Phân tích";
            tabAnalytics.UseVisualStyleBackColor = true;
            // 
            // pnlAnalyticsBody
            // 
            pnlAnalyticsBody.AutoScroll = true;
            // Thứ tự add quyết định vị trí Dock.Top: add sau = ở trên
            pnlAnalyticsBody.Controls.Add(pnlAnalyticsCompare);        // thêm trước → ở dưới cùng
            pnlAnalyticsBody.Controls.Add(pnlAnalyticsForecastRow);    // thêm tiếp
            pnlAnalyticsBody.Controls.Add(tblAnalyticsMid);            // thêm tiếp
            pnlAnalyticsBody.Controls.Add(pnlAnalyticsTopRow);         // thêm sau cùng → ở trên cùng
            pnlAnalyticsBody.Dock = DockStyle.Fill;
            pnlAnalyticsBody.Location = new Point(0, 50);
            pnlAnalyticsBody.Name = "pnlAnalyticsBody";
            pnlAnalyticsBody.Size = new Size(1012, 414);
            pnlAnalyticsBody.TabIndex = 1;
            // 
            // pnlAnalyticsForecastRow
            // 
            pnlAnalyticsForecastRow.Controls.Add(lblAnalyticsForecastNote);
            pnlAnalyticsForecastRow.Controls.Add(lblAnalyticsForecastCompare);
            pnlAnalyticsForecastRow.Controls.Add(lblAnalyticsForecastCI);
            pnlAnalyticsForecastRow.Controls.Add(lblAnalyticsForecastAmount);
            pnlAnalyticsForecastRow.Controls.Add(lblAnalyticsForecastTitle);
            pnlAnalyticsForecastRow.Dock     = DockStyle.Top;
            pnlAnalyticsForecastRow.Location = new Point(0, 0);
            pnlAnalyticsForecastRow.Name     = "pnlAnalyticsForecastRow";
            pnlAnalyticsForecastRow.Padding  = new Padding(14, 10, 14, 8);
            pnlAnalyticsForecastRow.Size     = new Size(1012, 178);
            pnlAnalyticsForecastRow.TabIndex = 2;

            // Layout dọc — tiêu đề → số lớn → CI → so sánh → ghi chú phương pháp
            lblAnalyticsForecastTitle.AutoSize = true;
            lblAnalyticsForecastTitle.Font     = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAnalyticsForecastTitle.Location = new Point(14, 10);
            lblAnalyticsForecastTitle.Name     = "lblAnalyticsForecastTitle";
            lblAnalyticsForecastTitle.Size     = new Size(460, 23);
            lblAnalyticsForecastTitle.TabIndex = 0;
            lblAnalyticsForecastTitle.Text     = "📅  Dự báo chi tiêu tháng sau (ML.NET)";

            lblAnalyticsForecastAmount.AutoSize = true;
            lblAnalyticsForecastAmount.Font     = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblAnalyticsForecastAmount.Location = new Point(14, 37);
            lblAnalyticsForecastAmount.Name     = "lblAnalyticsForecastAmount";
            lblAnalyticsForecastAmount.Size     = new Size(120, 54);
            lblAnalyticsForecastAmount.TabIndex = 1;
            lblAnalyticsForecastAmount.Text     = "—";

            lblAnalyticsForecastCI.Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblAnalyticsForecastCI.Font     = new Font("Segoe UI", 9F);
            lblAnalyticsForecastCI.Location = new Point(14, 96);
            lblAnalyticsForecastCI.Name     = "lblAnalyticsForecastCI";
            lblAnalyticsForecastCI.Size     = new Size(984, 22);
            lblAnalyticsForecastCI.TabIndex = 2;

            lblAnalyticsForecastCompare.Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblAnalyticsForecastCompare.Font     = new Font("Segoe UI", 9.5F);
            lblAnalyticsForecastCompare.Location = new Point(14, 120);
            lblAnalyticsForecastCompare.Name     = "lblAnalyticsForecastCompare";
            lblAnalyticsForecastCompare.Size     = new Size(984, 22);
            lblAnalyticsForecastCompare.TabIndex = 3;

            lblAnalyticsForecastNote.Anchor   = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblAnalyticsForecastNote.Font     = new Font("Segoe UI", 8.5F);
            lblAnalyticsForecastNote.Location = new Point(14, 145);
            lblAnalyticsForecastNote.Name     = "lblAnalyticsForecastNote";
            lblAnalyticsForecastNote.Size     = new Size(984, 18);
            lblAnalyticsForecastNote.TabIndex = 4;
            // 
            // tblAnalyticsMid
            // 
            tblAnalyticsMid.ColumnCount = 2;
            tblAnalyticsMid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblAnalyticsMid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblAnalyticsMid.Controls.Add(pnlAnalyticsCatSection, 0, 0);
            tblAnalyticsMid.Controls.Add(pnlAnalyticsBudgetSection, 1, 0);
            tblAnalyticsMid.Dock = DockStyle.Top;
            tblAnalyticsMid.Location = new Point(0, 456);
            tblAnalyticsMid.Name = "tblAnalyticsMid";
            tblAnalyticsMid.Padding = new Padding(0, 4, 0, 4);
            tblAnalyticsMid.RowCount = 1;
            tblAnalyticsMid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblAnalyticsMid.Size = new Size(991, 237);
            tblAnalyticsMid.TabIndex = 1;
            // 
            // pnlAnalyticsCatSection
            // 
            pnlAnalyticsCatSection.Controls.Add(grdAnalyticsCategories);
            pnlAnalyticsCatSection.Controls.Add(lblAnalyticsCatTitle);
            pnlAnalyticsCatSection.Dock = DockStyle.Fill;
            pnlAnalyticsCatSection.Location = new Point(3, 7);
            pnlAnalyticsCatSection.Name = "pnlAnalyticsCatSection";
            pnlAnalyticsCatSection.Padding = new Padding(4, 0, 4, 0);
            pnlAnalyticsCatSection.Size = new Size(489, 223);
            pnlAnalyticsCatSection.TabIndex = 0;
            // 
            // grdAnalyticsCategories
            // 
            grdAnalyticsCategories.AllowUserToAddRows = false;
            grdAnalyticsCategories.AllowUserToDeleteRows = false;
            grdAnalyticsCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdAnalyticsCategories.Dock = DockStyle.Fill;
            grdAnalyticsCategories.Location = new Point(4, 28);
            grdAnalyticsCategories.Name = "grdAnalyticsCategories";
            grdAnalyticsCategories.ReadOnly = true;
            grdAnalyticsCategories.RowHeadersVisible = false;
            grdAnalyticsCategories.RowHeadersWidth = 51;
            grdAnalyticsCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdAnalyticsCategories.Size = new Size(481, 195);
            grdAnalyticsCategories.TabIndex = 1;
            // 
            // lblAnalyticsCatTitle
            // 
            lblAnalyticsCatTitle.Dock = DockStyle.Top;
            lblAnalyticsCatTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblAnalyticsCatTitle.Location = new Point(4, 0);
            lblAnalyticsCatTitle.Name = "lblAnalyticsCatTitle";
            lblAnalyticsCatTitle.Padding = new Padding(0, 4, 0, 4);
            lblAnalyticsCatTitle.Size = new Size(481, 28);
            lblAnalyticsCatTitle.TabIndex = 0;
            lblAnalyticsCatTitle.Text = "📊 Phân tích danh mục chi tiêu";
            // 
            // pnlAnalyticsBudgetSection
            // 
            pnlAnalyticsBudgetSection.Controls.Add(lblAnalyticsBudgetContent);
            pnlAnalyticsBudgetSection.Controls.Add(lblAnalyticsBudgetTitle);
            pnlAnalyticsBudgetSection.Dock = DockStyle.Fill;
            pnlAnalyticsBudgetSection.Location = new Point(498, 7);
            pnlAnalyticsBudgetSection.Name = "pnlAnalyticsBudgetSection";
            pnlAnalyticsBudgetSection.Padding = new Padding(8, 0, 4, 0);
            pnlAnalyticsBudgetSection.Size = new Size(490, 223);
            pnlAnalyticsBudgetSection.TabIndex = 1;
            // 
            // lblAnalyticsBudgetTitle
            // 
            lblAnalyticsBudgetTitle.Dock = DockStyle.Top;
            lblAnalyticsBudgetTitle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            lblAnalyticsBudgetTitle.Location = new Point(8, 0);
            lblAnalyticsBudgetTitle.Name = "lblAnalyticsBudgetTitle";
            lblAnalyticsBudgetTitle.Padding = new Padding(0, 4, 0, 4);
            lblAnalyticsBudgetTitle.Size = new Size(478, 28);
            lblAnalyticsBudgetTitle.TabIndex = 0;
            lblAnalyticsBudgetTitle.Text = "💰 Tổng hợp ngân sách & Xu hướng";
            // 
            // pnlAnalyticsTopRow
            // 
            pnlAnalyticsTopRow.Controls.Add(pnlAnalyticsInsights);
            pnlAnalyticsTopRow.Controls.Add(pnlAnalyticsScore);
            pnlAnalyticsTopRow.Dock = DockStyle.Top;
            pnlAnalyticsTopRow.Location = new Point(0, 216);
            pnlAnalyticsTopRow.Name = "pnlAnalyticsTopRow";
            pnlAnalyticsTopRow.Size = new Size(991, 240);
            pnlAnalyticsTopRow.TabIndex = 0;
            // 
            // pnlAnalyticsInsights
            // 
            pnlAnalyticsInsights.Controls.Add(flpAnalyticsInsights);
            pnlAnalyticsInsights.Controls.Add(lblAnalyticsInsightTitle);
            pnlAnalyticsInsights.Dock = DockStyle.Fill;
            pnlAnalyticsInsights.Location = new Point(285, 0);
            pnlAnalyticsInsights.Name = "pnlAnalyticsInsights";
            pnlAnalyticsInsights.Padding = new Padding(12, 8, 4, 4);
            pnlAnalyticsInsights.Size = new Size(706, 240);
            pnlAnalyticsInsights.TabIndex = 1;
            // 
            // flpAnalyticsInsights
            // 
            flpAnalyticsInsights.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flpAnalyticsInsights.AutoScroll = true;
            flpAnalyticsInsights.FlowDirection = FlowDirection.TopDown;
            flpAnalyticsInsights.Location = new Point(12, 32);
            flpAnalyticsInsights.Name = "flpAnalyticsInsights";
            flpAnalyticsInsights.Size = new Size(690, 204);
            flpAnalyticsInsights.TabIndex = 1;
            flpAnalyticsInsights.WrapContents = false;
            // 
            // lblAnalyticsInsightTitle
            // 
            lblAnalyticsInsightTitle.AutoSize = true;
            lblAnalyticsInsightTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAnalyticsInsightTitle.Location = new Point(12, 6);
            lblAnalyticsInsightTitle.Name = "lblAnalyticsInsightTitle";
            lblAnalyticsInsightTitle.Size = new Size(215, 23);
            lblAnalyticsInsightTitle.TabIndex = 0;
            lblAnalyticsInsightTitle.Text = "🔍  Nhận xét thông minh";
            // 
            // pnlAnalyticsScore
            // 
            pnlAnalyticsScore.Controls.Add(lblAnalyticsScoreDetails);
            pnlAnalyticsScore.Controls.Add(lblAnalyticsGrade);
            pnlAnalyticsScore.Controls.Add(lblAnalyticsScore);
            pnlAnalyticsScore.Controls.Add(lblAnalyticsScoreTitle);
            pnlAnalyticsScore.Dock = DockStyle.Left;
            pnlAnalyticsScore.Location = new Point(0, 0);
            pnlAnalyticsScore.Name = "pnlAnalyticsScore";
            pnlAnalyticsScore.Padding = new Padding(14, 10, 14, 10);
            pnlAnalyticsScore.Size = new Size(285, 240);
            pnlAnalyticsScore.TabIndex = 0;
            // 
            // lblAnalyticsScoreDetails
            // 
            lblAnalyticsScoreDetails.Font = new Font("Segoe UI", 8.5F);
            lblAnalyticsScoreDetails.Location = new Point(14, 154);
            lblAnalyticsScoreDetails.Name = "lblAnalyticsScoreDetails";
            lblAnalyticsScoreDetails.Size = new Size(257, 76);
            lblAnalyticsScoreDetails.TabIndex = 3;
            // 
            // lblAnalyticsGrade
            // 
            lblAnalyticsGrade.AutoSize = true;
            lblAnalyticsGrade.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblAnalyticsGrade.Location = new Point(14, 124);
            lblAnalyticsGrade.Name = "lblAnalyticsGrade";
            lblAnalyticsGrade.Size = new Size(0, 28);
            lblAnalyticsGrade.TabIndex = 2;
            // 
            // lblAnalyticsScore
            // 
            lblAnalyticsScore.AutoSize = true;
            lblAnalyticsScore.Font = new Font("Segoe UI", 38F, FontStyle.Bold);
            lblAnalyticsScore.Location = new Point(14, 36);
            lblAnalyticsScore.Name = "lblAnalyticsScore";
            lblAnalyticsScore.Size = new Size(101, 86);
            lblAnalyticsScore.TabIndex = 1;
            lblAnalyticsScore.Text = "—";
            // 
            // lblAnalyticsScoreTitle
            // 
            lblAnalyticsScoreTitle.Dock = DockStyle.Top;
            lblAnalyticsScoreTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAnalyticsScoreTitle.Location = new Point(14, 10);
            lblAnalyticsScoreTitle.Name = "lblAnalyticsScoreTitle";
            lblAnalyticsScoreTitle.Padding = new Padding(0, 0, 0, 2);
            lblAnalyticsScoreTitle.Size = new Size(257, 22);
            lblAnalyticsScoreTitle.TabIndex = 0;
            lblAnalyticsScoreTitle.Text = "Điểm sức khỏe tài chính";
            // 
            // pnlAnalyticsCompare
            // 
            pnlAnalyticsCompare.Controls.Add(grdCompareResult);
            pnlAnalyticsCompare.Controls.Add(pnlCompareHeader);
            pnlAnalyticsCompare.Dock = DockStyle.Top;
            pnlAnalyticsCompare.Location = new Point(0, 0);
            pnlAnalyticsCompare.Name = "pnlAnalyticsCompare";
            pnlAnalyticsCompare.Size = new Size(991, 216);
            pnlAnalyticsCompare.TabIndex = 3;
            // 
            // grdCompareResult
            // 
            grdCompareResult.AllowUserToAddRows = false;
            grdCompareResult.AllowUserToDeleteRows = false;
            grdCompareResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdCompareResult.Dock = DockStyle.Fill;
            grdCompareResult.Location = new Point(0, 48);
            grdCompareResult.Name = "grdCompareResult";
            grdCompareResult.ReadOnly = true;
            grdCompareResult.RowHeadersVisible = false;
            grdCompareResult.RowHeadersWidth = 51;
            grdCompareResult.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grdCompareResult.Size = new Size(991, 168);
            grdCompareResult.TabIndex = 1;
            // 
            // pnlCompareHeader
            // 
            pnlCompareHeader.Controls.Add(btnCompare);
            pnlCompareHeader.Controls.Add(cmbCompareBYear);
            pnlCompareHeader.Controls.Add(cmbCompareBMonth);
            pnlCompareHeader.Controls.Add(lblCompareB);
            pnlCompareHeader.Controls.Add(lblCompareVs);
            pnlCompareHeader.Controls.Add(cmbCompareAYear);
            pnlCompareHeader.Controls.Add(cmbCompareAMonth);
            pnlCompareHeader.Controls.Add(lblCompareA);
            pnlCompareHeader.Controls.Add(lblCompareTitle);
            pnlCompareHeader.Dock = DockStyle.Top;
            pnlCompareHeader.Location = new Point(0, 0);
            pnlCompareHeader.Name = "pnlCompareHeader";
            pnlCompareHeader.Padding = new Padding(12, 0, 12, 0);
            pnlCompareHeader.Size = new Size(991, 48);
            pnlCompareHeader.TabIndex = 0;
            // 
            // btnCompare
            // 
            btnCompare.Cursor = Cursors.Hand;
            btnCompare.FlatAppearance.BorderSize = 0;
            btnCompare.FlatStyle = FlatStyle.Flat;
            btnCompare.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCompare.Location = new Point(766, 10);
            btnCompare.Name = "btnCompare";
            btnCompare.Size = new Size(90, 29);
            btnCompare.TabIndex = 8;
            btnCompare.Text = "So sánh";
            btnCompare.UseVisualStyleBackColor = false;
            // 
            // cmbCompareBYear
            // 
            cmbCompareBYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCompareBYear.FormattingEnabled = true;
            cmbCompareBYear.Items.AddRange(new object[] { "2022", "2023", "2024", "2025", "2026", "2027", "2028", "2029", "2030" });
            cmbCompareBYear.Location = new Point(686, 11);
            cmbCompareBYear.Name = "cmbCompareBYear";
            cmbCompareBYear.Size = new Size(72, 31);
            cmbCompareBYear.TabIndex = 7;
            // 
            // cmbCompareBMonth
            // 
            cmbCompareBMonth.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCompareBMonth.FormattingEnabled = true;
            cmbCompareBMonth.Items.AddRange(new object[] { "Tháng 1", "Tháng 2", "Tháng 3", "Tháng 4", "Tháng 5", "Tháng 6", "Tháng 7", "Tháng 8", "Tháng 9", "Tháng 10", "Tháng 11", "Tháng 12" });
            cmbCompareBMonth.Location = new Point(578, 11);
            cmbCompareBMonth.Name = "cmbCompareBMonth";
            cmbCompareBMonth.Size = new Size(100, 31);
            cmbCompareBMonth.TabIndex = 6;
            // 
            // lblCompareB
            // 
            lblCompareB.AutoSize = true;
            lblCompareB.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCompareB.Location = new Point(536, 15);
            lblCompareB.Name = "lblCompareB";
            lblCompareB.Size = new Size(46, 21);
            lblCompareB.TabIndex = 5;
            lblCompareB.Text = "Kỳ B:";
            // 
            // lblCompareVs
            // 
            lblCompareVs.AutoSize = true;
            lblCompareVs.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCompareVs.Location = new Point(479, 15);
            lblCompareVs.Name = "lblCompareVs";
            lblCompareVs.Size = new Size(55, 21);
            lblCompareVs.TabIndex = 4;
            lblCompareVs.Text = "so với";
            // 
            // cmbCompareAYear
            // 
            cmbCompareAYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCompareAYear.FormattingEnabled = true;
            cmbCompareAYear.Items.AddRange(new object[] { "2022", "2023", "2024", "2025", "2026", "2027", "2028", "2029", "2030" });
            cmbCompareAYear.Location = new Point(399, 11);
            cmbCompareAYear.Name = "cmbCompareAYear";
            cmbCompareAYear.Size = new Size(72, 31);
            cmbCompareAYear.TabIndex = 3;
            // 
            // cmbCompareAMonth
            // 
            cmbCompareAMonth.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCompareAMonth.FormattingEnabled = true;
            cmbCompareAMonth.Items.AddRange(new object[] { "Tháng 1", "Tháng 2", "Tháng 3", "Tháng 4", "Tháng 5", "Tháng 6", "Tháng 7", "Tháng 8", "Tháng 9", "Tháng 10", "Tháng 11", "Tháng 12" });
            cmbCompareAMonth.Location = new Point(291, 11);
            cmbCompareAMonth.Name = "cmbCompareAMonth";
            cmbCompareAMonth.Size = new Size(100, 31);
            cmbCompareAMonth.TabIndex = 2;
            // 
            // lblCompareA
            // 
            lblCompareA.AutoSize = true;
            lblCompareA.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCompareA.Location = new Point(249, 15);
            lblCompareA.Name = "lblCompareA";
            lblCompareA.Size = new Size(47, 21);
            lblCompareA.TabIndex = 1;
            lblCompareA.Text = "Kỳ A:";
            // 
            // lblCompareTitle
            // 
            lblCompareTitle.AutoSize = true;
            lblCompareTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCompareTitle.Location = new Point(12, 14);
            lblCompareTitle.Name = "lblCompareTitle";
            lblCompareTitle.Size = new Size(232, 23);
            lblCompareTitle.TabIndex = 0;
            lblCompareTitle.Text = "📊 So sánh hai kỳ tùy chỉnh";
            // 
            // pnlAnalyticsHeader
            // 
            pnlAnalyticsHeader.Controls.Add(btnRunAnalysis);
            pnlAnalyticsHeader.Controls.Add(cmbAnalysisYear);
            pnlAnalyticsHeader.Controls.Add(cmbAnalysisMonth);
            pnlAnalyticsHeader.Controls.Add(lblAnalyticsPeriod);
            pnlAnalyticsHeader.Dock = DockStyle.Top;
            pnlAnalyticsHeader.Location = new Point(0, 0);
            pnlAnalyticsHeader.Name = "pnlAnalyticsHeader";
            pnlAnalyticsHeader.Padding = new Padding(12, 0, 12, 0);
            pnlAnalyticsHeader.Size = new Size(1012, 50);
            pnlAnalyticsHeader.TabIndex = 0;
            // 
            // btnRunAnalysis
            // 
            btnRunAnalysis.Cursor = Cursors.Hand;
            btnRunAnalysis.FlatAppearance.BorderSize = 0;
            btnRunAnalysis.FlatStyle = FlatStyle.Flat;
            btnRunAnalysis.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRunAnalysis.Location = new Point(324, 10);
            btnRunAnalysis.Name = "btnRunAnalysis";
            btnRunAnalysis.Size = new Size(120, 30);
            btnRunAnalysis.TabIndex = 3;
            btnRunAnalysis.Text = "🔍  Phân tích";
            btnRunAnalysis.UseVisualStyleBackColor = false;
            // 
            // cmbAnalysisYear
            // 
            cmbAnalysisYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAnalysisYear.FormattingEnabled = true;
            cmbAnalysisYear.Items.AddRange(new object[] { "2022", "2023", "2024", "2025", "2026", "2027", "2028", "2029", "2030" });
            cmbAnalysisYear.Location = new Point(240, 11);
            cmbAnalysisYear.Name = "cmbAnalysisYear";
            cmbAnalysisYear.Size = new Size(76, 31);
            cmbAnalysisYear.TabIndex = 2;
            // 
            // cmbAnalysisMonth
            // 
            cmbAnalysisMonth.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAnalysisMonth.FormattingEnabled = true;
            cmbAnalysisMonth.Items.AddRange(new object[] { "Tháng 1", "Tháng 2", "Tháng 3", "Tháng 4", "Tháng 5", "Tháng 6", "Tháng 7", "Tháng 8", "Tháng 9", "Tháng 10", "Tháng 11", "Tháng 12" });
            cmbAnalysisMonth.Location = new Point(124, 11);
            cmbAnalysisMonth.Name = "cmbAnalysisMonth";
            cmbAnalysisMonth.Size = new Size(108, 31);
            cmbAnalysisMonth.TabIndex = 1;
            // 
            // lblAnalyticsPeriod
            // 
            lblAnalyticsPeriod.AutoSize = true;
            lblAnalyticsPeriod.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAnalyticsPeriod.Location = new Point(12, 15);
            lblAnalyticsPeriod.Name = "lblAnalyticsPeriod";
            lblAnalyticsPeriod.Size = new Size(108, 21);
            lblAnalyticsPeriod.TabIndex = 0;
            lblAnalyticsPeriod.Text = "Kỳ phân tích:";
            // 
            // lblAnalyticsBudgetContent
            // 
            lblAnalyticsBudgetContent.Dock = DockStyle.Fill;
            lblAnalyticsBudgetContent.Font = new Font("Segoe UI", 9.5F);
            lblAnalyticsBudgetContent.Location = new Point(8, 28);
            lblAnalyticsBudgetContent.Name = "lblAnalyticsBudgetContent";
            lblAnalyticsBudgetContent.Padding = new Padding(0, 4, 0, 0);
            lblAnalyticsBudgetContent.Size = new Size(478, 195);
            lblAnalyticsBudgetContent.TabIndex = 3;
            // 
            // ReportControl
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tabMain);
            Controls.Add(pnlSummary);
            Controls.Add(pnlTopFilter);
            Font = new Font("Segoe UI", 9.5F);
            Name = "ReportControl";
            Size = new Size(1020, 646);
            pnlTopFilter.ResumeLayout(false);
            flpFilter.ResumeLayout(false);
            flpFilter.PerformLayout();
            pnlDateRange.ResumeLayout(false);
            pnlDateRange.PerformLayout();
            pnlSummary.ResumeLayout(false);
            tabMain.ResumeLayout(false);
            tabOverview.ResumeLayout(false);
            pnlOverviewContent.ResumeLayout(false);
            pnlTopCats.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grdTopCategories).EndInit();
            pnlQuickStats.ResumeLayout(false);
            tabDetailedReport.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grdDetailedReport).EndInit();
            tabCharts.ResumeLayout(false);
            pnlChartArea.ResumeLayout(false);
            tabSubCharts.ResumeLayout(false);
            tabPie.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picPie).EndInit();
            tabColumn.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picColumn).EndInit();
            tabLine.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLine).EndInit();
            tabNetWorth.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picNetWorth).EndInit();
            tabAnalytics.ResumeLayout(false);
            pnlAnalyticsBody.ResumeLayout(false);
            pnlAnalyticsForecastRow.ResumeLayout(false);
            pnlAnalyticsForecastRow.PerformLayout();
            tblAnalyticsMid.ResumeLayout(false);
            pnlAnalyticsCatSection.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grdAnalyticsCategories).EndInit();
            pnlAnalyticsBudgetSection.ResumeLayout(false);
            pnlAnalyticsTopRow.ResumeLayout(false);
            pnlAnalyticsInsights.ResumeLayout(false);
            pnlAnalyticsInsights.PerformLayout();
            pnlAnalyticsScore.ResumeLayout(false);
            pnlAnalyticsScore.PerformLayout();
            pnlAnalyticsCompare.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grdCompareResult).EndInit();
            pnlCompareHeader.ResumeLayout(false);
            pnlCompareHeader.PerformLayout();
            pnlAnalyticsHeader.ResumeLayout(false);
            pnlAnalyticsHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private static void SetupCard(Panel card, Label title, Label amount,
            string titleText, Point location)
        {
            card.Controls.Add(amount);
            card.Controls.Add(title);
            card.Location = location;
            card.Size = new Size(230, 74);
            card.TabIndex = 0;

            title.AutoSize = true;
            title.Font = new Font("Segoe UI", 9F);
            title.Location = new Point(12, 10);
            title.Name = title.Name;
            title.Text = titleText;

            amount.AutoSize = true;
            amount.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            amount.Location = new Point(12, 32);
            amount.Name = amount.Name;
            amount.Text = "—";
        }

        private static void SetupStatLabel(Label lbl, Point location, string text)
        {
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 10F);
            lbl.Location = location;
            lbl.Name = lbl.Name;
            lbl.Text = text;
        }

        // ── Top filter ────────────────────────────────────────────────────
        private Panel pnlTopFilter;
        private FlowLayoutPanel flpFilter;
        private Label lblPeriodType;
        private ComboBox cmbPeriodType;
        private ComboBox cmbMonth;
        private ComboBox cmbYear;
        private Panel pnlDateRange;
        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private Button btnGenerate;
        private Button btnExport;

        // ── Summary cards ─────────────────────────────────────────────────
        private Panel pnlSummary;
        private Panel cardIncome;
        private Label lblIncomeTxt;
        private Label lblIncomeAmt;
        private Panel cardExpense;
        private Label lblExpenseTxt;
        private Label lblExpenseAmt;
        private Panel cardBalance;
        private Label lblBalanceTxt;
        private Label lblBalanceAmt;
        private Panel cardSaving;
        private Label lblSavingTxt;
        private Label lblSavingAmt;

        // ── Main tabs ─────────────────────────────────────────────────────
        private TabControl tabMain;
        private TabPage tabOverview;
        private TabPage tabDetailedReport;
        private TabPage tabCharts;
        private TabPage tabAnalytics;

        // ── Overview controls ─────────────────────────────────────────────
        private Panel pnlOverviewContent;
        private Panel pnlQuickStats;
        private Label lblStatTxCount;
        private Label lblStatTopCat;
        private Label lblStatAvgExpense;
        private Panel pnlTopCats;
        private Label lblTopCatsTitle;
        private DataGridView grdTopCategories;

        // ── Detailed report controls ──────────────────────────────────────
        private DataGridView grdDetailedReport;

        // ── Charts controls ───────────────────────────────────────────────
        private Panel pnlChartArea;
        private TabControl tabSubCharts;
        private TabPage tabPie;
        private PictureBox picPie;
        private TabPage tabColumn;
        private PictureBox picColumn;
        private TabPage tabLine;
        private PictureBox picLine;
        private TabPage tabNetWorth;
        private PictureBox picNetWorth;

        // ── Analytics controls ────────────────────────────────────────────
        private Panel              pnlAnalyticsHeader;
        private Label              lblAnalyticsPeriod;
        private ComboBox           cmbAnalysisMonth;
        private ComboBox           cmbAnalysisYear;
        private Button             btnRunAnalysis;
        private Panel              pnlAnalyticsBody;
        private Panel              pnlAnalyticsTopRow;
        private Panel              pnlAnalyticsScore;
        private Label              lblAnalyticsScoreTitle;
        private Label              lblAnalyticsScore;
        private Label              lblAnalyticsGrade;
        private Label              lblAnalyticsScoreDetails;
        private Panel              pnlAnalyticsInsights;
        private Label              lblAnalyticsInsightTitle;
        private FlowLayoutPanel    flpAnalyticsInsights;
        private TableLayoutPanel   tblAnalyticsMid;
        private Panel              pnlAnalyticsCatSection;
        private Label              lblAnalyticsCatTitle;
        private DataGridView       grdAnalyticsCategories;
        private Panel              pnlAnalyticsBudgetSection;
        private Label              lblAnalyticsBudgetTitle;
        private Panel              pnlAnalyticsForecastRow;
        private Label              lblAnalyticsForecastTitle;
        private Label              lblAnalyticsForecastAmount;
        private Label              lblAnalyticsForecastCI;
        private Label              lblAnalyticsForecastCompare;
        private Label              lblAnalyticsForecastNote;
        private Panel              pnlAnalyticsCompare;
        private Panel              pnlCompareHeader;
        private Label              lblCompareTitle;
        private Label              lblCompareA;
        private ComboBox           cmbCompareAMonth;
        private ComboBox           cmbCompareAYear;
        private Label              lblCompareVs;
        private Label              lblCompareB;
        private ComboBox           cmbCompareBMonth;
        private ComboBox           cmbCompareBYear;
        private Button             btnCompare;
        private DataGridView       grdCompareResult;
        private Label lblAnalyticsBudgetContent;
    }
}
