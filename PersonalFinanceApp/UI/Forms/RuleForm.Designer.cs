namespace PersonalFinanceApp.UI.Forms
{
    partial class RuleForm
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
            pnlBody = new Panel();
            pnlRow = new Panel();
            nudPriority = new NumericUpDown();
            lblPriLabel = new Label();
            cmbCategory = new ComboBox();
            lblCatLabel = new Label();
            txtKeyword = new TextBox();
            lblKwLabel = new Label();
            pnlHeader.SuspendLayout();
            pnlButtons.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlRow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPriority).BeginInit();
            SuspendLayout();
            //
            // pnlHeader
            //
            pnlHeader.Controls.Add(lblFormTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(460, 52);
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
            lblFormTitle.Size = new Size(460, 52);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "Thêm quy tắc phân loại";
            lblFormTitle.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlButtons
            //
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Controls.Add(lblError);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 208);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(460, 52);
            pnlButtons.TabIndex = 2;
            //
            // btnSave
            //
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSave.Location = new Point(274, 10);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(86, 32);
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
            btnCancel.Location = new Point(366, 10);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(82, 32);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Hủy";
            //
            // lblError
            //
            lblError.Font = new Font("Segoe UI", 8.5F);
            lblError.Location = new Point(12, 16);
            lblError.Name = "lblError";
            lblError.Size = new Size(250, 20);
            lblError.TabIndex = 2;
            lblError.Visible = false;
            //
            // pnlBody
            //
            pnlBody.Controls.Add(pnlRow);
            pnlBody.Controls.Add(txtKeyword);
            pnlBody.Controls.Add(lblKwLabel);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 52);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(16, 10, 16, 6);
            pnlBody.Size = new Size(460, 156);
            pnlBody.TabIndex = 1;
            //
            // pnlRow
            //
            pnlRow.Controls.Add(nudPriority);
            pnlRow.Controls.Add(lblPriLabel);
            pnlRow.Controls.Add(cmbCategory);
            pnlRow.Controls.Add(lblCatLabel);
            pnlRow.Dock = DockStyle.Top;
            pnlRow.Location = new Point(16, 62);
            pnlRow.Name = "pnlRow";
            pnlRow.Size = new Size(428, 68);
            pnlRow.TabIndex = 2;
            //
            // nudPriority
            //
            nudPriority.Font = new Font("Segoe UI", 9.5F);
            nudPriority.Location = new Point(288, 26);
            nudPriority.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            nudPriority.Name = "nudPriority";
            nudPriority.Size = new Size(130, 29);
            nudPriority.TabIndex = 3;
            //
            // lblPriLabel
            //
            lblPriLabel.AutoSize = true;
            lblPriLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPriLabel.Location = new Point(288, 6);
            lblPriLabel.Name = "lblPriLabel";
            lblPriLabel.Size = new Size(66, 20);
            lblPriLabel.TabIndex = 2;
            lblPriLabel.Text = "Độ ưu tiên";
            //
            // cmbCategory
            //
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Font = new Font("Segoe UI", 9.5F);
            cmbCategory.Location = new Point(0, 26);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(278, 29);
            cmbCategory.TabIndex = 1;
            //
            // lblCatLabel
            //
            lblCatLabel.AutoSize = true;
            lblCatLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCatLabel.Location = new Point(0, 6);
            lblCatLabel.Name = "lblCatLabel";
            lblCatLabel.Size = new Size(74, 20);
            lblCatLabel.TabIndex = 0;
            lblCatLabel.Text = "Danh mục *";
            //
            // txtKeyword
            //
            txtKeyword.Dock = DockStyle.Top;
            txtKeyword.Font = new Font("Segoe UI", 10F);
            txtKeyword.Location = new Point(16, 32);
            txtKeyword.MaxLength = 100;
            txtKeyword.Name = "txtKeyword";
            txtKeyword.Size = new Size(428, 30);
            txtKeyword.TabIndex = 1;
            //
            // lblKwLabel
            //
            lblKwLabel.Dock = DockStyle.Top;
            lblKwLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKwLabel.Location = new Point(16, 10);
            lblKwLabel.Name = "lblKwLabel";
            lblKwLabel.Size = new Size(428, 22);
            lblKwLabel.TabIndex = 0;
            lblKwLabel.Text = "Từ khóa *";
            //
            // RuleForm
            //
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 260);
            Controls.Add(pnlBody);
            Controls.Add(pnlButtons);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RuleForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quy tắc phân loại";
            pnlHeader.ResumeLayout(false);
            pnlButtons.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            pnlRow.ResumeLayout(false);
            pnlRow.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPriority).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel           pnlHeader;
        private Label           lblFormTitle;
        private Panel           pnlButtons;
        private Button          btnSave;
        private Button          btnCancel;
        private Label           lblError;
        private Panel           pnlBody;
        private Label           lblKwLabel;
        private TextBox         txtKeyword;
        private Panel           pnlRow;
        private Label           lblCatLabel;
        private ComboBox        cmbCategory;
        private Label           lblPriLabel;
        private NumericUpDown   nudPriority;
    }
}
