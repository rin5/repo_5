namespace PersonalFinanceApp.UI.Forms
{
    partial class NoteForm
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
            rtbContent = new RichTextBox();
            lblContentLabel = new Label();
            pnlMeta = new Panel();
            cmbCategory = new ComboBox();
            lblCatLabel = new Label();
            dtpNoteDate = new DateTimePicker();
            lblDateLabel = new Label();
            txtTitle = new TextBox();
            lblTitleLabel = new Label();
            pnlHeader.SuspendLayout();
            pnlButtons.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlMeta.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblFormTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(524, 52);
            pnlHeader.TabIndex = 0;
            // 
            // lblFormTitle
            // 
            lblFormTitle.Dock = DockStyle.Fill;
            lblFormTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.White;
            lblFormTitle.Location = new Point(0, 0);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Padding = new Padding(16, 0, 0, 0);
            lblFormTitle.Size = new Size(524, 52);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "Thêm ghi chú";
            lblFormTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Controls.Add(lblError);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 408);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(524, 52);
            pnlButtons.TabIndex = 2;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSave.Location = new Point(318, 10);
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
            btnCancel.Location = new Point(418, 10);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 32);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Hủy";
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 8.5F);
            lblError.Location = new Point(12, 18);
            lblError.Name = "lblError";
            lblError.Size = new Size(300, 18);
            lblError.TabIndex = 2;
            lblError.Visible = false;
            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(rtbContent);
            pnlBody.Controls.Add(lblContentLabel);
            pnlBody.Controls.Add(pnlMeta);
            pnlBody.Controls.Add(txtTitle);
            pnlBody.Controls.Add(lblTitleLabel);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 52);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(16, 10, 16, 8);
            pnlBody.Size = new Size(524, 356);
            pnlBody.TabIndex = 1;
            // 
            // rtbContent
            // 
            rtbContent.Dock = DockStyle.Fill;
            rtbContent.Font = new Font("Segoe UI", 10F);
            rtbContent.Location = new Point(16, 156);
            rtbContent.Name = "rtbContent";
            rtbContent.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbContent.Size = new Size(492, 192);
            rtbContent.TabIndex = 4;
            rtbContent.Text = "";
            // 
            // lblContentLabel
            // 
            lblContentLabel.Dock = DockStyle.Top;
            lblContentLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblContentLabel.Location = new Point(16, 132);
            lblContentLabel.Name = "lblContentLabel";
            lblContentLabel.Padding = new Padding(0, 6, 0, 0);
            lblContentLabel.Size = new Size(492, 24);
            lblContentLabel.TabIndex = 3;
            lblContentLabel.Text = "Nội dung";
            // 
            // pnlMeta
            // 
            pnlMeta.Controls.Add(cmbCategory);
            pnlMeta.Controls.Add(lblCatLabel);
            pnlMeta.Controls.Add(dtpNoteDate);
            pnlMeta.Controls.Add(lblDateLabel);
            pnlMeta.Dock = DockStyle.Top;
            pnlMeta.Location = new Point(16, 60);
            pnlMeta.Name = "pnlMeta";
            pnlMeta.Padding = new Padding(0, 6, 0, 0);
            pnlMeta.Size = new Size(492, 72);
            pnlMeta.TabIndex = 2;
            // 
            // cmbCategory
            // 
            cmbCategory.Font = new Font("Segoe UI", 10F);
            cmbCategory.Location = new Point(186, 26);
            cmbCategory.MaxLength = 100;
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(270, 31);
            cmbCategory.TabIndex = 3;
            // 
            // lblCatLabel
            // 
            lblCatLabel.AutoSize = true;
            lblCatLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCatLabel.Location = new Point(186, 6);
            lblCatLabel.Name = "lblCatLabel";
            lblCatLabel.Size = new Size(80, 20);
            lblCatLabel.TabIndex = 2;
            lblCatLabel.Text = "Danh mục";
            // 
            // dtpNoteDate
            // 
            dtpNoteDate.Font = new Font("Segoe UI", 10F);
            dtpNoteDate.Format = DateTimePickerFormat.Short;
            dtpNoteDate.Location = new Point(0, 26);
            dtpNoteDate.Name = "dtpNoteDate";
            dtpNoteDate.Size = new Size(170, 30);
            dtpNoteDate.TabIndex = 1;
            // 
            // lblDateLabel
            // 
            lblDateLabel.AutoSize = true;
            lblDateLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDateLabel.Location = new Point(0, 6);
            lblDateLabel.Name = "lblDateLabel";
            lblDateLabel.Size = new Size(46, 20);
            lblDateLabel.TabIndex = 0;
            lblDateLabel.Text = "Ngày";
            // 
            // txtTitle
            // 
            txtTitle.Dock = DockStyle.Top;
            txtTitle.Font = new Font("Segoe UI", 10F);
            txtTitle.Location = new Point(16, 30);
            txtTitle.MaxLength = 200;
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(492, 30);
            txtTitle.TabIndex = 1;
            // 
            // lblTitleLabel
            // 
            lblTitleLabel.Dock = DockStyle.Top;
            lblTitleLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTitleLabel.Location = new Point(16, 10);
            lblTitleLabel.Name = "lblTitleLabel";
            lblTitleLabel.Size = new Size(492, 20);
            lblTitleLabel.TabIndex = 0;
            lblTitleLabel.Text = "Tiêu đề *";
            // 
            // NoteForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(524, 460);
            Controls.Add(pnlBody);
            Controls.Add(pnlButtons);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "NoteForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thêm ghi chú";
            pnlHeader.ResumeLayout(false);
            pnlButtons.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            pnlMeta.ResumeLayout(false);
            pnlMeta.PerformLayout();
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
        private Label           lblTitleLabel;
        private TextBox         txtTitle;
        private Panel           pnlMeta;
        private Label           lblDateLabel;
        private DateTimePicker  dtpNoteDate;
        private Label           lblCatLabel;
        private ComboBox        cmbCategory;
        private Label           lblContentLabel;
        private RichTextBox     rtbContent;
    }
}
