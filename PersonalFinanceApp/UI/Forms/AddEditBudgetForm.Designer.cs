namespace PersonalFinanceApp.UI.Forms
{
    partial class AddEditBudgetForm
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
            lblFormTitle = new Label();
            pnlButtons = new Panel();
            btnSave = new Button();
            btnCancel = new Button();
            lblError = new Label();
            tlpContent = new TableLayoutPanel();
            pnlFormFields = new Panel();
            grpAdvanced = new GroupBox();
            chkCarryOver = new CheckBox();
            chkAutoRenew = new CheckBox();
            chkRepeatMonthly = new CheckBox();
            chk100 = new CheckBox();
            chk80 = new CheckBox();
            chk50 = new CheckBox();
            lblAlertNote = new Label();
            chkAlertEnabled = new CheckBox();
            grpBudgetConfig = new GroupBox();
            dtpToDate = new DateTimePicker();
            lblToDate = new Label();
            dtpFromDate = new DateTimePicker();
            lblFromDate = new Label();
            cmbPeriodType = new ComboBox();
            lblPeriodType = new Label();
            numAmount = new NumericUpDown();
            lblAmount = new Label();
            grpBasicInfo = new GroupBox();
            lblCategoryHint = new Label();
            cmbCategory = new ComboBox();
            lblCategory = new Label();
            txtBudgetName = new TextBox();
            lblName = new Label();
            pnlPreview = new Panel();
            pnlPreviewBody = new Panel();
            lblSuggestValue = new Label();
            lblSuggestTitle = new Label();
            pnlSep2 = new Panel();
            lblCompareValue = new Label();
            lblCompareLabel = new Label();
            pnlSep1 = new Panel();
            lblRemainingValue = new Label();
            lblRemainingLabel = new Label();
            lblDailyValue = new Label();
            lblDailyLabel = new Label();
            lblPlannedValue = new Label();
            lblPlannedLabel = new Label();
            lblPreviewTitle = new Label();
            pnlHeader.SuspendLayout();
            pnlButtons.SuspendLayout();
            tlpContent.SuspendLayout();
            pnlFormFields.SuspendLayout();
            grpAdvanced.SuspendLayout();
            grpBudgetConfig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
            grpBasicInfo.SuspendLayout();
            pnlPreview.SuspendLayout();
            pnlPreviewBody.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblFormTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(813, 52);
            pnlHeader.TabIndex = 0;
            // 
            // lblFormTitle
            // 
            lblFormTitle.Dock = DockStyle.Fill;
            lblFormTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.White;
            lblFormTitle.Location = new Point(0, 0);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Padding = new Padding(14, 0, 0, 0);
            lblFormTitle.Size = new Size(813, 52);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "Thêm ngân sách";
            lblFormTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Controls.Add(lblError);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 568);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(813, 52);
            pnlButtons.TabIndex = 2;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSave.Location = new Point(627, 10);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(90, 32);
            btnSave.TabIndex = 0;
            btnSave.Text = "Lưu";
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.5F);
            btnCancel.Location = new Point(727, 10);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(72, 32);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Hủy";
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 8.5F);
            lblError.Location = new Point(14, 13);
            lblError.Name = "lblError";
            lblError.Size = new Size(486, 26);
            lblError.TabIndex = 2;
            lblError.Visible = false;
            // 
            // tlpContent
            // 
            tlpContent.ColumnCount = 2;
            tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            tlpContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpContent.Controls.Add(pnlFormFields, 0, 0);
            tlpContent.Controls.Add(pnlPreview, 1, 0);
            tlpContent.Dock = DockStyle.Fill;
            tlpContent.Location = new Point(0, 52);
            tlpContent.Margin = new Padding(0);
            tlpContent.Name = "tlpContent";
            tlpContent.Padding = new Padding(8, 6, 8, 6);
            tlpContent.RowCount = 1;
            tlpContent.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpContent.Size = new Size(813, 516);
            tlpContent.TabIndex = 1;
            // 
            // pnlFormFields
            // 
            pnlFormFields.Controls.Add(grpAdvanced);
            pnlFormFields.Controls.Add(grpBudgetConfig);
            pnlFormFields.Controls.Add(grpBasicInfo);
            pnlFormFields.Dock = DockStyle.Fill;
            pnlFormFields.Location = new Point(8, 6);
            pnlFormFields.Margin = new Padding(0, 0, 4, 0);
            pnlFormFields.Name = "pnlFormFields";
            pnlFormFields.Size = new Size(506, 504);
            pnlFormFields.TabIndex = 0;
            // 
            // grpAdvanced
            // 
            grpAdvanced.Controls.Add(chkCarryOver);
            grpAdvanced.Controls.Add(chkAutoRenew);
            grpAdvanced.Controls.Add(chkRepeatMonthly);
            grpAdvanced.Controls.Add(chk100);
            grpAdvanced.Controls.Add(chk80);
            grpAdvanced.Controls.Add(chk50);
            grpAdvanced.Controls.Add(lblAlertNote);
            grpAdvanced.Controls.Add(chkAlertEnabled);
            grpAdvanced.Dock = DockStyle.Top;
            grpAdvanced.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpAdvanced.Location = new Point(0, 310);
            grpAdvanced.Name = "grpAdvanced";
            grpAdvanced.Padding = new Padding(8, 4, 8, 6);
            grpAdvanced.Size = new Size(506, 186);
            grpAdvanced.TabIndex = 2;
            grpAdvanced.TabStop = false;
            grpAdvanced.Text = "3. Cấu hình nâng cao";
            // 
            // chkCarryOver
            // 
            chkCarryOver.AutoSize = true;
            chkCarryOver.Font = new Font("Segoe UI", 9F);
            chkCarryOver.Location = new Point(10, 162);
            chkCarryOver.Name = "chkCarryOver";
            chkCarryOver.Size = new Size(218, 24);
            chkCarryOver.TabIndex = 7;
            chkCarryOver.Text = "Cộng dồn số dư tháng trước";
            chkCarryOver.UseVisualStyleBackColor = true;
            // 
            // chkAutoRenew
            // 
            chkAutoRenew.AutoSize = true;
            chkAutoRenew.Font = new Font("Segoe UI", 9F);
            chkAutoRenew.Location = new Point(10, 138);
            chkAutoRenew.Name = "chkAutoRenew";
            chkAutoRenew.Size = new Size(140, 24);
            chkAutoRenew.TabIndex = 6;
            chkAutoRenew.Text = "Tự động gia hạn";
            chkAutoRenew.UseVisualStyleBackColor = true;
            // 
            // chkRepeatMonthly
            // 
            chkRepeatMonthly.AutoSize = true;
            chkRepeatMonthly.Font = new Font("Segoe UI", 9F);
            chkRepeatMonthly.Location = new Point(10, 110);
            chkRepeatMonthly.Name = "chkRepeatMonthly";
            chkRepeatMonthly.Size = new Size(154, 24);
            chkRepeatMonthly.TabIndex = 5;
            chkRepeatMonthly.Text = "Lặp lại hàng tháng";
            chkRepeatMonthly.UseVisualStyleBackColor = true;
            // 
            // chk100
            // 
            chk100.AutoSize = true;
            chk100.Checked = true;
            chk100.CheckState = CheckState.Checked;
            chk100.Font = new Font("Segoe UI", 9F);
            chk100.Location = new Point(319, 78);
            chk100.Name = "chk100";
            chk100.Size = new Size(150, 24);
            chk100.TabIndex = 4;
            chk100.Text = "100% (nguy hiểm)";
            chk100.UseVisualStyleBackColor = true;
            chk100.CheckedChanged += chk100_CheckedChanged;
            // 
            // chk80
            // 
            chk80.AutoSize = true;
            chk80.Checked = true;
            chk80.CheckState = CheckState.Checked;
            chk80.Font = new Font("Segoe UI", 9F);
            chk80.Location = new Point(151, 78);
            chk80.Name = "chk80";
            chk80.Size = new Size(134, 24);
            chk80.TabIndex = 3;
            chk80.Text = "80% (cảnh báo)";
            chk80.UseVisualStyleBackColor = true;
            // 
            // chk50
            // 
            chk50.AutoSize = true;
            chk50.Font = new Font("Segoe UI", 9F);
            chk50.Location = new Point(30, 78);
            chk50.Name = "chk50";
            chk50.Size = new Size(99, 24);
            chk50.TabIndex = 2;
            chk50.Text = "50% (info)";
            chk50.UseVisualStyleBackColor = true;
            // 
            // lblAlertNote
            // 
            lblAlertNote.AutoSize = true;
            lblAlertNote.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblAlertNote.Location = new Point(30, 55);
            lblAlertNote.Name = "lblAlertNote";
            lblAlertNote.Size = new Size(127, 20);
            lblAlertNote.TabIndex = 1;
            lblAlertNote.Text = "Ngưỡng cảnh báo:";
            // 
            // chkAlertEnabled
            // 
            chkAlertEnabled.AutoSize = true;
            chkAlertEnabled.Checked = true;
            chkAlertEnabled.CheckState = CheckState.Checked;
            chkAlertEnabled.Font = new Font("Segoe UI", 9F);
            chkAlertEnabled.Location = new Point(10, 27);
            chkAlertEnabled.Name = "chkAlertEnabled";
            chkAlertEnabled.Size = new Size(118, 24);
            chkAlertEnabled.TabIndex = 0;
            chkAlertEnabled.Text = "Bật cảnh báo";
            chkAlertEnabled.UseVisualStyleBackColor = true;
            // 
            // grpBudgetConfig
            // 
            grpBudgetConfig.Controls.Add(dtpToDate);
            grpBudgetConfig.Controls.Add(lblToDate);
            grpBudgetConfig.Controls.Add(dtpFromDate);
            grpBudgetConfig.Controls.Add(lblFromDate);
            grpBudgetConfig.Controls.Add(cmbPeriodType);
            grpBudgetConfig.Controls.Add(lblPeriodType);
            grpBudgetConfig.Controls.Add(numAmount);
            grpBudgetConfig.Controls.Add(lblAmount);
            grpBudgetConfig.Dock = DockStyle.Top;
            grpBudgetConfig.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpBudgetConfig.Location = new Point(0, 145);
            grpBudgetConfig.Name = "grpBudgetConfig";
            grpBudgetConfig.Padding = new Padding(8, 4, 8, 6);
            grpBudgetConfig.Size = new Size(506, 165);
            grpBudgetConfig.TabIndex = 1;
            grpBudgetConfig.TabStop = false;
            grpBudgetConfig.Text = "2. Cấu hình ngân sách";
            // 
            // dtpToDate
            // 
            dtpToDate.Font = new Font("Segoe UI", 9.5F);
            dtpToDate.Format = DateTimePickerFormat.Short;
            dtpToDate.Location = new Point(295, 100);
            dtpToDate.Name = "dtpToDate";
            dtpToDate.Size = new Size(115, 29);
            dtpToDate.TabIndex = 7;
            // 
            // lblToDate
            // 
            lblToDate.AutoSize = true;
            lblToDate.Font = new Font("Segoe UI", 9F);
            lblToDate.Location = new Point(256, 104);
            lblToDate.Name = "lblToDate";
            lblToDate.Size = new Size(39, 20);
            lblToDate.TabIndex = 6;
            lblToDate.Text = "Đến:";
            // 
            // dtpFromDate
            // 
            dtpFromDate.Font = new Font("Segoe UI", 9.5F);
            dtpFromDate.Format = DateTimePickerFormat.Short;
            dtpFromDate.Location = new Point(110, 100);
            dtpFromDate.Name = "dtpFromDate";
            dtpFromDate.Size = new Size(135, 29);
            dtpFromDate.TabIndex = 5;
            // 
            // lblFromDate
            // 
            lblFromDate.AutoSize = true;
            lblFromDate.Font = new Font("Segoe UI", 9F);
            lblFromDate.Location = new Point(10, 104);
            lblFromDate.Name = "lblFromDate";
            lblFromDate.Size = new Size(29, 20);
            lblFromDate.TabIndex = 4;
            lblFromDate.Text = "Từ:";
            // 
            // cmbPeriodType
            // 
            cmbPeriodType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPeriodType.Font = new Font("Segoe UI", 9.5F);
            cmbPeriodType.FormattingEnabled = true;
            cmbPeriodType.Items.AddRange(new object[] { "Monthly", "Weekly", "Yearly", "Custom" });
            cmbPeriodType.Location = new Point(110, 62);
            cmbPeriodType.Name = "cmbPeriodType";
            cmbPeriodType.Size = new Size(140, 29);
            cmbPeriodType.TabIndex = 3;
            // 
            // lblPeriodType
            // 
            lblPeriodType.AutoSize = true;
            lblPeriodType.Font = new Font("Segoe UI", 9F);
            lblPeriodType.Location = new Point(10, 65);
            lblPeriodType.Name = "lblPeriodType";
            lblPeriodType.Size = new Size(86, 20);
            lblPeriodType.TabIndex = 2;
            lblPeriodType.Text = "Loại kỳ hạn:";
            // 
            // numAmount
            // 
            numAmount.Font = new Font("Segoe UI", 9.5F);
            numAmount.Location = new Point(110, 24);
            numAmount.Maximum = new decimal(new int[] { 999999999, 0, 0, 0 });
            numAmount.Name = "numAmount";
            numAmount.Size = new Size(300, 29);
            numAmount.TabIndex = 1;
            numAmount.ThousandsSeparator = true;
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Segoe UI", 9F);
            lblAmount.Location = new Point(10, 27);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(91, 20);
            lblAmount.TabIndex = 0;
            lblAmount.Text = "Số tiền (₫): *";
            // 
            // grpBasicInfo
            // 
            grpBasicInfo.Controls.Add(lblCategoryHint);
            grpBasicInfo.Controls.Add(cmbCategory);
            grpBasicInfo.Controls.Add(lblCategory);
            grpBasicInfo.Controls.Add(txtBudgetName);
            grpBasicInfo.Controls.Add(lblName);
            grpBasicInfo.Dock = DockStyle.Top;
            grpBasicInfo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpBasicInfo.Location = new Point(0, 0);
            grpBasicInfo.Name = "grpBasicInfo";
            grpBasicInfo.Padding = new Padding(8, 4, 8, 6);
            grpBasicInfo.Size = new Size(506, 145);
            grpBasicInfo.TabIndex = 0;
            grpBasicInfo.TabStop = false;
            grpBasicInfo.Text = "1. Thông tin cơ bản";
            // 
            // lblCategoryHint
            // 
            lblCategoryHint.AutoSize = true;
            lblCategoryHint.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblCategoryHint.Location = new Point(110, 100);
            lblCategoryHint.Name = "lblCategoryHint";
            lblCategoryHint.Size = new Size(198, 20);
            lblCategoryHint.TabIndex = 4;
            lblCategoryHint.Text = "Chi tiêu trung bình: đang tải...";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Segoe UI", 9.5F);
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(110, 62);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(300, 29);
            cmbCategory.TabIndex = 3;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9F);
            lblCategory.Location = new Point(10, 65);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(89, 20);
            lblCategory.TabIndex = 2;
            lblCategory.Text = "Danh mục: *";
            // 
            // txtBudgetName
            // 
            txtBudgetName.Font = new Font("Segoe UI", 9.5F);
            txtBudgetName.Location = new Point(110, 24);
            txtBudgetName.MaxLength = 100;
            txtBudgetName.Name = "txtBudgetName";
            txtBudgetName.PlaceholderText = "VD: Ăn uống tháng 4";
            txtBudgetName.Size = new Size(300, 29);
            txtBudgetName.TabIndex = 1;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9F);
            lblName.Location = new Point(10, 27);
            lblName.Name = "lblName";
            lblName.Size = new Size(105, 20);
            lblName.TabIndex = 0;
            lblName.Text = "Tên ngân sách:";
            // 
            // pnlPreview
            // 
            pnlPreview.Controls.Add(pnlPreviewBody);
            pnlPreview.Controls.Add(lblPreviewTitle);
            pnlPreview.Dock = DockStyle.Fill;
            pnlPreview.Location = new Point(522, 6);
            pnlPreview.Margin = new Padding(4, 0, 0, 0);
            pnlPreview.Name = "pnlPreview";
            pnlPreview.Padding = new Padding(10, 8, 10, 8);
            pnlPreview.Size = new Size(283, 504);
            pnlPreview.TabIndex = 1;
            // 
            // pnlPreviewBody
            // 
            pnlPreviewBody.AutoScroll = true;
            pnlPreviewBody.Controls.Add(lblSuggestValue);
            pnlPreviewBody.Controls.Add(lblSuggestTitle);
            pnlPreviewBody.Controls.Add(pnlSep2);
            pnlPreviewBody.Controls.Add(lblCompareValue);
            pnlPreviewBody.Controls.Add(lblCompareLabel);
            pnlPreviewBody.Controls.Add(pnlSep1);
            pnlPreviewBody.Controls.Add(lblRemainingValue);
            pnlPreviewBody.Controls.Add(lblRemainingLabel);
            pnlPreviewBody.Controls.Add(lblDailyValue);
            pnlPreviewBody.Controls.Add(lblDailyLabel);
            pnlPreviewBody.Controls.Add(lblPlannedValue);
            pnlPreviewBody.Controls.Add(lblPlannedLabel);
            pnlPreviewBody.Dock = DockStyle.Fill;
            pnlPreviewBody.Location = new Point(10, 32);
            pnlPreviewBody.Name = "pnlPreviewBody";
            pnlPreviewBody.Size = new Size(263, 464);
            pnlPreviewBody.TabIndex = 1;
            // 
            // lblSuggestValue
            // 
            lblSuggestValue.AutoSize = true;
            lblSuggestValue.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblSuggestValue.Location = new Point(0, 260);
            lblSuggestValue.MaximumSize = new Size(220, 0);
            lblSuggestValue.Name = "lblSuggestValue";
            lblSuggestValue.Size = new Size(24, 20);
            lblSuggestValue.TabIndex = 11;
            lblSuggestValue.Text = "—";
            // 
            // lblSuggestTitle
            // 
            lblSuggestTitle.AutoSize = true;
            lblSuggestTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSuggestTitle.Location = new Point(0, 238);
            lblSuggestTitle.Name = "lblSuggestTitle";
            lblSuggestTitle.Size = new Size(185, 20);
            lblSuggestTitle.TabIndex = 10;
            lblSuggestTitle.Text = "Gợi ý (3 tháng gần nhất):";
            // 
            // pnlSep2
            // 
            pnlSep2.Location = new Point(0, 228);
            pnlSep2.Name = "pnlSep2";
            pnlSep2.Size = new Size(220, 1);
            pnlSep2.TabIndex = 9;
            // 
            // lblCompareValue
            // 
            lblCompareValue.AutoSize = true;
            lblCompareValue.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCompareValue.Location = new Point(0, 196);
            lblCompareValue.Name = "lblCompareValue";
            lblCompareValue.Size = new Size(26, 21);
            lblCompareValue.TabIndex = 8;
            lblCompareValue.Text = "—";
            // 
            // lblCompareLabel
            // 
            lblCompareLabel.AutoSize = true;
            lblCompareLabel.Font = new Font("Segoe UI", 8.5F);
            lblCompareLabel.Location = new Point(0, 176);
            lblCompareLabel.Name = "lblCompareLabel";
            lblCompareLabel.Size = new Size(110, 20);
            lblCompareLabel.TabIndex = 7;
            lblCompareLabel.Text = "So tháng trước:";
            // 
            // pnlSep1
            // 
            pnlSep1.Location = new Point(0, 166);
            pnlSep1.Name = "pnlSep1";
            pnlSep1.Size = new Size(220, 1);
            pnlSep1.TabIndex = 6;
            // 
            // lblRemainingValue
            // 
            lblRemainingValue.AutoSize = true;
            lblRemainingValue.Font = new Font("Segoe UI", 9.5F);
            lblRemainingValue.Location = new Point(0, 136);
            lblRemainingValue.Name = "lblRemainingValue";
            lblRemainingValue.Size = new Size(32, 21);
            lblRemainingValue.TabIndex = 5;
            lblRemainingValue.Text = "0 ₫";
            // 
            // lblRemainingLabel
            // 
            lblRemainingLabel.AutoSize = true;
            lblRemainingLabel.Font = new Font("Segoe UI", 8.5F);
            lblRemainingLabel.Location = new Point(0, 116);
            lblRemainingLabel.Name = "lblRemainingLabel";
            lblRemainingLabel.Size = new Size(58, 20);
            lblRemainingLabel.TabIndex = 4;
            lblRemainingLabel.Text = "Còn lại:";
            // 
            // lblDailyValue
            // 
            lblDailyValue.AutoSize = true;
            lblDailyValue.Font = new Font("Segoe UI", 9.5F);
            lblDailyValue.Location = new Point(0, 86);
            lblDailyValue.Name = "lblDailyValue";
            lblDailyValue.Size = new Size(32, 21);
            lblDailyValue.TabIndex = 3;
            lblDailyValue.Text = "0 ₫";
            // 
            // lblDailyLabel
            // 
            lblDailyLabel.AutoSize = true;
            lblDailyLabel.Font = new Font("Segoe UI", 8.5F);
            lblDailyLabel.Location = new Point(0, 66);
            lblDailyLabel.Name = "lblDailyLabel";
            lblDailyLabel.Size = new Size(84, 20);
            lblDailyLabel.TabIndex = 2;
            lblDailyLabel.Text = "Hàng ngày:";
            // 
            // lblPlannedValue
            // 
            lblPlannedValue.AutoSize = true;
            lblPlannedValue.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblPlannedValue.Location = new Point(0, 26);
            lblPlannedValue.Name = "lblPlannedValue";
            lblPlannedValue.Size = new Size(46, 30);
            lblPlannedValue.TabIndex = 1;
            lblPlannedValue.Text = "0 ₫";
            // 
            // lblPlannedLabel
            // 
            lblPlannedLabel.AutoSize = true;
            lblPlannedLabel.Font = new Font("Segoe UI", 8.5F);
            lblPlannedLabel.Location = new Point(0, 6);
            lblPlannedLabel.Name = "lblPlannedLabel";
            lblPlannedLabel.Size = new Size(73, 20);
            lblPlannedLabel.TabIndex = 0;
            lblPlannedLabel.Text = "Kế hoạch:";
            // 
            // lblPreviewTitle
            // 
            lblPreviewTitle.Dock = DockStyle.Top;
            lblPreviewTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPreviewTitle.Location = new Point(10, 8);
            lblPreviewTitle.Name = "lblPreviewTitle";
            lblPreviewTitle.Size = new Size(263, 24);
            lblPreviewTitle.TabIndex = 0;
            lblPreviewTitle.Text = "4. Xem trước";
            // 
            // AddEditBudgetForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(813, 620);
            Controls.Add(tlpContent);
            Controls.Add(pnlButtons);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.5F);
            MaximizeBox = false;
            MinimumSize = new Size(660, 560);
            Name = "AddEditBudgetForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Ngân sách";
            pnlHeader.ResumeLayout(false);
            pnlButtons.ResumeLayout(false);
            tlpContent.ResumeLayout(false);
            pnlFormFields.ResumeLayout(false);
            grpAdvanced.ResumeLayout(false);
            grpAdvanced.PerformLayout();
            grpBudgetConfig.ResumeLayout(false);
            grpBudgetConfig.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
            grpBasicInfo.ResumeLayout(false);
            grpBasicInfo.PerformLayout();
            pnlPreview.ResumeLayout(false);
            pnlPreviewBody.ResumeLayout(false);
            pnlPreviewBody.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel            pnlHeader;
        private Label            lblFormTitle;
        private Panel            pnlButtons;
        private Button           btnSave;
        private Button           btnCancel;
        private Label            lblError;
        private TableLayoutPanel tlpContent;
        private Panel            pnlFormFields;
        private GroupBox         grpBasicInfo;
        private Label            lblName;
        private TextBox          txtBudgetName;
        private Label            lblCategory;
        private ComboBox         cmbCategory;
        private Label            lblCategoryHint;
        private GroupBox         grpBudgetConfig;
        private Label            lblAmount;
        private NumericUpDown    numAmount;
        private Label            lblPeriodType;
        private ComboBox         cmbPeriodType;
        private Label            lblFromDate;
        private DateTimePicker   dtpFromDate;
        private Label            lblToDate;
        private DateTimePicker   dtpToDate;
        private GroupBox         grpAdvanced;
        private CheckBox         chkAlertEnabled;
        private Label            lblAlertNote;
        private CheckBox         chk50;
        private CheckBox         chk80;
        private CheckBox         chk100;
        private CheckBox         chkRepeatMonthly;
        private CheckBox         chkAutoRenew;
        private CheckBox         chkCarryOver;
        private Panel            pnlPreview;
        private Label            lblPreviewTitle;
        private Panel            pnlPreviewBody;
        private Label            lblPlannedLabel;
        private Label            lblPlannedValue;
        private Label            lblDailyLabel;
        private Label            lblDailyValue;
        private Label            lblRemainingLabel;
        private Label            lblRemainingValue;
        private Panel            pnlSep1;
        private Label            lblCompareLabel;
        private Label            lblCompareValue;
        private Panel            pnlSep2;
        private Label            lblSuggestTitle;
        private Label            lblSuggestValue;
    }
}
