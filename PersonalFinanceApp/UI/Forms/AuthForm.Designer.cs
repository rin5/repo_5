namespace PersonalFinanceApp.UI.Forms
{
    partial class AuthForm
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
            // ── Instantiate all controls ────────────────────────────────
            pnlMain     = new Panel();
            pnlLogin    = new Panel();
            pnlRegister = new Panel();
            pnlSlide    = new SlidePanel();

            // Login controls
            lblBrand      = new Label();
            lblLoginTitle = new Label();
            rndUser       = new RoundedTextBox();
            rndPass       = new RoundedTextBox();
            btnLogin      = new TechButton();
            lblLoginError = new Label();

            // Register controls
            lblRegTitle    = new Label();
            rndRegUser     = new RoundedTextBox();
            lblErrRegUser  = new Label();
            rndRegPass     = new RoundedTextBox();
            lblErrRegPass  = new Label();
            rndRegConf     = new RoundedTextBox();
            lblErrRegConf  = new Label();
            rndRegEmail    = new RoundedTextBox();
            lblErrRegEmail = new Label();
            btnRegister    = new TechButton();
            lblRegError    = new Label();

            // Slide panel controls
            lblSlideGreet  = new Label();
            lblSlideDesc   = new Label();
            btnSlideSwitch = new Button();

            // Suspend layouts
            pnlMain.SuspendLayout();
            pnlLogin.SuspendLayout();
            pnlRegister.SuspendLayout();
            pnlSlide.SuspendLayout();
            SuspendLayout();

            // ════════════════════════════════════════════════════════════
            // pnlMain  — the glassmorphism dark card
            // ════════════════════════════════════════════════════════════
            // IMPORTANT: pnlSlide added LAST so it is on top (highest z-order)
            pnlMain.Controls.Add(pnlLogin);
            pnlMain.Controls.Add(pnlRegister);
            pnlMain.Controls.Add(pnlSlide);
            pnlMain.BackColor = Color.FromArgb(30, 30, 46); // dark base so TechButton's transparent corners composite correctly
            pnlMain.Location  = new Point(30, 30);
            pnlMain.Margin    = new Padding(0);
            pnlMain.Padding   = new Padding(0);
            pnlMain.Name      = "pnlMain";
            pnlMain.Size      = new Size(800, 480);
            pnlMain.TabIndex  = 0;

            // ════════════════════════════════════════════════════════════
            // pnlLogin  — login form (left half, behind slide in reg mode)
            // ════════════════════════════════════════════════════════════
            pnlLogin.Controls.Add(lblBrand);
            pnlLogin.Controls.Add(lblLoginTitle);
            pnlLogin.Controls.Add(rndUser);
            pnlLogin.Controls.Add(rndPass);
            pnlLogin.Controls.Add(btnLogin);
            pnlLogin.Controls.Add(lblLoginError);
            pnlLogin.BackColor = Color.Transparent;
            pnlLogin.Location  = new Point(0, 0);
            pnlLogin.Margin    = new Padding(0);
            pnlLogin.Padding   = new Padding(0);
            pnlLogin.Name      = "pnlLogin";
            pnlLogin.Size      = new Size(400, 480);
            pnlLogin.TabIndex  = 0;

            // lblBrand
            lblBrand.AutoSize  = false;
            lblBrand.Font      = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBrand.Location  = new Point(36, 26);
            lblBrand.Name      = "lblBrand";
            lblBrand.Size      = new Size(328, 32);
            lblBrand.TabIndex  = 0;
            lblBrand.Text      = "💰 Personal Finance";

            // lblLoginTitle
            lblLoginTitle.AutoSize  = false;
            lblLoginTitle.Font      = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblLoginTitle.Location  = new Point(36, 70);
            lblLoginTitle.Name      = "lblLoginTitle";
            lblLoginTitle.Size      = new Size(328, 52);
            lblLoginTitle.TabIndex  = 1;
            lblLoginTitle.Text      = "Đăng nhập";

            // rndUser — username input, same location/size as former pnlWrapUser
            rndUser.Font      = new Font("Segoe UI", 11F);
            rndUser.Location  = new Point(36, 148);
            rndUser.MaxLength = 50;
            rndUser.Name      = "rndUser";
            rndUser.Size      = new Size(328, 44);
            rndUser.TabIndex  = 2;

            // rndPass — password input, same location/size as former pnlWrapPass
            rndPass.Font         = new Font("Segoe UI", 11F);
            rndPass.Location     = new Point(36, 210);
            rndPass.MaxLength    = 100;
            rndPass.Name         = "rndPass";
            rndPass.PasswordChar = '●';
            rndPass.Size         = new Size(328, 44);
            rndPass.TabIndex     = 3;

            // btnLogin — TechButton handles FlatStyle, BorderSize, Cursor, BackColor
            btnLogin.Font     = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogin.Location = new Point(36, 276);
            btnLogin.Name     = "btnLogin";
            btnLogin.Size     = new Size(328, 48);
            btnLogin.TabIndex = 4;
            btnLogin.Text     = "Đăng nhập";

            // lblLoginError
            lblLoginError.AutoSize  = false;
            lblLoginError.Font      = new Font("Segoe UI", 9F);
            lblLoginError.Location  = new Point(36, 334);
            lblLoginError.Name      = "lblLoginError";
            lblLoginError.Size      = new Size(328, 36);
            lblLoginError.TabIndex  = 5;
            lblLoginError.TextAlign = ContentAlignment.MiddleCenter;
            lblLoginError.Visible   = false;

            // ════════════════════════════════════════════════════════════
            // pnlRegister  — register form (right half, visible in reg mode)
            // ════════════════════════════════════════════════════════════
            pnlRegister.Controls.Add(lblRegTitle);
            pnlRegister.Controls.Add(rndRegUser);
            pnlRegister.Controls.Add(lblErrRegUser);
            pnlRegister.Controls.Add(rndRegPass);
            pnlRegister.Controls.Add(lblErrRegPass);
            pnlRegister.Controls.Add(rndRegConf);
            pnlRegister.Controls.Add(lblErrRegConf);
            pnlRegister.Controls.Add(rndRegEmail);
            pnlRegister.Controls.Add(lblErrRegEmail);
            pnlRegister.Controls.Add(btnRegister);
            pnlRegister.Controls.Add(lblRegError);
            pnlRegister.BackColor = Color.Transparent;
            pnlRegister.Location  = new Point(400, 0);
            pnlRegister.Margin    = new Padding(0);
            pnlRegister.Padding   = new Padding(0);
            pnlRegister.Name      = "pnlRegister";
            pnlRegister.Size      = new Size(400, 480);
            pnlRegister.TabIndex  = 1;

            // lblRegTitle
            lblRegTitle.AutoSize  = false;
            lblRegTitle.Font      = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblRegTitle.Location  = new Point(20, 18);
            lblRegTitle.Name      = "lblRegTitle";
            lblRegTitle.Size      = new Size(360, 52);
            lblRegTitle.TabIndex  = 0;
            lblRegTitle.Text      = "Tạo tài khoản";

            // rndRegUser
            rndRegUser.Font      = new Font("Segoe UI", 10.5F);
            rndRegUser.Location  = new Point(20, 78);
            rndRegUser.MaxLength = 50;
            rndRegUser.Name      = "rndRegUser";
            rndRegUser.Size      = new Size(360, 38);
            rndRegUser.TabIndex  = 1;

            // lblErrRegUser
            lblErrRegUser.AutoSize  = false;
            lblErrRegUser.Font      = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblErrRegUser.Location  = new Point(20, 118);
            lblErrRegUser.Name      = "lblErrRegUser";
            lblErrRegUser.Size      = new Size(360, 16);
            lblErrRegUser.TabIndex  = 2;
            lblErrRegUser.Visible   = false;

            // rndRegPass
            rndRegPass.Font         = new Font("Segoe UI", 10.5F);
            rndRegPass.Location     = new Point(20, 136);
            rndRegPass.MaxLength    = 100;
            rndRegPass.Name         = "rndRegPass";
            rndRegPass.PasswordChar = '●';
            rndRegPass.Size         = new Size(360, 38);
            rndRegPass.TabIndex     = 3;

            // lblErrRegPass
            lblErrRegPass.AutoSize  = false;
            lblErrRegPass.Font      = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblErrRegPass.Location  = new Point(20, 176);
            lblErrRegPass.Name      = "lblErrRegPass";
            lblErrRegPass.Size      = new Size(360, 16);
            lblErrRegPass.TabIndex  = 4;
            lblErrRegPass.Visible   = false;

            // rndRegConf
            rndRegConf.Font         = new Font("Segoe UI", 10.5F);
            rndRegConf.Location     = new Point(20, 194);
            rndRegConf.MaxLength    = 100;
            rndRegConf.Name         = "rndRegConf";
            rndRegConf.PasswordChar = '●';
            rndRegConf.Size         = new Size(360, 38);
            rndRegConf.TabIndex     = 5;

            // lblErrRegConf
            lblErrRegConf.AutoSize  = false;
            lblErrRegConf.Font      = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblErrRegConf.Location  = new Point(20, 234);
            lblErrRegConf.Name      = "lblErrRegConf";
            lblErrRegConf.Size      = new Size(360, 16);
            lblErrRegConf.TabIndex  = 6;
            lblErrRegConf.Visible   = false;

            // rndRegEmail
            rndRegEmail.Font      = new Font("Segoe UI", 10.5F);
            rndRegEmail.Location  = new Point(20, 252);
            rndRegEmail.MaxLength = 200;
            rndRegEmail.Name      = "rndRegEmail";
            rndRegEmail.Size      = new Size(360, 38);
            rndRegEmail.TabIndex  = 7;

            // lblErrRegEmail
            lblErrRegEmail.AutoSize  = false;
            lblErrRegEmail.Font      = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblErrRegEmail.Location  = new Point(20, 292);
            lblErrRegEmail.Name      = "lblErrRegEmail";
            lblErrRegEmail.Size      = new Size(360, 16);
            lblErrRegEmail.TabIndex  = 8;
            lblErrRegEmail.Visible   = false;

            // btnRegister — TechButton handles FlatStyle, BorderSize, Cursor, BackColor
            btnRegister.Font     = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRegister.Location = new Point(20, 314);
            btnRegister.Name     = "btnRegister";
            btnRegister.Size     = new Size(360, 46);
            btnRegister.TabIndex = 9;
            btnRegister.Text     = "Tạo tài khoản";

            // lblRegError
            lblRegError.AutoSize  = false;
            lblRegError.Font      = new Font("Segoe UI", 9F);
            lblRegError.Location  = new Point(20, 366);
            lblRegError.Name      = "lblRegError";
            lblRegError.Size      = new Size(360, 28);
            lblRegError.TabIndex  = 10;
            lblRegError.TextAlign = ContentAlignment.MiddleCenter;
            lblRegError.Visible   = false;

            // ════════════════════════════════════════════════════════════
            // pnlSlide  — custom SlidePanel with background image, slides
            // ════════════════════════════════════════════════════════════
            pnlSlide.Controls.Add(lblSlideGreet);
            pnlSlide.Controls.Add(lblSlideDesc);
            pnlSlide.Controls.Add(btnSlideSwitch);
            pnlSlide.Location = new Point(400, 0);
            pnlSlide.Margin   = new Padding(0);
            pnlSlide.Padding  = new Padding(0);
            pnlSlide.Name     = "pnlSlide";
            pnlSlide.Size     = new Size(400, 480);
            pnlSlide.TabIndex = 2;

            // lblSlideGreet
            // Height increased from 58→82: at 22pt Bold, Segoe UI line height ≈ 30px.
            // EnableTextShadow uses WordBreak, so long strings like "Welcome back!"
            // wrap to 2 lines (≈60px) — 58px clipped the second line. 82px gives headroom.
            lblSlideGreet.AutoSize  = false;
            lblSlideGreet.BackColor = Color.Transparent;
            lblSlideGreet.Font      = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblSlideGreet.ForeColor = Color.White;
            lblSlideGreet.Location  = new Point(20, 118);
            lblSlideGreet.Name      = "lblSlideGreet";
            lblSlideGreet.Size      = new Size(360, 82);
            lblSlideGreet.TabIndex  = 0;
            lblSlideGreet.Text      = "No account yet?";
            lblSlideGreet.TextAlign = ContentAlignment.MiddleCenter;

            // lblSlideDesc — shifted down 22px to clear the taller greeting label
            lblSlideDesc.AutoSize  = false;
            lblSlideDesc.BackColor = Color.Transparent;
            lblSlideDesc.Font      = new Font("Segoe UI", 11F);
            lblSlideDesc.ForeColor = Color.FromArgb(220, 255, 255, 255);
            lblSlideDesc.Location  = new Point(20, 210);
            lblSlideDesc.Name      = "lblSlideDesc";
            lblSlideDesc.Size      = new Size(360, 74);
            lblSlideDesc.TabIndex  = 1;
            lblSlideDesc.Text      = "Tạo tài khoản để bắt đầu\nquản lý tài chính cá nhân\nmột cách thông minh.";
            lblSlideDesc.TextAlign = ContentAlignment.TopCenter;

            // btnSlideSwitch — ghost outline button, shifted down 10px
            btnSlideSwitch.BackColor = Color.Transparent;
            btnSlideSwitch.Cursor    = Cursors.Hand;
            btnSlideSwitch.FlatStyle = FlatStyle.Flat;
            btnSlideSwitch.FlatAppearance.BorderColor        = Color.FromArgb(200, 255, 255, 255);
            btnSlideSwitch.FlatAppearance.BorderSize         = 2;
            btnSlideSwitch.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 255, 255, 255);
            btnSlideSwitch.FlatAppearance.MouseDownBackColor = Color.FromArgb(70, 255, 255, 255);
            btnSlideSwitch.Font      = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnSlideSwitch.ForeColor = Color.White;
            btnSlideSwitch.Location  = new Point(60, 316);
            btnSlideSwitch.Name      = "btnSlideSwitch";
            btnSlideSwitch.Size      = new Size(280, 46);
            btnSlideSwitch.TabIndex  = 2;
            btnSlideSwitch.Text      = "Đăng ký ngay →";
            btnSlideSwitch.UseVisualStyleBackColor = false;

            // ════════════════════════════════════════════════════════════
            // AuthForm
            // ════════════════════════════════════════════════════════════
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode       = AutoScaleMode.Font;
            ClientSize          = new Size(860, 540);
            Controls.Add(pnlMain);
            DoubleBuffered  = true;
            Font            = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox     = false;
            Name            = "AuthForm";
            StartPosition   = FormStartPosition.CenterScreen;
            Text            = "Personal Finance — Đăng nhập";

            // Resume layouts
            pnlLogin.ResumeLayout(false);
            pnlRegister.ResumeLayout(false);
            pnlSlide.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        // Fields
        private Panel      pnlMain;
        private Panel      pnlLogin;
        private Panel      pnlRegister;
        private SlidePanel pnlSlide;
        // Login controls
        private Label          lblBrand;
        private Label          lblLoginTitle;
        private RoundedTextBox rndUser;
        private RoundedTextBox rndPass;
        private TechButton     btnLogin;
        private Label          lblLoginError;
        // Register controls
        private Label          lblRegTitle;
        private RoundedTextBox rndRegUser;
        private Label          lblErrRegUser;
        private RoundedTextBox rndRegPass;
        private Label          lblErrRegPass;
        private RoundedTextBox rndRegConf;
        private Label          lblErrRegConf;
        private RoundedTextBox rndRegEmail;
        private Label          lblErrRegEmail;
        private TechButton     btnRegister;
        private Label          lblRegError;
        // Slide panel controls
        private Label  lblSlideGreet;
        private Label  lblSlideDesc;
        private Button btnSlideSwitch;
    }
}
