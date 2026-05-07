namespace PersonalFinanceApp.UI.Controls
{
    partial class ProfileControl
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
            tlpRoot = new TableLayoutPanel();
            tabMain = new TabControl();
            tabPageProfile = new TabPage();
            tlpProfile = new TableLayoutPanel();
            grpAvatarInfo = new GroupBox();
            tlpAvatarInfo = new TableLayoutPanel();
            picAvatar = new PictureBox();
            lblDisplayName = new Label();
            lblCreatedAt = new Label();
            btnUploadAvatar = new Button();
            pnlProfileRight = new Panel();
            grpDangerZone = new GroupBox();
            tlpDangerZone = new TableLayoutPanel();
            lblDangerLabel = new Label();
            btnDeleteAccount = new Button();
            grpPasswordChange = new GroupBox();
            tlpPwdOuter = new TableLayoutPanel();
            tlpPwdFields = new TableLayoutPanel();
            lblCurrentPwdLabel = new Label();
            txtCurrentPassword = new TextBox();
            lblNewPwdLabel = new Label();
            txtNewPassword = new TextBox();
            lblConfirmPwdLabel = new Label();
            txtConfirmNewPwd = new TextBox();
            btnChangePassword = new Button();
            grpPersonalInfo = new GroupBox();
            tlpInfoOuter = new TableLayoutPanel();
            tlpFields = new TableLayoutPanel();
            lblUsernameLabel = new Label();
            txtUsernameDisplay = new TextBox();
            lblEmailLabel = new Label();
            txtEmail = new TextBox();
            lblPhoneLabel = new Label();
            txtPhone = new TextBox();
            lblDobLabel = new Label();
            dtpDateOfBirth = new DateTimePicker();
            btnSaveProfile = new Button();
            tabPageSettings = new TabPage();
            tlpSettings = new TableLayoutPanel();
            grpTheme = new GroupBox();
            tlpTheme = new TableLayoutPanel();
            lblThemeLabel = new Label();
            tglTheme = new PersonalFinanceApp.Helpers.UIEffects.Advanced.ThemeToggleSwitch();
            lblThemeValue = new Label();
            grpCurrency = new GroupBox();
            tlpCurrency = new TableLayoutPanel();
            lblCurrencyLabel = new Label();
            cmbDefaultCurrency = new ComboBox();
            btnSaveCurrency = new Button();
            grpNotifications = new GroupBox();
            tlpNotifications = new TableLayoutPanel();
            chkNotifications = new CheckBox();
            grpBackup = new GroupBox();
            tlpBackup = new TableLayoutPanel();
            lblBackupLabel = new Label();
            btnBackupDB = new Button();
            lblDangerSettingsLabel = new Label();
            btnClearData = new Button();
            btnClearCache = new Button();
            grpSystemInfo = new GroupBox();
            tlpSystemInfo = new TableLayoutPanel();
            lblVersionTitle = new Label();
            lblVersionValue = new Label();
            lblUserIdTitle = new Label();
            lblUserIdValue = new Label();
            tlpRoot.SuspendLayout();
            tabMain.SuspendLayout();
            tabPageProfile.SuspendLayout();
            tlpProfile.SuspendLayout();
            grpAvatarInfo.SuspendLayout();
            tlpAvatarInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar).BeginInit();
            pnlProfileRight.SuspendLayout();
            grpDangerZone.SuspendLayout();
            tlpDangerZone.SuspendLayout();
            grpPasswordChange.SuspendLayout();
            tlpPwdOuter.SuspendLayout();
            tlpPwdFields.SuspendLayout();
            grpPersonalInfo.SuspendLayout();
            tlpInfoOuter.SuspendLayout();
            tlpFields.SuspendLayout();
            tabPageSettings.SuspendLayout();
            tlpSettings.SuspendLayout();
            grpTheme.SuspendLayout();
            tlpTheme.SuspendLayout();
            grpCurrency.SuspendLayout();
            tlpCurrency.SuspendLayout();
            grpNotifications.SuspendLayout();
            tlpNotifications.SuspendLayout();
            grpBackup.SuspendLayout();
            tlpBackup.SuspendLayout();
            grpSystemInfo.SuspendLayout();
            tlpSystemInfo.SuspendLayout();
            SuspendLayout();
            // 
            // tlpRoot
            // 
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Controls.Add(tabMain, 0, 0);
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Location = new Point(0, 0);
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.RowCount = 1;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Size = new Size(1020, 700);
            tlpRoot.TabIndex = 0;
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabPageProfile);
            tabMain.Controls.Add(tabPageSettings);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI", 10F);
            tabMain.Location = new Point(0, 0);
            tabMain.Margin = new Padding(0);
            tabMain.Name = "tabMain";
            tabMain.Padding = new Point(14, 6);
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1020, 700);
            tabMain.TabIndex = 1;
            // 
            // tabPageProfile
            // 
            tabPageProfile.Controls.Add(tlpProfile);
            tabPageProfile.Location = new Point(4, 38);
            tabPageProfile.Name = "tabPageProfile";
            tabPageProfile.Padding = new Padding(10);
            tabPageProfile.Size = new Size(1012, 658);
            tabPageProfile.TabIndex = 0;
            tabPageProfile.Text = "  Thông tin cá nhân  ";
            tabPageProfile.UseVisualStyleBackColor = true;
            // 
            // tlpProfile
            // 
            tlpProfile.ColumnCount = 2;
            tlpProfile.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210F));
            tlpProfile.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpProfile.Controls.Add(grpAvatarInfo, 0, 0);
            tlpProfile.Controls.Add(pnlProfileRight, 1, 0);
            tlpProfile.Dock = DockStyle.Fill;
            tlpProfile.Location = new Point(10, 10);
            tlpProfile.Margin = new Padding(0);
            tlpProfile.Name = "tlpProfile";
            tlpProfile.RowCount = 1;
            tlpProfile.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpProfile.Size = new Size(992, 638);
            tlpProfile.TabIndex = 0;
            // 
            // grpAvatarInfo
            // 
            grpAvatarInfo.Controls.Add(tlpAvatarInfo);
            grpAvatarInfo.Dock = DockStyle.Fill;
            grpAvatarInfo.Location = new Point(0, 0);
            grpAvatarInfo.Margin = new Padding(0, 0, 8, 0);
            grpAvatarInfo.Name = "grpAvatarInfo";
            grpAvatarInfo.Padding = new Padding(8);
            grpAvatarInfo.Size = new Size(202, 638);
            grpAvatarInfo.TabIndex = 0;
            grpAvatarInfo.TabStop = false;
            grpAvatarInfo.Text = "Ảnh đại diện";
            // 
            // tlpAvatarInfo
            // 
            tlpAvatarInfo.ColumnCount = 1;
            tlpAvatarInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpAvatarInfo.Controls.Add(picAvatar, 0, 0);
            tlpAvatarInfo.Controls.Add(lblDisplayName, 0, 1);
            tlpAvatarInfo.Controls.Add(lblCreatedAt, 0, 2);
            tlpAvatarInfo.Controls.Add(btnUploadAvatar, 0, 3);
            tlpAvatarInfo.Dock = DockStyle.Fill;
            tlpAvatarInfo.Location = new Point(8, 31);
            tlpAvatarInfo.Margin = new Padding(0);
            tlpAvatarInfo.Name = "tlpAvatarInfo";
            tlpAvatarInfo.RowCount = 5;
            tlpAvatarInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 170F));
            tlpAvatarInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpAvatarInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpAvatarInfo.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpAvatarInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpAvatarInfo.Size = new Size(186, 599);
            tlpAvatarInfo.TabIndex = 0;
            // 
            // picAvatar
            // 
            picAvatar.BorderStyle = BorderStyle.FixedSingle;
            picAvatar.Dock = DockStyle.Fill;
            picAvatar.Location = new Point(20, 8);
            picAvatar.Margin = new Padding(20, 8, 20, 4);
            picAvatar.Name = "picAvatar";
            picAvatar.Size = new Size(146, 158);
            picAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            picAvatar.TabIndex = 0;
            picAvatar.TabStop = false;
            // 
            // lblDisplayName
            // 
            lblDisplayName.Dock = DockStyle.Fill;
            lblDisplayName.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDisplayName.Location = new Point(3, 170);
            lblDisplayName.Name = "lblDisplayName";
            lblDisplayName.Size = new Size(180, 34);
            lblDisplayName.TabIndex = 1;
            lblDisplayName.Text = "Username";
            lblDisplayName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblCreatedAt
            // 
            lblCreatedAt.Dock = DockStyle.Fill;
            lblCreatedAt.Font = new Font("Segoe UI", 8F);
            lblCreatedAt.Location = new Point(3, 204);
            lblCreatedAt.Name = "lblCreatedAt";
            lblCreatedAt.Size = new Size(180, 22);
            lblCreatedAt.TabIndex = 2;
            lblCreatedAt.TextAlign = ContentAlignment.TopCenter;
            // 
            // btnUploadAvatar
            // 
            btnUploadAvatar.Dock = DockStyle.Fill;
            btnUploadAvatar.Location = new Point(4, 228);
            btnUploadAvatar.Margin = new Padding(4, 2, 4, 4);
            btnUploadAvatar.Name = "btnUploadAvatar";
            btnUploadAvatar.Size = new Size(178, 30);
            btnUploadAvatar.TabIndex = 3;
            btnUploadAvatar.Text = "Tải ảnh lên";
            btnUploadAvatar.UseVisualStyleBackColor = true;
            // 
            // pnlProfileRight
            // 
            pnlProfileRight.AutoScroll = true;
            pnlProfileRight.Controls.Add(grpDangerZone);
            pnlProfileRight.Controls.Add(grpPasswordChange);
            pnlProfileRight.Controls.Add(grpPersonalInfo);
            pnlProfileRight.Dock = DockStyle.Fill;
            pnlProfileRight.Location = new Point(213, 3);
            pnlProfileRight.Name = "pnlProfileRight";
            pnlProfileRight.Size = new Size(776, 632);
            pnlProfileRight.TabIndex = 1;
            // 
            // grpDangerZone
            // 
            grpDangerZone.Controls.Add(tlpDangerZone);
            grpDangerZone.Dock = DockStyle.Top;
            grpDangerZone.Location = new Point(0, 512);
            grpDangerZone.Margin = new Padding(0);
            grpDangerZone.Name = "grpDangerZone";
            grpDangerZone.Padding = new Padding(12, 4, 12, 8);
            grpDangerZone.Size = new Size(776, 100);
            grpDangerZone.TabIndex = 0;
            grpDangerZone.TabStop = false;
            grpDangerZone.Text = "Vùng nguy hiểm";
            // 
            // tlpDangerZone
            // 
            tlpDangerZone.ColumnCount = 2;
            tlpDangerZone.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDangerZone.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
            tlpDangerZone.Controls.Add(lblDangerLabel, 0, 0);
            tlpDangerZone.Controls.Add(btnDeleteAccount, 1, 0);
            tlpDangerZone.Dock = DockStyle.Fill;
            tlpDangerZone.Location = new Point(12, 27);
            tlpDangerZone.Margin = new Padding(0);
            tlpDangerZone.Name = "tlpDangerZone";
            tlpDangerZone.RowCount = 1;
            tlpDangerZone.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDangerZone.Size = new Size(752, 65);
            tlpDangerZone.TabIndex = 0;
            // 
            // lblDangerLabel
            // 
            lblDangerLabel.Dock = DockStyle.Fill;
            lblDangerLabel.Font = new Font("Segoe UI", 9F);
            lblDangerLabel.Location = new Point(3, 0);
            lblDangerLabel.Name = "lblDangerLabel";
            lblDangerLabel.Size = new Size(586, 65);
            lblDangerLabel.TabIndex = 0;
            lblDangerLabel.Text = "Xóa tài khoản sẽ xóa toàn bộ dữ liệu vĩnh viễn.";
            lblDangerLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnDeleteAccount
            // 
            btnDeleteAccount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDeleteAccount.Location = new Point(602, 10);
            btnDeleteAccount.Margin = new Padding(8, 10, 0, 10);
            btnDeleteAccount.Name = "btnDeleteAccount";
            btnDeleteAccount.Size = new Size(150, 36);
            btnDeleteAccount.TabIndex = 1;
            btnDeleteAccount.Text = "Xóa tài khoản";
            btnDeleteAccount.UseVisualStyleBackColor = true;
            // 
            // grpPasswordChange
            // 
            grpPasswordChange.Controls.Add(tlpPwdOuter);
            grpPasswordChange.Dock = DockStyle.Top;
            grpPasswordChange.Location = new Point(0, 280);
            grpPasswordChange.Margin = new Padding(0, 0, 0, 8);
            grpPasswordChange.Name = "grpPasswordChange";
            grpPasswordChange.Padding = new Padding(10, 4, 10, 8);
            grpPasswordChange.Size = new Size(776, 232);
            grpPasswordChange.TabIndex = 1;
            grpPasswordChange.TabStop = false;
            grpPasswordChange.Text = "Đổi mật khẩu";
            // 
            // tlpPwdOuter
            // 
            tlpPwdOuter.ColumnCount = 1;
            tlpPwdOuter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPwdOuter.Controls.Add(tlpPwdFields, 0, 0);
            tlpPwdOuter.Controls.Add(btnChangePassword, 0, 1);
            tlpPwdOuter.Dock = DockStyle.Fill;
            tlpPwdOuter.Location = new Point(10, 27);
            tlpPwdOuter.Margin = new Padding(0);
            tlpPwdOuter.Name = "tlpPwdOuter";
            tlpPwdOuter.RowCount = 2;
            tlpPwdOuter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPwdOuter.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tlpPwdOuter.Size = new Size(756, 197);
            tlpPwdOuter.TabIndex = 0;
            // 
            // tlpPwdFields
            // 
            tlpPwdFields.ColumnCount = 2;
            tlpPwdFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 233F));
            tlpPwdFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPwdFields.Controls.Add(lblCurrentPwdLabel, 0, 0);
            tlpPwdFields.Controls.Add(txtCurrentPassword, 1, 0);
            tlpPwdFields.Controls.Add(lblNewPwdLabel, 0, 1);
            tlpPwdFields.Controls.Add(txtNewPassword, 1, 1);
            tlpPwdFields.Controls.Add(lblConfirmPwdLabel, 0, 2);
            tlpPwdFields.Controls.Add(txtConfirmNewPwd, 1, 2);
            tlpPwdFields.Dock = DockStyle.Fill;
            tlpPwdFields.Location = new Point(0, 0);
            tlpPwdFields.Margin = new Padding(0);
            tlpPwdFields.Name = "tlpPwdFields";
            tlpPwdFields.RowCount = 3;
            tlpPwdFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpPwdFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 51F));
            tlpPwdFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 57F));
            tlpPwdFields.Size = new Size(756, 145);
            tlpPwdFields.TabIndex = 0;
            // 
            // lblCurrentPwdLabel
            // 
            lblCurrentPwdLabel.Dock = DockStyle.Fill;
            lblCurrentPwdLabel.Location = new Point(3, 0);
            lblCurrentPwdLabel.Name = "lblCurrentPwdLabel";
            lblCurrentPwdLabel.Padding = new Padding(0, 0, 10, 0);
            lblCurrentPwdLabel.Size = new Size(227, 48);
            lblCurrentPwdLabel.TabIndex = 0;
            lblCurrentPwdLabel.Text = "Mật khẩu hiện tại";
            lblCurrentPwdLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtCurrentPassword
            // 
            txtCurrentPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtCurrentPassword.Location = new Point(233, 12);
            txtCurrentPassword.Margin = new Padding(0, 12, 0, 0);
            txtCurrentPassword.Name = "txtCurrentPassword";
            txtCurrentPassword.PasswordChar = '●';
            txtCurrentPassword.Size = new Size(523, 30);
            txtCurrentPassword.TabIndex = 1;
            // 
            // lblNewPwdLabel
            // 
            lblNewPwdLabel.Dock = DockStyle.Fill;
            lblNewPwdLabel.Location = new Point(3, 48);
            lblNewPwdLabel.Name = "lblNewPwdLabel";
            lblNewPwdLabel.Padding = new Padding(0, 0, 10, 0);
            lblNewPwdLabel.Size = new Size(227, 51);
            lblNewPwdLabel.TabIndex = 2;
            lblNewPwdLabel.Text = "Mật khẩu mới";
            lblNewPwdLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtNewPassword
            // 
            txtNewPassword.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtNewPassword.Location = new Point(233, 60);
            txtNewPassword.Margin = new Padding(0, 12, 0, 0);
            txtNewPassword.Name = "txtNewPassword";
            txtNewPassword.PasswordChar = '●';
            txtNewPassword.Size = new Size(523, 30);
            txtNewPassword.TabIndex = 3;
            // 
            // lblConfirmPwdLabel
            // 
            lblConfirmPwdLabel.Dock = DockStyle.Fill;
            lblConfirmPwdLabel.Location = new Point(3, 99);
            lblConfirmPwdLabel.Name = "lblConfirmPwdLabel";
            lblConfirmPwdLabel.Padding = new Padding(0, 0, 10, 0);
            lblConfirmPwdLabel.Size = new Size(227, 57);
            lblConfirmPwdLabel.TabIndex = 4;
            lblConfirmPwdLabel.Text = "Xác nhận mật khẩu mới";
            lblConfirmPwdLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtConfirmNewPwd
            // 
            txtConfirmNewPwd.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtConfirmNewPwd.Location = new Point(233, 111);
            txtConfirmNewPwd.Margin = new Padding(0, 12, 0, 0);
            txtConfirmNewPwd.Name = "txtConfirmNewPwd";
            txtConfirmNewPwd.PasswordChar = '●';
            txtConfirmNewPwd.Size = new Size(523, 30);
            txtConfirmNewPwd.TabIndex = 5;
            // 
            // btnChangePassword
            // 
            btnChangePassword.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnChangePassword.Location = new Point(596, 153);
            btnChangePassword.Margin = new Padding(0, 8, 0, 0);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Size = new Size(160, 36);
            btnChangePassword.TabIndex = 1;
            btnChangePassword.Text = "Đổi mật khẩu";
            btnChangePassword.UseVisualStyleBackColor = true;
            // 
            // grpPersonalInfo
            // 
            grpPersonalInfo.Controls.Add(tlpInfoOuter);
            grpPersonalInfo.Dock = DockStyle.Top;
            grpPersonalInfo.Location = new Point(0, 0);
            grpPersonalInfo.Margin = new Padding(0, 0, 0, 8);
            grpPersonalInfo.Name = "grpPersonalInfo";
            grpPersonalInfo.Padding = new Padding(10, 4, 10, 8);
            grpPersonalInfo.Size = new Size(776, 280);
            grpPersonalInfo.TabIndex = 2;
            grpPersonalInfo.TabStop = false;
            grpPersonalInfo.Text = "Thông tin cá nhân";
            // 
            // tlpInfoOuter
            // 
            tlpInfoOuter.ColumnCount = 1;
            tlpInfoOuter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpInfoOuter.Controls.Add(tlpFields, 0, 0);
            tlpInfoOuter.Controls.Add(btnSaveProfile, 0, 1);
            tlpInfoOuter.Dock = DockStyle.Fill;
            tlpInfoOuter.Location = new Point(10, 27);
            tlpInfoOuter.Margin = new Padding(0);
            tlpInfoOuter.Name = "tlpInfoOuter";
            tlpInfoOuter.RowCount = 2;
            tlpInfoOuter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpInfoOuter.RowStyles.Add(new RowStyle(SizeType.Absolute, 49F));
            tlpInfoOuter.Size = new Size(756, 245);
            tlpInfoOuter.TabIndex = 0;
            // 
            // tlpFields
            // 
            tlpFields.ColumnCount = 2;
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 231F));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFields.Controls.Add(lblUsernameLabel, 0, 0);
            tlpFields.Controls.Add(txtUsernameDisplay, 1, 0);
            tlpFields.Controls.Add(lblEmailLabel, 0, 1);
            tlpFields.Controls.Add(txtEmail, 1, 1);
            tlpFields.Controls.Add(lblPhoneLabel, 0, 2);
            tlpFields.Controls.Add(txtPhone, 1, 2);
            tlpFields.Controls.Add(lblDobLabel, 0, 3);
            tlpFields.Controls.Add(dtpDateOfBirth, 1, 3);
            tlpFields.Dock = DockStyle.Fill;
            tlpFields.Location = new Point(0, 0);
            tlpFields.Margin = new Padding(0);
            tlpFields.Name = "tlpFields";
            tlpFields.RowCount = 4;
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 49F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 49F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tlpFields.Size = new Size(756, 196);
            tlpFields.TabIndex = 0;
            // 
            // lblUsernameLabel
            // 
            lblUsernameLabel.Dock = DockStyle.Fill;
            lblUsernameLabel.Location = new Point(3, 0);
            lblUsernameLabel.Name = "lblUsernameLabel";
            lblUsernameLabel.Padding = new Padding(0, 0, 10, 0);
            lblUsernameLabel.Size = new Size(225, 49);
            lblUsernameLabel.TabIndex = 0;
            lblUsernameLabel.Text = "Tên đăng nhập";
            lblUsernameLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtUsernameDisplay
            // 
            txtUsernameDisplay.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtUsernameDisplay.Location = new Point(231, 12);
            txtUsernameDisplay.Margin = new Padding(0, 12, 0, 0);
            txtUsernameDisplay.Name = "txtUsernameDisplay";
            txtUsernameDisplay.ReadOnly = true;
            txtUsernameDisplay.Size = new Size(525, 30);
            txtUsernameDisplay.TabIndex = 1;
            // 
            // lblEmailLabel
            // 
            lblEmailLabel.Dock = DockStyle.Fill;
            lblEmailLabel.Location = new Point(3, 49);
            lblEmailLabel.Name = "lblEmailLabel";
            lblEmailLabel.Padding = new Padding(0, 0, 10, 0);
            lblEmailLabel.Size = new Size(225, 49);
            lblEmailLabel.TabIndex = 2;
            lblEmailLabel.Text = "Email";
            lblEmailLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtEmail
            // 
            txtEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.Location = new Point(231, 61);
            txtEmail.Margin = new Padding(0, 12, 0, 0);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(525, 30);
            txtEmail.TabIndex = 3;
            // 
            // lblPhoneLabel
            // 
            lblPhoneLabel.Dock = DockStyle.Fill;
            lblPhoneLabel.Location = new Point(3, 98);
            lblPhoneLabel.Name = "lblPhoneLabel";
            lblPhoneLabel.Padding = new Padding(0, 0, 10, 0);
            lblPhoneLabel.Size = new Size(225, 52);
            lblPhoneLabel.TabIndex = 4;
            lblPhoneLabel.Text = "Số điện thoại";
            lblPhoneLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // txtPhone
            // 
            txtPhone.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtPhone.Location = new Point(231, 110);
            txtPhone.Margin = new Padding(0, 12, 0, 0);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(525, 30);
            txtPhone.TabIndex = 5;
            // 
            // lblDobLabel
            // 
            lblDobLabel.Dock = DockStyle.Fill;
            lblDobLabel.Location = new Point(3, 150);
            lblDobLabel.Name = "lblDobLabel";
            lblDobLabel.Padding = new Padding(0, 0, 10, 0);
            lblDobLabel.Size = new Size(225, 58);
            lblDobLabel.TabIndex = 6;
            lblDobLabel.Text = "Ngày sinh";
            lblDobLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // dtpDateOfBirth
            // 
            dtpDateOfBirth.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dtpDateOfBirth.Format = DateTimePickerFormat.Short;
            dtpDateOfBirth.Location = new Point(231, 162);
            dtpDateOfBirth.Margin = new Padding(0, 12, 0, 0);
            dtpDateOfBirth.Name = "dtpDateOfBirth";
            dtpDateOfBirth.Size = new Size(525, 30);
            dtpDateOfBirth.TabIndex = 7;
            // 
            // btnSaveProfile
            // 
            btnSaveProfile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveProfile.Location = new Point(596, 204);
            btnSaveProfile.Margin = new Padding(0, 8, 0, 0);
            btnSaveProfile.Name = "btnSaveProfile";
            btnSaveProfile.Size = new Size(160, 36);
            btnSaveProfile.TabIndex = 1;
            btnSaveProfile.Text = "Lưu thông tin";
            btnSaveProfile.UseVisualStyleBackColor = true;
            // 
            // tabPageSettings
            // 
            tabPageSettings.Controls.Add(tlpSettings);
            tabPageSettings.Location = new Point(4, 38);
            tabPageSettings.Name = "tabPageSettings";
            tabPageSettings.Padding = new Padding(10);
            tabPageSettings.Size = new Size(1012, 658);
            tabPageSettings.TabIndex = 1;
            tabPageSettings.Text = "  Cài đặt ứng dụng  ";
            tabPageSettings.UseVisualStyleBackColor = true;
            // 
            // tlpSettings
            // 
            tlpSettings.ColumnCount = 1;
            tlpSettings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSettings.Controls.Add(grpTheme, 0, 0);
            tlpSettings.Controls.Add(grpCurrency, 0, 1);
            tlpSettings.Controls.Add(grpNotifications, 0, 2);
            tlpSettings.Controls.Add(grpBackup, 0, 3);
            tlpSettings.Controls.Add(grpSystemInfo, 0, 4);
            tlpSettings.Dock = DockStyle.Fill;
            tlpSettings.Location = new Point(10, 10);
            tlpSettings.Margin = new Padding(0);
            tlpSettings.Name = "tlpSettings";
            tlpSettings.RowCount = 5;
            tlpSettings.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
            tlpSettings.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
            tlpSettings.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));
            tlpSettings.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpSettings.RowStyles.Add(new RowStyle(SizeType.Absolute, 110F));
            tlpSettings.Size = new Size(992, 638);
            tlpSettings.TabIndex = 0;
            // 
            // grpTheme
            // 
            grpTheme.Controls.Add(tlpTheme);
            grpTheme.Dock = DockStyle.Fill;
            grpTheme.Location = new Point(0, 0);
            grpTheme.Margin = new Padding(0, 0, 0, 6);
            grpTheme.Name = "grpTheme";
            grpTheme.Padding = new Padding(12, 2, 12, 6);
            grpTheme.Size = new Size(992, 82);
            grpTheme.TabIndex = 0;
            grpTheme.TabStop = false;
            grpTheme.Text = "Giao diện";
            // 
            // tlpTheme
            // 
            tlpTheme.ColumnCount = 3;
            tlpTheme.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTheme.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tlpTheme.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            tlpTheme.Controls.Add(lblThemeLabel, 0, 0);
            tlpTheme.Controls.Add(tglTheme, 1, 0);
            tlpTheme.Controls.Add(lblThemeValue, 2, 0);
            tlpTheme.Dock = DockStyle.Fill;
            tlpTheme.Location = new Point(12, 25);
            tlpTheme.Margin = new Padding(0);
            tlpTheme.Name = "tlpTheme";
            tlpTheme.RowCount = 1;
            tlpTheme.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTheme.Size = new Size(968, 51);
            tlpTheme.TabIndex = 0;
            // 
            // lblThemeLabel
            // 
            lblThemeLabel.Dock = DockStyle.Fill;
            lblThemeLabel.Font = new Font("Segoe UI", 10F);
            lblThemeLabel.Location = new Point(3, 0);
            lblThemeLabel.Name = "lblThemeLabel";
            lblThemeLabel.Size = new Size(772, 51);
            lblThemeLabel.TabIndex = 0;
            lblThemeLabel.Text = "Chế độ tối";
            lblThemeLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tglTheme
            // 
            tglTheme.Checked = false;
            tglTheme.Location = new Point(782, 12);
            tglTheme.Margin = new Padding(4, 12, 4, 0);
            tglTheme.Name = "tglTheme";
            tglTheme.Size = new Size(80, 36);
            tglTheme.TabIndex = 1;
            // 
            // lblThemeValue
            // 
            lblThemeValue.Dock = DockStyle.Fill;
            lblThemeValue.Font = new Font("Segoe UI", 9F);
            lblThemeValue.Location = new Point(871, 0);
            lblThemeValue.Name = "lblThemeValue";
            lblThemeValue.Size = new Size(94, 51);
            lblThemeValue.TabIndex = 2;
            lblThemeValue.Text = "Sáng";
            lblThemeValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // grpCurrency
            // 
            grpCurrency.Controls.Add(tlpCurrency);
            grpCurrency.Dock = DockStyle.Fill;
            grpCurrency.Location = new Point(0, 88);
            grpCurrency.Margin = new Padding(0, 0, 0, 6);
            grpCurrency.Name = "grpCurrency";
            grpCurrency.Padding = new Padding(12, 2, 12, 6);
            grpCurrency.Size = new Size(992, 82);
            grpCurrency.TabIndex = 1;
            grpCurrency.TabStop = false;
            grpCurrency.Text = "Tiền tệ mặc định";
            // 
            // tlpCurrency
            // 
            tlpCurrency.ColumnCount = 3;
            tlpCurrency.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCurrency.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            tlpCurrency.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            tlpCurrency.Controls.Add(lblCurrencyLabel, 0, 0);
            tlpCurrency.Controls.Add(cmbDefaultCurrency, 1, 0);
            tlpCurrency.Controls.Add(btnSaveCurrency, 2, 0);
            tlpCurrency.Dock = DockStyle.Fill;
            tlpCurrency.Location = new Point(12, 25);
            tlpCurrency.Margin = new Padding(0);
            tlpCurrency.Name = "tlpCurrency";
            tlpCurrency.RowCount = 1;
            tlpCurrency.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCurrency.Size = new Size(968, 51);
            tlpCurrency.TabIndex = 0;
            // 
            // lblCurrencyLabel
            // 
            lblCurrencyLabel.Dock = DockStyle.Fill;
            lblCurrencyLabel.Font = new Font("Segoe UI", 10F);
            lblCurrencyLabel.Location = new Point(3, 0);
            lblCurrencyLabel.Name = "lblCurrencyLabel";
            lblCurrencyLabel.Size = new Size(742, 51);
            lblCurrencyLabel.TabIndex = 0;
            lblCurrencyLabel.Text = "Đơn vị tiền tệ";
            lblCurrencyLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbDefaultCurrency
            // 
            cmbDefaultCurrency.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            cmbDefaultCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDefaultCurrency.FormattingEnabled = true;
            cmbDefaultCurrency.Items.AddRange(new object[] { "VND", "USD" });
            cmbDefaultCurrency.Location = new Point(758, 16);
            cmbDefaultCurrency.Margin = new Padding(0, 16, 6, 0);
            cmbDefaultCurrency.Name = "cmbDefaultCurrency";
            cmbDefaultCurrency.Size = new Size(114, 31);
            cmbDefaultCurrency.TabIndex = 1;
            // 
            // btnSaveCurrency
            // 
            btnSaveCurrency.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            btnSaveCurrency.Location = new Point(878, 16);
            btnSaveCurrency.Margin = new Padding(0, 16, 0, 0);
            btnSaveCurrency.Name = "btnSaveCurrency";
            btnSaveCurrency.Size = new Size(90, 30);
            btnSaveCurrency.TabIndex = 2;
            btnSaveCurrency.Text = "Lưu";
            btnSaveCurrency.UseVisualStyleBackColor = true;
            // 
            // grpNotifications
            // 
            grpNotifications.Controls.Add(tlpNotifications);
            grpNotifications.Dock = DockStyle.Fill;
            grpNotifications.Location = new Point(0, 176);
            grpNotifications.Margin = new Padding(0, 0, 0, 6);
            grpNotifications.Name = "grpNotifications";
            grpNotifications.Padding = new Padding(12, 2, 12, 6);
            grpNotifications.Size = new Size(992, 74);
            grpNotifications.TabIndex = 2;
            grpNotifications.TabStop = false;
            grpNotifications.Text = "Thông báo";
            // 
            // tlpNotifications
            // 
            tlpNotifications.ColumnCount = 1;
            tlpNotifications.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpNotifications.Controls.Add(chkNotifications, 0, 0);
            tlpNotifications.Dock = DockStyle.Fill;
            tlpNotifications.Location = new Point(12, 25);
            tlpNotifications.Margin = new Padding(0);
            tlpNotifications.Name = "tlpNotifications";
            tlpNotifications.RowCount = 1;
            tlpNotifications.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpNotifications.Size = new Size(968, 43);
            tlpNotifications.TabIndex = 0;
            // 
            // chkNotifications
            // 
            chkNotifications.Dock = DockStyle.Fill;
            chkNotifications.Font = new Font("Segoe UI", 10F);
            chkNotifications.Location = new Point(3, 3);
            chkNotifications.Name = "chkNotifications";
            chkNotifications.Size = new Size(962, 37);
            chkNotifications.TabIndex = 0;
            chkNotifications.Text = "Bật thông báo ngân sách";
            // 
            // grpBackup
            // 
            grpBackup.Controls.Add(tlpBackup);
            grpBackup.Dock = DockStyle.Fill;
            grpBackup.Location = new Point(0, 256);
            grpBackup.Margin = new Padding(0, 0, 0, 6);
            grpBackup.Name = "grpBackup";
            grpBackup.Padding = new Padding(12, 2, 12, 6);
            grpBackup.Size = new Size(992, 266);
            grpBackup.TabIndex = 3;
            grpBackup.TabStop = false;
            grpBackup.Text = "Quản lý dữ liệu";
            // 
            // tlpBackup
            // 
            tlpBackup.ColumnCount = 3;
            tlpBackup.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBackup.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 259F));
            tlpBackup.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tlpBackup.Controls.Add(lblBackupLabel, 0, 0);
            tlpBackup.Controls.Add(btnBackupDB, 1, 0);
            tlpBackup.Controls.Add(lblDangerSettingsLabel, 0, 1);
            tlpBackup.Controls.Add(btnClearData, 1, 1);
            tlpBackup.Controls.Add(btnClearCache, 2, 1);
            tlpBackup.Dock = DockStyle.Fill;
            tlpBackup.Location = new Point(12, 25);
            tlpBackup.Margin = new Padding(0);
            tlpBackup.Name = "tlpBackup";
            tlpBackup.RowCount = 3;
            tlpBackup.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpBackup.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpBackup.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBackup.Size = new Size(968, 235);
            tlpBackup.TabIndex = 0;
            // 
            // lblBackupLabel
            // 
            lblBackupLabel.Dock = DockStyle.Fill;
            lblBackupLabel.Font = new Font("Segoe UI", 9F);
            lblBackupLabel.Location = new Point(3, 0);
            lblBackupLabel.Name = "lblBackupLabel";
            lblBackupLabel.Size = new Size(593, 56);
            lblBackupLabel.TabIndex = 0;
            lblBackupLabel.Text = "Sao lưu toàn bộ cơ sở dữ liệu ra file .bak";
            lblBackupLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnBackupDB
            // 
            btnBackupDB.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnBackupDB.Location = new Point(607, 10);
            btnBackupDB.Margin = new Padding(8, 10, 8, 10);
            btnBackupDB.Name = "btnBackupDB";
            btnBackupDB.Size = new Size(243, 36);
            btnBackupDB.TabIndex = 1;
            btnBackupDB.Text = "💾 Sao lưu ngay";
            btnBackupDB.UseVisualStyleBackColor = true;
            // 
            // lblDangerSettingsLabel
            // 
            lblDangerSettingsLabel.Dock = DockStyle.Fill;
            lblDangerSettingsLabel.Font = new Font("Segoe UI", 9F);
            lblDangerSettingsLabel.Location = new Point(3, 56);
            lblDangerSettingsLabel.Name = "lblDangerSettingsLabel";
            lblDangerSettingsLabel.Size = new Size(593, 56);
            lblDangerSettingsLabel.TabIndex = 2;
            lblDangerSettingsLabel.Text = "Xóa toàn bộ dữ liệu hoặc cache ứng dụng";
            lblDangerSettingsLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnClearData
            // 
            btnClearData.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnClearData.Location = new Point(607, 66);
            btnClearData.Margin = new Padding(8, 10, 8, 10);
            btnClearData.Name = "btnClearData";
            btnClearData.Size = new Size(243, 36);
            btnClearData.TabIndex = 3;
            btnClearData.Text = "⚠ Xóa tất cả dữ liệu";
            btnClearData.UseVisualStyleBackColor = true;
            // 
            // btnClearCache
            // 
            btnClearCache.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            btnClearCache.Location = new Point(858, 66);
            btnClearCache.Margin = new Padding(0, 10, 0, 10);
            btnClearCache.Name = "btnClearCache";
            btnClearCache.Size = new Size(110, 36);
            btnClearCache.TabIndex = 4;
            btnClearCache.Text = "Xóa cache";
            btnClearCache.UseVisualStyleBackColor = true;
            // 
            // grpSystemInfo
            // 
            grpSystemInfo.Controls.Add(tlpSystemInfo);
            grpSystemInfo.Dock = DockStyle.Fill;
            grpSystemInfo.Location = new Point(0, 528);
            grpSystemInfo.Margin = new Padding(0);
            grpSystemInfo.Name = "grpSystemInfo";
            grpSystemInfo.Padding = new Padding(12, 4, 12, 8);
            grpSystemInfo.Size = new Size(992, 110);
            grpSystemInfo.TabIndex = 4;
            grpSystemInfo.TabStop = false;
            grpSystemInfo.Text = "Thông tin hệ thống";
            // 
            // tlpSystemInfo
            // 
            tlpSystemInfo.ColumnCount = 2;
            tlpSystemInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220F));
            tlpSystemInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSystemInfo.Controls.Add(lblVersionTitle, 0, 0);
            tlpSystemInfo.Controls.Add(lblVersionValue, 1, 0);
            tlpSystemInfo.Controls.Add(lblUserIdTitle, 0, 1);
            tlpSystemInfo.Controls.Add(lblUserIdValue, 1, 1);
            tlpSystemInfo.Dock = DockStyle.Fill;
            tlpSystemInfo.Location = new Point(12, 27);
            tlpSystemInfo.Margin = new Padding(0);
            tlpSystemInfo.Name = "tlpSystemInfo";
            tlpSystemInfo.RowCount = 2;
            tlpSystemInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpSystemInfo.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpSystemInfo.Size = new Size(968, 75);
            tlpSystemInfo.TabIndex = 0;
            // 
            // lblVersionTitle
            // 
            lblVersionTitle.Dock = DockStyle.Fill;
            lblVersionTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblVersionTitle.Location = new Point(3, 0);
            lblVersionTitle.Name = "lblVersionTitle";
            lblVersionTitle.Size = new Size(214, 37);
            lblVersionTitle.TabIndex = 0;
            lblVersionTitle.Text = "Phiên bản ứng dụng";
            lblVersionTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblVersionValue
            // 
            lblVersionValue.Dock = DockStyle.Fill;
            lblVersionValue.Font = new Font("Segoe UI", 10F);
            lblVersionValue.Location = new Point(223, 0);
            lblVersionValue.Name = "lblVersionValue";
            lblVersionValue.Size = new Size(742, 37);
            lblVersionValue.TabIndex = 1;
            lblVersionValue.Text = "1.0.0";
            lblVersionValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblUserIdTitle
            // 
            lblUserIdTitle.Dock = DockStyle.Fill;
            lblUserIdTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblUserIdTitle.Location = new Point(3, 37);
            lblUserIdTitle.Name = "lblUserIdTitle";
            lblUserIdTitle.Size = new Size(214, 38);
            lblUserIdTitle.TabIndex = 2;
            lblUserIdTitle.Text = "User ID";
            lblUserIdTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblUserIdValue
            // 
            lblUserIdValue.Dock = DockStyle.Fill;
            lblUserIdValue.Font = new Font("Segoe UI", 10F);
            lblUserIdValue.Location = new Point(223, 37);
            lblUserIdValue.Name = "lblUserIdValue";
            lblUserIdValue.Size = new Size(742, 38);
            lblUserIdValue.TabIndex = 3;
            lblUserIdValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ProfileControl
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tlpRoot);
            Font = new Font("Segoe UI", 9.5F);
            Name = "ProfileControl";
            Size = new Size(1020, 700);
            tlpRoot.ResumeLayout(false);
            tabMain.ResumeLayout(false);
            tabPageProfile.ResumeLayout(false);
            tlpProfile.ResumeLayout(false);
            grpAvatarInfo.ResumeLayout(false);
            tlpAvatarInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picAvatar).EndInit();
            pnlProfileRight.ResumeLayout(false);
            grpDangerZone.ResumeLayout(false);
            tlpDangerZone.ResumeLayout(false);
            grpPasswordChange.ResumeLayout(false);
            tlpPwdOuter.ResumeLayout(false);
            tlpPwdFields.ResumeLayout(false);
            tlpPwdFields.PerformLayout();
            grpPersonalInfo.ResumeLayout(false);
            tlpInfoOuter.ResumeLayout(false);
            tlpFields.ResumeLayout(false);
            tlpFields.PerformLayout();
            tabPageSettings.ResumeLayout(false);
            tlpSettings.ResumeLayout(false);
            grpTheme.ResumeLayout(false);
            tlpTheme.ResumeLayout(false);
            grpCurrency.ResumeLayout(false);
            tlpCurrency.ResumeLayout(false);
            grpNotifications.ResumeLayout(false);
            tlpNotifications.ResumeLayout(false);
            grpBackup.ResumeLayout(false);
            tlpBackup.ResumeLayout(false);
            grpSystemInfo.ResumeLayout(false);
            tlpSystemInfo.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        // ── Root ────────────────────────────────────────────────────────
        private TableLayoutPanel tlpRoot;
        private TabControl tabMain;
        private TabPage tabPageProfile;
        private TabPage tabPageSettings;
        // Tab 1
        private TableLayoutPanel tlpProfile;
        private GroupBox grpAvatarInfo;
        private TableLayoutPanel tlpAvatarInfo;
        private PictureBox picAvatar;
        private Label  lblDisplayName;
        private Label  lblCreatedAt;
        private Button btnUploadAvatar;
        private Panel  pnlProfileRight;
        private GroupBox grpPersonalInfo;
        private TableLayoutPanel tlpInfoOuter;
        private TableLayoutPanel tlpFields;
        private Label   lblUsernameLabel;
        private TextBox txtUsernameDisplay;
        private Label   lblEmailLabel;
        private TextBox txtEmail;
        private Label   lblPhoneLabel;
        private TextBox txtPhone;
        private Label   lblDobLabel;
        private DateTimePicker dtpDateOfBirth;
        private Button  btnSaveProfile;
        private GroupBox grpPasswordChange;
        private TableLayoutPanel tlpPwdOuter;
        private TableLayoutPanel tlpPwdFields;
        private Label   lblCurrentPwdLabel;
        private TextBox txtCurrentPassword;
        private Label   lblNewPwdLabel;
        private TextBox txtNewPassword;
        private Label   lblConfirmPwdLabel;
        private TextBox txtConfirmNewPwd;
        private Button  btnChangePassword;
        private GroupBox grpDangerZone;
        private TableLayoutPanel tlpDangerZone;
        private Label  lblDangerLabel;
        private Button btnDeleteAccount;
        // Tab 2
        private TableLayoutPanel tlpSettings;
        private GroupBox grpTheme;
        private TableLayoutPanel tlpTheme;
        private Label lblThemeLabel;
        private PersonalFinanceApp.Helpers.UIEffects.Advanced.ThemeToggleSwitch tglTheme;
        private Label lblThemeValue;
        private GroupBox grpCurrency;
        private TableLayoutPanel tlpCurrency;
        private Label   lblCurrencyLabel;
        private ComboBox cmbDefaultCurrency;
        private Button  btnSaveCurrency;
        private GroupBox grpNotifications;
        private TableLayoutPanel tlpNotifications;
        private CheckBox chkNotifications;
        private GroupBox grpBackup;
        private TableLayoutPanel tlpBackup;
        private Label  lblBackupLabel;
        private Label  lblDangerSettingsLabel;
        private Button btnClearData;
        private Button btnClearCache;
        private Button btnBackupDB;
        private GroupBox grpSystemInfo;
        private TableLayoutPanel tlpSystemInfo;
        private Label lblVersionTitle;
        private Label lblVersionValue;
        private Label lblUserIdTitle;
        private Label lblUserIdValue;
    }
}
