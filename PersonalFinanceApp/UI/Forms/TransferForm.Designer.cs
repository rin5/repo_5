namespace PersonalFinanceApp.UI.Forms
{
    partial class TransferForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlFormTitle = new Panel();
            lblFormTitle = new Label();
            pnlBody = new Panel();
            lblErrorLabel = new Label();
            txtNote = new TextBox();
            lblNoteLabel = new Label();
            dtpDate = new DateTimePicker();
            lblDateLabel = new Label();
            pnlCurrencyConvert = new Panel();
            lblRateLabel = new Label();
            numExchangeRate = new NumericUpDown();
            lblConvertedPreview = new Label();
            numAmount = new NumericUpDown();
            lblAmountLabel = new Label();
            lblToBalance = new Label();
            cmbTo = new ComboBox();
            lblToLabel = new Label();
            lblFromBalance = new Label();
            cmbFrom = new ComboBox();
            lblFromLabel = new Label();
            pnlButtons = new Panel();
            btnCancel = new Button();
            btnSave = new Button();
            pnlFormTitle.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlCurrencyConvert.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numExchangeRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFormTitle
            // 
            pnlFormTitle.Controls.Add(lblFormTitle);
            pnlFormTitle.Dock = DockStyle.Top;
            pnlFormTitle.Location = new Point(0, 0);
            pnlFormTitle.Name = "pnlFormTitle";
            pnlFormTitle.Size = new Size(422, 54);
            pnlFormTitle.TabIndex = 0;
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Dock = DockStyle.Fill;
            lblFormTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFormTitle.ImageAlign = ContentAlignment.MiddleLeft;
            lblFormTitle.Location = new Point(0, 0);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Padding = new Padding(20, 0, 0, 0);
            lblFormTitle.Size = new Size(266, 28);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "🔄 Chuyển khoản nội bộ";
            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(lblErrorLabel);
            pnlBody.Controls.Add(txtNote);
            pnlBody.Controls.Add(lblNoteLabel);
            pnlBody.Controls.Add(dtpDate);
            pnlBody.Controls.Add(lblDateLabel);
            pnlBody.Controls.Add(pnlCurrencyConvert);
            pnlBody.Controls.Add(numAmount);
            pnlBody.Controls.Add(lblAmountLabel);
            pnlBody.Controls.Add(lblToBalance);
            pnlBody.Controls.Add(cmbTo);
            pnlBody.Controls.Add(lblToLabel);
            pnlBody.Controls.Add(lblFromBalance);
            pnlBody.Controls.Add(cmbFrom);
            pnlBody.Controls.Add(lblFromLabel);
            pnlBody.Location = new Point(20, 66);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(396, 480);
            pnlBody.TabIndex = 1;
            // 
            // lblErrorLabel
            // 
            lblErrorLabel.AutoSize = true;
            lblErrorLabel.ForeColor = Color.Red;
            lblErrorLabel.Location = new Point(0, 450);
            lblErrorLabel.Name = "lblErrorLabel";
            lblErrorLabel.Size = new Size(0, 21);
            lblErrorLabel.TabIndex = 12;
            lblErrorLabel.Visible = false;
            // 
            // txtNote
            // 
            txtNote.Location = new Point(0, 410);
            txtNote.MaxLength = 255;
            txtNote.Name = "txtNote";
            txtNote.Size = new Size(396, 29);
            txtNote.TabIndex = 11;
            // 
            // lblNoteLabel
            // 
            lblNoteLabel.AutoSize = true;
            lblNoteLabel.Location = new Point(0, 388);
            lblNoteLabel.Name = "lblNoteLabel";
            lblNoteLabel.Size = new Size(63, 21);
            lblNoteLabel.TabIndex = 10;
            lblNoteLabel.Text = "Ghi chú";
            // 
            // dtpDate
            // 
            dtpDate.CustomFormat = "dd/MM/yyyy";
            dtpDate.Format = DateTimePickerFormat.Custom;
            dtpDate.Location = new Point(0, 342);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(396, 29);
            dtpDate.TabIndex = 9;
            // 
            // lblDateLabel
            // 
            lblDateLabel.AutoSize = true;
            lblDateLabel.Location = new Point(0, 320);
            lblDateLabel.Name = "lblDateLabel";
            lblDateLabel.Size = new Size(112, 21);
            lblDateLabel.TabIndex = 8;
            lblDateLabel.Text = "Ngày chuyển *";
            // 
            // pnlCurrencyConvert
            // 
            pnlCurrencyConvert.Controls.Add(lblRateLabel);
            pnlCurrencyConvert.Controls.Add(numExchangeRate);
            pnlCurrencyConvert.Controls.Add(lblConvertedPreview);
            pnlCurrencyConvert.Location = new Point(0, 232);
            pnlCurrencyConvert.Name = "pnlCurrencyConvert";
            pnlCurrencyConvert.Size = new Size(396, 76);
            pnlCurrencyConvert.TabIndex = 13;
            pnlCurrencyConvert.Visible = false;
            // 
            // lblRateLabel
            // 
            lblRateLabel.AutoSize = true;
            lblRateLabel.Location = new Point(0, 0);
            lblRateLabel.Name = "lblRateLabel";
            lblRateLabel.Size = new Size(118, 21);
            lblRateLabel.TabIndex = 0;
            lblRateLabel.Text = "Tỷ giá quy đổi *";
            // 
            // numExchangeRate
            // 
            numExchangeRate.DecimalPlaces = 4;
            numExchangeRate.Location = new Point(0, 22);
            numExchangeRate.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numExchangeRate.Minimum = new decimal(new int[] { 1, 0, 0, 262144 });
            numExchangeRate.Name = "numExchangeRate";
            numExchangeRate.Size = new Size(200, 29);
            numExchangeRate.TabIndex = 1;
            numExchangeRate.ThousandsSeparator = true;
            numExchangeRate.Value = new decimal(new int[] { 26339, 0, 0, 0 });
            // 
            // lblConvertedPreview
            // 
            lblConvertedPreview.AutoSize = true;
            lblConvertedPreview.Location = new Point(0, 54);
            lblConvertedPreview.Name = "lblConvertedPreview";
            lblConvertedPreview.Size = new Size(110, 21);
            lblConvertedPreview.TabIndex = 2;
            lblConvertedPreview.Text = "Nhận được: —";
            // 
            // numAmount
            // 
            numAmount.Location = new Point(0, 198);
            numAmount.Maximum = new decimal(new int[] { -727379969, 232, 0, 0 });
            numAmount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numAmount.Name = "numAmount";
            numAmount.Size = new Size(396, 29);
            numAmount.TabIndex = 7;
            numAmount.ThousandsSeparator = true;
            numAmount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblAmountLabel
            // 
            lblAmountLabel.AutoSize = true;
            lblAmountLabel.Location = new Point(0, 176);
            lblAmountLabel.Name = "lblAmountLabel";
            lblAmountLabel.Size = new Size(69, 21);
            lblAmountLabel.TabIndex = 6;
            lblAmountLabel.Text = "Số tiền *";
            // 
            // lblToBalance
            // 
            lblToBalance.AutoSize = true;
            lblToBalance.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblToBalance.Location = new Point(0, 146);
            lblToBalance.Name = "lblToBalance";
            lblToBalance.Size = new Size(0, 20);
            lblToBalance.TabIndex = 5;
            lblToBalance.Visible = false;
            // 
            // cmbTo
            // 
            cmbTo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTo.FormattingEnabled = true;
            cmbTo.Location = new Point(0, 110);
            cmbTo.Name = "cmbTo";
            cmbTo.Size = new Size(396, 29);
            cmbTo.TabIndex = 4;
            // 
            // lblToLabel
            // 
            lblToLabel.AutoSize = true;
            lblToLabel.Location = new Point(0, 88);
            lblToLabel.Name = "lblToLabel";
            lblToLabel.Size = new Size(117, 21);
            lblToLabel.TabIndex = 3;
            lblToLabel.Text = "Đến tài khoản *";
            // 
            // lblFromBalance
            // 
            lblFromBalance.AutoSize = true;
            lblFromBalance.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblFromBalance.Location = new Point(0, 58);
            lblFromBalance.Name = "lblFromBalance";
            lblFromBalance.Size = new Size(0, 20);
            lblFromBalance.TabIndex = 2;
            lblFromBalance.Visible = false;
            // 
            // cmbFrom
            // 
            cmbFrom.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFrom.FormattingEnabled = true;
            cmbFrom.Location = new Point(0, 22);
            cmbFrom.Name = "cmbFrom";
            cmbFrom.Size = new Size(396, 29);
            cmbFrom.TabIndex = 1;
            // 
            // lblFromLabel
            // 
            lblFromLabel.AutoSize = true;
            lblFromLabel.Location = new Point(0, 0);
            lblFromLabel.Name = "lblFromLabel";
            lblFromLabel.Size = new Size(106, 21);
            lblFromLabel.TabIndex = 0;
            lblFromLabel.Text = "Từ tài khoản *";
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 559);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(422, 60);
            pnlButtons.TabIndex = 2;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.Location = new Point(322, 11);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(94, 38);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.Location = new Point(186, 11);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(130, 38);
            btnSave.TabIndex = 0;
            btnSave.Text = "Chuyển khoản";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // TransferForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(422, 619);
            Controls.Add(pnlButtons);
            Controls.Add(pnlBody);
            Controls.Add(pnlFormTitle);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "TransferForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "TransferForm";
            pnlFormTitle.ResumeLayout(false);
            pnlFormTitle.PerformLayout();
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            pnlCurrencyConvert.ResumeLayout(false);
            pnlCurrencyConvert.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numExchangeRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
            pnlButtons.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlFormTitle;
        private Label lblFormTitle;
        private Panel pnlBody;
        private Label lblFromBalance;
        private ComboBox cmbFrom;
        private Label lblFromLabel;
        private NumericUpDown numAmount;
        private Label lblAmountLabel;
        private Label lblToBalance;
        private ComboBox cmbTo;
        private Label lblToLabel;
        private Label lblErrorLabel;
        private TextBox txtNote;
        private Label lblNoteLabel;
        private DateTimePicker dtpDate;
        private Label lblDateLabel;
        private Panel pnlCurrencyConvert;
        private Label lblRateLabel;
        private NumericUpDown numExchangeRate;
        private Label lblConvertedPreview;
        private Panel pnlButtons;
        private Button btnCancel;
        private Button btnSave;
    }
}