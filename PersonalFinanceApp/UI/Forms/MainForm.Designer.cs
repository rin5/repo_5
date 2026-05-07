namespace PersonalFinanceApp.UI.Forms
{
    partial class MainForm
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
            pnlTitleBar = new Panel();
            btnClose = new Button();
            btnMaximize = new Button();
            btnMinimize = new Button();
            lblFormTitle = new Label();
            pnlSidebar = new Panel();
            pnlNavBottom = new Panel();
            navProfile = new Button();
            pnlNavItems = new Panel();
            navNotes = new Button();
            navReports = new Button();
            navBudget = new Button();
            navCategories = new Button();
            navAccounts = new Button();
            navTransactions = new Button();
            navDashboard = new Button();
            pnlLogo = new Panel();
            lblAppBrand = new Label();
            pnlMainArea = new Panel();
            pnlContent = new Panel();
            pnlTopBar = new Panel();
            btnLogout = new Button();
            lblNotifBadge = new Label();
            btnNotification = new Button();
            lblCurrentDate = new Label();
            lblPageTitle = new Label();
            pnlTitleBar.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlNavBottom.SuspendLayout();
            pnlNavItems.SuspendLayout();
            pnlLogo.SuspendLayout();
            pnlMainArea.SuspendLayout();
            pnlTopBar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTitleBar
            // 
            pnlTitleBar.Controls.Add(btnClose);
            pnlTitleBar.Controls.Add(btnMaximize);
            pnlTitleBar.Controls.Add(btnMinimize);
            pnlTitleBar.Controls.Add(lblFormTitle);
            pnlTitleBar.Dock = DockStyle.Top;
            pnlTitleBar.Location = new Point(0, 0);
            pnlTitleBar.Name = "pnlTitleBar";
            pnlTitleBar.Size = new Size(1280, 34);
            pnlTitleBar.TabIndex = 0;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.Transparent;
            btnClose.Cursor = Cursors.Hand;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(232, 17, 35);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9F);
            btnClose.Location = new Point(1250, 3);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(28, 28);
            btnClose.TabIndex = 2;
            btnClose.Text = "✕";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // btnMaximize
            // 
            btnMaximize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMaximize.BackColor = Color.Transparent;
            btnMaximize.Cursor = Cursors.Hand;
            btnMaximize.FlatAppearance.BorderSize = 0;
            btnMaximize.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 255, 255, 255);
            btnMaximize.FlatStyle = FlatStyle.Flat;
            btnMaximize.Font = new Font("Segoe UI", 8F);
            btnMaximize.Location = new Point(1222, 3);
            btnMaximize.Name = "btnMaximize";
            btnMaximize.Size = new Size(28, 28);
            btnMaximize.TabIndex = 3;
            btnMaximize.Text = "□";
            btnMaximize.UseVisualStyleBackColor = false;
            // 
            // btnMinimize
            // 
            btnMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMinimize.BackColor = Color.Transparent;
            btnMinimize.Cursor = Cursors.Hand;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.FlatAppearance.MouseOverBackColor = Color.FromArgb(60, 255, 255, 255);
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.Font = new Font("Segoe UI", 9F);
            btnMinimize.Location = new Point(1194, 3);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(28, 28);
            btnMinimize.TabIndex = 1;
            btnMinimize.Text = "–";
            btnMinimize.UseVisualStyleBackColor = false;
            // 
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.BackColor = Color.Transparent;
            lblFormTitle.Font = new Font("Segoe UI", 9F);
            lblFormTitle.Location = new Point(12, 8);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(118, 20);
            lblFormTitle.TabIndex = 0;
            lblFormTitle.Text = "Personal Finance";
            // 
            // pnlSidebar
            // 
            pnlSidebar.Controls.Add(pnlNavBottom);
            pnlSidebar.Controls.Add(pnlNavItems);
            pnlSidebar.Controls.Add(pnlLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 34);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(220, 746);
            pnlSidebar.TabIndex = 1;
            // 
            // pnlNavBottom
            // 
            pnlNavBottom.Controls.Add(navProfile);
            pnlNavBottom.Dock = DockStyle.Bottom;
            pnlNavBottom.Location = new Point(0, 682);
            pnlNavBottom.Name = "pnlNavBottom";
            pnlNavBottom.Padding = new Padding(8, 4, 8, 4);
            pnlNavBottom.Size = new Size(220, 64);
            pnlNavBottom.TabIndex = 2;
            // 
            // navProfile
            // 
            navProfile.Cursor = Cursors.Hand;
            navProfile.FlatAppearance.BorderSize = 0;
            navProfile.FlatStyle = FlatStyle.Flat;
            navProfile.Font = new Font("Segoe UI", 12F);
            navProfile.ImageAlign = ContentAlignment.MiddleLeft;
            navProfile.Location = new Point(0, 8);
            navProfile.Name = "navProfile";
            navProfile.Padding = new Padding(0, 0, 20, 0);
            navProfile.Size = new Size(204, 42);
            navProfile.TabIndex = 1;
            navProfile.Tag = "profile";
            navProfile.Text = "👤  Hồ sơ";
            navProfile.UseVisualStyleBackColor = true;
            // 
            // pnlNavItems
            // 
            pnlNavItems.BackColor = Color.Transparent;
            pnlNavItems.Controls.Add(navNotes);
            pnlNavItems.Controls.Add(navReports);
            pnlNavItems.Controls.Add(navBudget);
            pnlNavItems.Controls.Add(navCategories);
            pnlNavItems.Controls.Add(navAccounts);
            pnlNavItems.Controls.Add(navTransactions);
            pnlNavItems.Controls.Add(navDashboard);
            pnlNavItems.Dock = DockStyle.Fill;
            pnlNavItems.Location = new Point(0, 82);
            pnlNavItems.Name = "pnlNavItems";
            pnlNavItems.Padding = new Padding(8, 4, 8, 4);
            pnlNavItems.Size = new Size(220, 664);
            pnlNavItems.TabIndex = 1;
            // 
            // navNotes
            // 
            navNotes.Cursor = Cursors.Hand;
            navNotes.FlatAppearance.BorderSize = 0;
            navNotes.FlatStyle = FlatStyle.Flat;
            navNotes.Font = new Font("Segoe UI", 12F);
            navNotes.ImageAlign = ContentAlignment.MiddleLeft;
            navNotes.Location = new Point(0, 296);
            navNotes.Name = "navNotes";
            navNotes.Padding = new Padding(0, 0, 25, 0);
            navNotes.Size = new Size(204, 42);
            navNotes.TabIndex = 8;
            navNotes.Tag = "notes";
            navNotes.Text = "📝  Ghi chú";
            navNotes.UseVisualStyleBackColor = true;
            // 
            // navReports
            // 
            navReports.Cursor = Cursors.Hand;
            navReports.FlatAppearance.BorderSize = 0;
            navReports.FlatStyle = FlatStyle.Flat;
            navReports.Font = new Font("Segoe UI", 12F);
            navReports.ImageAlign = ContentAlignment.MiddleLeft;
            navReports.Location = new Point(0, 248);
            navReports.Name = "navReports";
            navReports.Padding = new Padding(0, 0, 20, 0);
            navReports.Size = new Size(204, 42);
            navReports.TabIndex = 6;
            navReports.Tag = "reports";
            navReports.Text = "📑  Báo cáo";
            navReports.UseVisualStyleBackColor = true;
            // 
            // navBudget
            // 
            navBudget.Cursor = Cursors.Hand;
            navBudget.FlatAppearance.BorderSize = 0;
            navBudget.FlatStyle = FlatStyle.Flat;
            navBudget.Font = new Font("Segoe UI", 12F);
            navBudget.ImageAlign = ContentAlignment.MiddleLeft;
            navBudget.Location = new Point(0, 200);
            navBudget.Name = "navBudget";
            navBudget.Size = new Size(204, 42);
            navBudget.TabIndex = 4;
            navBudget.Tag = "budget";
            navBudget.Text = "📊  Ngân sách";
            navBudget.UseVisualStyleBackColor = true;
            // 
            // navCategories
            // 
            navCategories.Cursor = Cursors.Hand;
            navCategories.FlatAppearance.BorderSize = 0;
            navCategories.FlatStyle = FlatStyle.Flat;
            navCategories.Font = new Font("Segoe UI", 12F);
            navCategories.ImageAlign = ContentAlignment.MiddleLeft;
            navCategories.Location = new Point(0, 152);
            navCategories.Name = "navCategories";
            navCategories.Size = new Size(204, 42);
            navCategories.TabIndex = 3;
            navCategories.Tag = "categories";
            navCategories.Text = "🗂️  Danh mục";
            navCategories.UseVisualStyleBackColor = true;
            // 
            // navAccounts
            // 
            navAccounts.Cursor = Cursors.Hand;
            navAccounts.FlatAppearance.BorderSize = 0;
            navAccounts.FlatStyle = FlatStyle.Flat;
            navAccounts.Font = new Font("Segoe UI", 12F);
            navAccounts.ImageAlign = ContentAlignment.MiddleLeft;
            navAccounts.Location = new Point(0, 104);
            navAccounts.Name = "navAccounts";
            navAccounts.Padding = new Padding(0, 0, 7, 0);
            navAccounts.Size = new Size(204, 42);
            navAccounts.TabIndex = 2;
            navAccounts.Tag = "accounts";
            navAccounts.Text = "💳  Tài khoản";
            navAccounts.UseVisualStyleBackColor = true;
            // 
            // navTransactions
            // 
            navTransactions.Cursor = Cursors.Hand;
            navTransactions.FlatAppearance.BorderSize = 0;
            navTransactions.FlatStyle = FlatStyle.Flat;
            navTransactions.Font = new Font("Segoe UI", 12F);
            navTransactions.ImageAlign = ContentAlignment.MiddleLeft;
            navTransactions.Location = new Point(0, 56);
            navTransactions.Name = "navTransactions";
            navTransactions.Padding = new Padding(0, 0, 10, 0);
            navTransactions.Size = new Size(204, 42);
            navTransactions.TabIndex = 1;
            navTransactions.Tag = "transactions";
            navTransactions.Text = "💸  Thu / Chi";
            navTransactions.UseVisualStyleBackColor = true;
            // 
            // navDashboard
            // 
            navDashboard.Cursor = Cursors.Hand;
            navDashboard.FlatAppearance.BorderSize = 0;
            navDashboard.FlatStyle = FlatStyle.Flat;
            navDashboard.Font = new Font("Segoe UI", 12F);
            navDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            navDashboard.Location = new Point(0, 8);
            navDashboard.Name = "navDashboard";
            navDashboard.Padding = new Padding(12, 0, 0, 0);
            navDashboard.Size = new Size(204, 42);
            navDashboard.TabIndex = 0;
            navDashboard.Tag = "dashboard";
            navDashboard.Text = "🏠  Tổng quan";
            navDashboard.UseVisualStyleBackColor = true;
            // 
            // pnlLogo
            // 
            pnlLogo.BackColor = SystemColors.Control;
            pnlLogo.Controls.Add(lblAppBrand);
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Padding = new Padding(16, 14, 16, 14);
            pnlLogo.Size = new Size(220, 82);
            pnlLogo.TabIndex = 0;
            // 
            // lblAppBrand
            // 
            lblAppBrand.BackColor = SystemColors.Control;
            lblAppBrand.Dock = DockStyle.Fill;
            lblAppBrand.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblAppBrand.ForeColor = Color.White;
            lblAppBrand.Location = new Point(16, 14);
            lblAppBrand.Name = "lblAppBrand";
            lblAppBrand.Padding = new Padding(25, 0, 0, 0);
            lblAppBrand.Size = new Size(188, 54);
            lblAppBrand.TabIndex = 2;
            lblAppBrand.Text = "💰 Finance";
            lblAppBrand.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlMainArea
            // 
            pnlMainArea.Controls.Add(pnlContent);
            pnlMainArea.Controls.Add(pnlTopBar);
            pnlMainArea.Dock = DockStyle.Fill;
            pnlMainArea.Location = new Point(220, 34);
            pnlMainArea.Name = "pnlMainArea";
            pnlMainArea.Size = new Size(1060, 746);
            pnlMainArea.TabIndex = 2;
            // 
            // pnlContent
            // 
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(0, 60);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(20);
            pnlContent.Size = new Size(1060, 686);
            pnlContent.TabIndex = 1;
            // 
            // pnlTopBar
            // 
            pnlTopBar.Controls.Add(btnLogout);
            pnlTopBar.Controls.Add(lblNotifBadge);
            pnlTopBar.Controls.Add(btnNotification);
            pnlTopBar.Controls.Add(lblCurrentDate);
            pnlTopBar.Controls.Add(lblPageTitle);
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Location = new Point(0, 0);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Padding = new Padding(20, 0, 20, 0);
            pnlTopBar.Size = new Size(1060, 60);
            pnlTopBar.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLogout.Location = new Point(946, 6);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(90, 36);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = true;
            // 
            // lblNotifBadge
            // 
            lblNotifBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNotifBadge.Font = new Font("Segoe UI", 7F, FontStyle.Bold);
            lblNotifBadge.ForeColor = Color.White;
            lblNotifBadge.Location = new Point(928, 2);
            lblNotifBadge.Name = "lblNotifBadge";
            lblNotifBadge.Size = new Size(18, 18);
            lblNotifBadge.TabIndex = 10;
            lblNotifBadge.TextAlign = ContentAlignment.MiddleCenter;
            lblNotifBadge.Visible = false;
            // 
            // btnNotification
            // 
            btnNotification.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNotification.BackColor = Color.Transparent;
            btnNotification.Cursor = Cursors.Hand;
            btnNotification.FlatAppearance.BorderSize = 0;
            btnNotification.FlatStyle = FlatStyle.Flat;
            btnNotification.Font = new Font("Segoe UI", 12F);
            btnNotification.Location = new Point(897, 6);
            btnNotification.Name = "btnNotification";
            btnNotification.Size = new Size(40, 36);
            btnNotification.TabIndex = 2;
            btnNotification.Text = "🔔";
            btnNotification.UseVisualStyleBackColor = false;
            // 
            // lblCurrentDate
            // 
            lblCurrentDate.AutoSize = true;
            lblCurrentDate.Font = new Font("Segoe UI", 9F);
            lblCurrentDate.Location = new Point(741, 14);
            lblCurrentDate.Name = "lblCurrentDate";
            lblCurrentDate.Size = new Size(150, 20);
            lblCurrentDate.TabIndex = 1;
            lblCurrentDate.Text = "Saturday, 28/03/2026";
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblPageTitle.Location = new Point(22, 8);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(154, 37);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "Tổng quan";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 780);
            Controls.Add(pnlMainArea);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlTitleBar);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.None;
            IsMdiContainer = true;
            MinimumSize = new Size(1024, 640);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Personal Finance";
            WindowState = FormWindowState.Maximized;
            pnlTitleBar.ResumeLayout(false);
            pnlTitleBar.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            pnlNavBottom.ResumeLayout(false);
            pnlNavItems.ResumeLayout(false);
            pnlLogo.ResumeLayout(false);
            pnlMainArea.ResumeLayout(false);
            pnlTopBar.ResumeLayout(false);
            pnlTopBar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTitleBar;
        private Label lblFormTitle;
        private Button btnMinimize;
        private Button btnMaximize;
        private Button btnClose;
        private Panel pnlSidebar;
        private Panel pnlLogo;
        private Label lblAppBrand;
        private Panel pnlNavItems;
        private Panel pnlNavBottom;
        private Button navDashboard;
        private Button navTransactions;
        private Button navAccounts;
        private Button navCategories;
        private Button navBudget;
        private Button navProfile;
        private Button navReports;
        private Button navNotes;
        private Panel pnlMainArea;
        private Panel pnlTopBar;
        private Label lblPageTitle;
        private Label lblCurrentDate;
        private Button btnNotification;
        private Label  lblNotifBadge;
        private Button btnLogout;
        private Panel pnlContent;
    }
}