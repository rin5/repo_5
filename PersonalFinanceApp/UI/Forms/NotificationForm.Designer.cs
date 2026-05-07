namespace PersonalFinanceApp.UI.Forms
{
    partial class NotificationForm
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
            pnlHeaderRight = new Panel();
            lblBadge = new Label();
            pnlBottom = new Panel();
            btnClose = new Button();
            pnlScroll = new Panel();
            pnlHeader.SuspendLayout();
            pnlHeaderRight.SuspendLayout();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(pnlHeaderRight);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(500, 56);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Padding = new Padding(16, 0, 0, 0);
            lblTitle.Size = new Size(436, 56);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🔔  Thông báo";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlHeaderRight
            // 
            pnlHeaderRight.Controls.Add(lblBadge);
            pnlHeaderRight.Dock = DockStyle.Right;
            pnlHeaderRight.Location = new Point(436, 0);
            pnlHeaderRight.Name = "pnlHeaderRight";
            pnlHeaderRight.Padding = new Padding(0, 16, 12, 0);
            pnlHeaderRight.Size = new Size(64, 56);
            pnlHeaderRight.TabIndex = 1;
            // 
            // lblBadge
            // 
            lblBadge.Dock = DockStyle.Fill;
            lblBadge.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            lblBadge.ForeColor = Color.White;
            lblBadge.Location = new Point(0, 16);
            lblBadge.Name = "lblBadge";
            lblBadge.Size = new Size(52, 40);
            lblBadge.TabIndex = 0;
            lblBadge.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlBottom
            // 
            pnlBottom.Controls.Add(btnClose);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 428);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Padding = new Padding(0, 8, 16, 8);
            pnlBottom.Size = new Size(500, 52);
            pnlBottom.TabIndex = 2;
            // 
            // btnClose
            // 
            btnClose.Cursor = Cursors.Hand;
            btnClose.Dock = DockStyle.Right;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9.5F);
            btnClose.Location = new Point(396, 8);
            btnClose.Margin = new Padding(0);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(88, 36);
            btnClose.TabIndex = 0;
            btnClose.Text = "Đóng";
            // 
            // pnlScroll
            // 
            pnlScroll.AutoScroll = true;
            pnlScroll.Dock = DockStyle.Fill;
            pnlScroll.Location = new Point(0, 56);
            pnlScroll.Name = "pnlScroll";
            pnlScroll.Padding = new Padding(16, 12, 16, 8);
            pnlScroll.Size = new Size(500, 372);
            pnlScroll.TabIndex = 1;
            // 
            // NotificationForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 480);
            Controls.Add(pnlScroll);
            Controls.Add(pnlBottom);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "NotificationForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thông báo";
            pnlHeader.ResumeLayout(false);
            pnlHeaderRight.ResumeLayout(false);
            pnlBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel   pnlHeader;
        private Panel pnlHeaderRight;
        private Label   lblTitle;
        private Label   lblBadge;
        private Panel   pnlBottom;
        private Button  btnClose;
        private Panel   pnlScroll;
    }
}
