namespace PersonalFinanceApp.UI.Forms
{
    partial class CategoryForm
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
            txtName = new TextBox();
            lblNameLabel = new Label();
            pnlHeader.SuspendLayout();
            pnlButtons.SuspendLayout();
            pnlBody.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblFormTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(402, 52);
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
            lblFormTitle.Size = new Size(402, 52);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "Thêm danh mục";
            lblFormTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlButtons
            // 
            pnlButtons.Controls.Add(btnSave);
            pnlButtons.Controls.Add(btnCancel);
            pnlButtons.Controls.Add(lblError);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 121);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(402, 52);
            pnlButtons.TabIndex = 2;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSave.Location = new Point(222, 10);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(80, 32);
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
            btnCancel.Location = new Point(308, 10);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 32);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Hủy";
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 8.5F);
            lblError.Location = new Point(14, 10);
            lblError.Name = "lblError";
            lblError.Size = new Size(193, 32);
            lblError.TabIndex = 2;
            lblError.Visible = false;
            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(txtName);
            pnlBody.Controls.Add(lblNameLabel);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 52);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(14, 10, 14, 0);
            pnlBody.Size = new Size(402, 69);
            pnlBody.TabIndex = 1;
            // 
            // txtName
            // 
            txtName.Dock = DockStyle.Top;
            txtName.Font = new Font("Segoe UI", 10F);
            txtName.Location = new Point(14, 32);
            txtName.MaxLength = 100;
            txtName.Name = "txtName";
            txtName.Size = new Size(374, 30);
            txtName.TabIndex = 1;
            // 
            // lblNameLabel
            // 
            lblNameLabel.Dock = DockStyle.Top;
            lblNameLabel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNameLabel.Location = new Point(14, 10);
            lblNameLabel.Name = "lblNameLabel";
            lblNameLabel.Size = new Size(374, 22);
            lblNameLabel.TabIndex = 0;
            lblNameLabel.Text = "Tên danh mục *";
            // 
            // CategoryForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(402, 173);
            Controls.Add(pnlBody);
            Controls.Add(pnlButtons);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CategoryForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Danh mục";
            pnlHeader.ResumeLayout(false);
            pnlButtons.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlBody.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel   pnlHeader;
        private Label   lblFormTitle;
        private Panel   pnlButtons;
        private Button  btnSave;
        private Button  btnCancel;
        private Label   lblError;
        private Panel   pnlBody;
        private Label   lblNameLabel;
        private TextBox txtName;
    }
}
