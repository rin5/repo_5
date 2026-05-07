using System.Drawing.Drawing2D;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.Helpers;
using PersonalFinanceApp.Helpers.UIEffects;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;
using PersonalFinanceApp.Services;

namespace PersonalFinanceApp.UI.Forms
{
    public partial class AuthForm : Form
    {
        private readonly AuthService _authService = new();

        // ── Animation state ────────────────────────────────────────────────
        private bool _isLoginState = true; // true → slide at x=400 (covers register)
        private int  _targetX;
        private int  _animStartX;
        private int  _animStep;
        private const int AnimTotalSteps = 14;
        private const int SlideXLogin    = 400;
        private const int SlideXRegister = 0;

        // ── Catppuccin Mocha palette ───────────────────────────────────────
        private static readonly Color GradA = Color.FromArgb(0x89, 0xB4, 0xFA);
        private static readonly Color GradB = Color.FromArgb(0xF3, 0x8B, 0xA8);

        private Bitmap? _cachedBg;

        private Bitmap?          _slideSnapshot;
        private SnapshotSurface? _slideOverlay;

        // ── Constructor ────────────────────────────────────────────────────
        public AuthForm()
        {
            InitializeComponent();
            ForceInitializeUI();

            // Create the snapshot overlay — a lightweight opaque surface used during animation
            _slideOverlay = new SnapshotSurface { Visible = false };
            pnlMain.Controls.Add(_slideOverlay);

            pnlSlide.BringToFront();
            SetupDoubleBuffering();
            ApplySlideBackground();
            ApplyRoundedRegions();
            ApplyDarkStyling();
            WireEvents();
        }

        // ── Hard-reset: override Designer/resx values immediately ──────────
        private void ForceInitializeUI()
        {
            var setStyle = typeof(Control).GetMethod("SetStyle",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

            foreach (var p in new Panel[] { pnlMain, pnlLogin, pnlRegister })
            {
                setStyle?.Invoke(p, new object[]
                    { ControlStyles.SupportsTransparentBackColor, true });
                p.BackColor = Color.Transparent;
            }

            // Assign slide text here — after InitializeComponent — so .resx cannot override
            lblSlideGreet.Text  = "No account yet?";
            lblSlideDesc.Text   = "Tạo tài khoản để bắt đầu\nquản lý tài chính cá nhân\nmột cách thông minh.";
            btnSlideSwitch.Text = "Đăng ký ngay →";
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            WindowEffects.EnableDarkMode(this, true);
            WindowEffects.EnableShadow(this);
        }

        private void ApplySlideBackground()
        {
            try
            {
                var img = PersonalFinanceApp.Properties.Resources.anhnen;
                pnlSlide.BackgroundImage       = img;
                pnlSlide.BackgroundImageLayout = ImageLayout.Stretch;
            }
            catch { }
        }

        private void SetupDoubleBuffering()
        {
            var dbProp = typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            foreach (var p in new Panel[] { pnlMain, pnlLogin, pnlRegister })
                dbProp?.SetValue(p, true);
        }

        // ── Background: OnPaintBackground blits _cachedBg — no resource load per tick ──
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (_cachedBg != null)
            {
                // Single GPU blit — no resource decode, no gradient math
                e.Graphics.DrawImage(_cachedBg, Point.Empty);
                return;
            }
            // Fallback only before AuthForm_Load completes
            base.OnPaintBackground(e);
        }

        // Renders image + fog into _cachedBg exactly once per form size change
        private void RebuildCachedBackground()
        {
            _cachedBg?.Dispose();
            var sz = ClientSize;
            if (sz.Width <= 0 || sz.Height <= 0) { _cachedBg = null; return; }

            _cachedBg = new Bitmap(sz.Width, sz.Height);
            using var g = Graphics.FromImage(_cachedBg);
            g.InterpolationMode = InterpolationMode.Bilinear;

            try
            {
                // Stretch image to client size — stored in bitmap, not reloaded each paint
                g.DrawImage(PersonalFinanceApp.Properties.Resources.anhnen,
                    0, 0, sz.Width, sz.Height);
            }
            catch
            {
                // Gradient fallback if resource is unavailable
                using var fb = new LinearGradientBrush(
                    new Rectangle(0, 0, sz.Width, sz.Height),
                    Color.FromArgb(20, 18, 60), Color.FromArgb(60, 20, 90),
                    LinearGradientMode.ForwardDiagonal);
                g.FillRectangle(fb, 0, 0, sz.Width, sz.Height);
            }

            // Dark fog baked into the cache — never recalculated at paint time
            using var fog = new SolidBrush(Color.FromArgb(180, 8, 6, 24));
            g.FillRectangle(fog, 0, 0, sz.Width, sz.Height);

            Invalidate(); // trigger one repaint with the freshly built cache
        }

        // ── pnlMain: frosted glass + 1px outer border ─────────────────────
        private void PnlMain_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = pnlMain.ClientRectangle;
            using var path = MakeRoundedPath(rect, 20);

            using var fill = new SolidBrush(Color.FromArgb(20, 255, 255, 255));
            g.FillPath(fill, path);

            using var border = new Pen(Color.FromArgb(60, 255, 255, 255), 1f);
            g.DrawPath(border, path);
        }

        // ── Rounded regions ────────────────────────────────────────────────
        private void ApplyRoundedRegions()
        {
            pnlMain.Paint       += PnlMain_Paint;
            pnlMain.SizeChanged += (_, _) => UpdateMainRegion();
            UpdateMainRegion();
        }

        private void UpdateMainRegion()
        {
            using var path = MakeRoundedPath(
                new Rectangle(0, 0, pnlMain.Width, pnlMain.Height), 20);
            pnlMain.Region = new Region(path);
        }

        // ── Dark styling ───────────────────────────────────────────────────
        private void ApplyDarkStyling()
        {
            BackColor = Color.FromArgb(0x1E, 0x1E, 0x2E);

            lblBrand.ForeColor       = GradA;
            lblLoginTitle.ForeColor  = Color.White;
            lblLoginError.ForeColor  = Color.FromArgb(0xF3, 0x8B, 0xA8);

            lblRegTitle.ForeColor    = Color.White;
            lblErrRegUser.ForeColor  = Color.FromArgb(0xF3, 0x8B, 0xA8);
            lblErrRegPass.ForeColor  = Color.FromArgb(0xF3, 0x8B, 0xA8);
            lblErrRegConf.ForeColor  = Color.FromArgb(0xF3, 0x8B, 0xA8);
            lblErrRegEmail.ForeColor = Color.FromArgb(0xF3, 0x8B, 0xA8);
            lblRegError.ForeColor    = Color.FromArgb(0xF3, 0x8B, 0xA8);

            // TechButton owns all painting (gradient + corner accents) — just wire ripples.
            RippleEffect.Attach(btnLogin,    Color.FromArgb(80, 255, 255, 255));
            RippleEffect.Attach(btnRegister, Color.FromArgb(80, 255, 255, 255));

            EnableTextShadow(lblSlideGreet, ContentAlignment.MiddleCenter);
            EnableTextShadow(lblSlideDesc,  ContentAlignment.TopCenter);
        }

        // ── Slide label text shadow (owner-draw) ───────────────────────────
        private static void EnableTextShadow(Label lbl, ContentAlignment alignment)
        {
            typeof(Control).GetMethod("SetStyle",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                ?.Invoke(lbl, new object[]
                {
                    ControlStyles.UserPaint |
                    ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer, true
                });

            lbl.Paint += (_, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var r     = lbl.ClientRectangle;
                var flags = TextFormatFlags.WordBreak;
                if (alignment is ContentAlignment.MiddleCenter or ContentAlignment.TopCenter)
                    flags |= TextFormatFlags.HorizontalCenter;
                if (alignment is ContentAlignment.MiddleCenter or ContentAlignment.MiddleLeft)
                    flags |= TextFormatFlags.VerticalCenter;

                // Shadow pass (offset 1,2) then text pass on top
                TextRenderer.DrawText(g, lbl.Text, lbl.Font,
                    new Rectangle(r.X + 1, r.Y + 2, r.Width, r.Height),
                    Color.FromArgb(160, 0, 0, 0), flags);
                TextRenderer.DrawText(g, lbl.Text, lbl.Font, r, lbl.ForeColor, flags);
            };
        }

        // ── Snapshot animation ─────────────────────────────────────────────
        private readonly System.Windows.Forms.Timer _animTimer = new() { Interval = 10 };

        private void StartSlideAnimation()
        {
            if (_animTimer.Enabled || _slideOverlay == null) return;

            // 1. Capture pnlSlide to a Bitmap while it is still rendered on screen
            _slideSnapshot?.Dispose();
            _slideSnapshot = new Bitmap(pnlSlide.Width, pnlSlide.Height);
            pnlSlide.DrawToBitmap(_slideSnapshot,
                new Rectangle(0, 0, pnlSlide.Width, pnlSlide.Height));

            // 2. Size and position the overlay exactly over pnlSlide's current location
            _slideOverlay.SetBounds(pnlSlide.Left, pnlSlide.Top,
                                    pnlSlide.Width, pnlSlide.Height);
            _slideOverlay.Source = _slideSnapshot;
            _slideOverlay.BringToFront();
            _slideOverlay.Visible = true;

            // 3. Hide the real panel — no more recursive transparent-child repaints
            pnlSlide.Visible = false;

            _animTimer.Start();
        }

        private void AnimTimer_Tick(object? sender, EventArgs e)
        {
            _animStep++;
            float t    = Math.Clamp(_animStep / (float)AnimTotalSteps, 0f, 1f);
            float ease = t < 0.5f ? 2f * t * t : 1f - MathF.Pow(-2f * t + 2f, 2f) / 2f;

            // Move only the overlay — 1 DrawImage call vs. N recursive panel repaints
            if (_slideOverlay != null)
                _slideOverlay.Left = (int)(_animStartX + (_targetX - _animStartX) * ease);

            if (_animStep >= AnimTotalSteps)
            {
                _animTimer.Stop();

                // 4. Restore the real panel snapped to its final position
                pnlSlide.Left    = _targetX;
                pnlSlide.Visible = true;
                pnlSlide.BringToFront();

                // 5. Tear down the snapshot overlay
                if (_slideOverlay != null) _slideOverlay.Visible = false;
                _slideSnapshot?.Dispose();
                _slideSnapshot = null;

                // 6. Post-animation: focus the correct input and clear stale fields/errors.
                //    Text was already updated BEFORE the snapshot, so no UpdateSlideContent here.
                if (_isLoginState)
                {
                    ClearRegisterFields();
                    rndUser.InnerBox.Focus();
                }
                else
                {
                    ClearError();
                    rndRegUser.InnerBox.Focus();
                }
            }
        }

        private void BtnSlideSwitch_Click(object? sender, EventArgs e)
        {
            if (_animTimer.Enabled) return;
            _isLoginState = !_isLoginState;
            _targetX    = _isLoginState ? SlideXLogin : SlideXRegister;
            _animStartX = pnlSlide.Left;
            _animStep   = 0;

            UpdateSlideContent();
            pnlSlide.Invalidate();
            pnlSlide.Update();
            lblSlideGreet.BringToFront();
            lblSlideDesc.BringToFront();

            StartSlideAnimation();
        }

        // ── Slide content: update labels only — focus/clear handled post-animation ──
        private void UpdateSlideContent()
        {
            if (_isLoginState)
            {
                // Slide moving to RIGHT (x=400) → login form visible → invite to register
                lblSlideGreet.Text  = "No account yet?";
                lblSlideDesc.Text   = "Tạo tài khoản để bắt đầu\nquản lý tài chính cá nhân\nmột cách thông minh.";
                btnSlideSwitch.Text = "Đăng ký ngay →";
            }
            else
            {
                // Slide moving to LEFT (x=0) → register form visible → invite to log in
                lblSlideGreet.Text  = "Welcome back!";
                lblSlideDesc.Text   = "Để giữ kết nối với chúng tôi\nvui lòng đăng nhập bằng tài khoản cũ.";
                btnSlideSwitch.Text = "← Đăng nhập ngay";
            }
        }

        // ── Events ─────────────────────────────────────────────────────────
        private void WireEvents()
        {
            Load            += AuthForm_Load;
            Resize          += (_, _) => RebuildCachedBackground();
            _animTimer.Tick += AnimTimer_Tick;

            btnLogin.Click       += BtnLogin_Click;
            btnRegister.Click    += BtnRegister_Click;
            btnSlideSwitch.Click += BtnSlideSwitch_Click;

            rndUser.InnerBox.KeyDown     += (_, e) => { if (e.KeyCode == Keys.Enter) btnLogin.PerformClick(); };
            rndPass.InnerBox.KeyDown     += (_, e) => { if (e.KeyCode == Keys.Enter) btnLogin.PerformClick(); };
            rndRegUser.InnerBox.KeyDown  += (_, e) => { if (e.KeyCode == Keys.Enter) btnRegister.PerformClick(); };
            rndRegPass.InnerBox.KeyDown  += (_, e) => { if (e.KeyCode == Keys.Enter) btnRegister.PerformClick(); };
            rndRegConf.InnerBox.KeyDown  += (_, e) => { if (e.KeyCode == Keys.Enter) btnRegister.PerformClick(); };
            rndRegEmail.InnerBox.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) btnRegister.PerformClick(); };

            rndRegUser.InnerBox.TextChanged  += (_, _) => ValidateRegUser();
            rndRegPass.InnerBox.TextChanged  += (_, _) =>
            {
                ValidateRegPass();
                if (rndRegConf.Text.Length > 0) ValidateRegConf();
            };
            rndRegConf.InnerBox.TextChanged  += (_, _) => ValidateRegConf();
            rndRegEmail.InnerBox.TextChanged += (_, _) => ValidateRegEmail();
        }

        private void AuthForm_Load(object? sender, EventArgs e)
        {
            pnlSlide.BringToFront();

            // Build background cache — handles are now valid, client size is final
            RebuildCachedBackground();

            // PlaceholderText sets EM_SETCUEBANNER on InnerBox.Handle (already created by Load)
            rndUser.PlaceholderText     = "Tên đăng nhập...";
            rndPass.PlaceholderText     = "Mật khẩu...";
            rndRegUser.PlaceholderText  = "Tên đăng nhập...";
            rndRegPass.PlaceholderText  = "Mật khẩu...";
            rndRegConf.PlaceholderText  = "Xác nhận mật khẩu...";
            rndRegEmail.PlaceholderText = "Email (tùy chọn)";

            rndUser.InnerBox.Focus();
        }

        // ── Login ──────────────────────────────────────────────────────────
        private async void BtnLogin_Click(object? sender, EventArgs e)
        {
            ClearError();
            if (string.IsNullOrWhiteSpace(rndUser.Text) ||
                string.IsNullOrWhiteSpace(rndPass.Text))
            { ShowError("Vui lòng nhập đầy đủ thông tin."); return; }

            btnLogin.Enabled = false;
            btnLogin.Text    = "Đang đăng nhập...";
            await MessageHelper.TryExecuteAsync(async () =>
            {
                var (ok, msg) = await _authService.LoginAsync(
                    rndUser.Text.Trim(), rndPass.Text);
                if (ok) { new MainForm().Show(); Hide(); }
                else    ShowError(msg);
            }, "Đăng nhập");
            btnLogin.Enabled = true;
            btnLogin.Text    = "Đăng nhập";
        }

        // ── Register ───────────────────────────────────────────────────────
        private async void BtnRegister_Click(object? sender, EventArgs e)
        {
            if (!ValidateAllRegister()) return;

            btnRegister.Enabled = false;
            btnRegister.Text    = "Đang tạo...";
            await MessageHelper.TryExecuteAsync(async () =>
            {
                var email = string.IsNullOrWhiteSpace(rndRegEmail.Text)
                    ? null : rndRegEmail.Text.Trim();
                var (ok, msg) = await _authService.RegisterAsync(
                    rndRegUser.Text.Trim(), rndRegPass.Text, email);
                if (ok)
                {
                    MessageHelper.ShowSuccess("Tài khoản đã được tạo. Vui lòng đăng nhập.");
                    _isLoginState = true;
                    _targetX      = SlideXLogin;
                    _animStartX   = pnlSlide.Left;
                    _animStep     = 0;
                    UpdateSlideContent();
                    pnlSlide.Invalidate();
                    pnlSlide.Update();
                    lblSlideGreet.BringToFront();
                    lblSlideDesc.BringToFront();
                    StartSlideAnimation();
                }
                else ShowRegError(msg);
            }, "Tạo tài khoản");
            btnRegister.Enabled = true;
            btnRegister.Text    = "Tạo tài khoản";
        }

        // ── Validation ─────────────────────────────────────────────────────
        private bool ValidateAllRegister()
        {
            bool ok = true;
            if (!ValidateRegUser()) ok = false;
            if (!ValidateRegPass()) ok = false;
            if (!ValidateRegConf()) ok = false;
            ValidateRegEmail();
            return ok;
        }

        private bool ValidateRegUser()
        {
            var v = rndRegUser.Text;
            if (string.IsNullOrWhiteSpace(v))
            { ShowField(lblErrRegUser, "Tên đăng nhập không được để trống."); return false; }
            if (v.Trim().Length < 3)
            { ShowField(lblErrRegUser, "Tối thiểu 3 ký tự."); return false; }
            HideField(lblErrRegUser); return true;
        }

        private bool ValidateRegPass()
        {
            var v = rndRegPass.Text;
            if (string.IsNullOrWhiteSpace(v))
            { ShowField(lblErrRegPass, "Mật khẩu không được để trống."); return false; }
            if (v.Length < 6)
            { ShowField(lblErrRegPass, "Tối thiểu 6 ký tự."); return false; }
            HideField(lblErrRegPass); return true;
        }

        private bool ValidateRegConf()
        {
            if (rndRegPass.Text != rndRegConf.Text)
            { ShowField(lblErrRegConf, "Mật khẩu xác nhận không khớp."); return false; }
            HideField(lblErrRegConf); return true;
        }

        private bool ValidateRegEmail()
        {
            var v = rndRegEmail.Text;
            if (!string.IsNullOrWhiteSpace(v) && !v.Contains('@'))
            { ShowField(lblErrRegEmail, "Email không hợp lệ."); return false; }
            HideField(lblErrRegEmail); return true;
        }

        private static void ShowField(Label lbl, string msg) { lbl.Text = msg; lbl.Visible = true; }
        private static void HideField(Label lbl) { lbl.Visible = false; }

        private void ClearRegisterFields()
        {
            rndRegUser.Text = rndRegPass.Text = rndRegConf.Text = rndRegEmail.Text = string.Empty;
            foreach (var l in new[] { lblErrRegUser, lblErrRegPass, lblErrRegConf, lblErrRegEmail, lblRegError })
                l.Visible = false;
        }

        private void ShowError(string msg)    { lblLoginError.Text = msg; lblLoginError.Visible = true; }
        private void ClearError()             { lblLoginError.Visible = false; }
        private void ShowRegError(string msg) { lblRegError.Text = msg; lblRegError.Visible = true; }

        // ── Helpers ────────────────────────────────────────────────────────
        private static GraphicsPath MakeRoundedPath(Rectangle rect, int radius)
        {
            int d    = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(rect.X,         rect.Y,          d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y,          d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d,   0, 90);
            path.AddArc(rect.X,         rect.Bottom - d, d, d,  90, 90);
            path.CloseFigure();
            return path;
        }

        private sealed class SnapshotSurface : Control
        {
            public Bitmap? Source;

            public SnapshotSurface()
            {
                SetStyle(ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.OptimizedDoubleBuffer |
                         ControlStyles.UserPaint |
                         ControlStyles.Opaque, true); // Opaque = no parent background recursion
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                if (Source != null)
                    e.Graphics.DrawImage(Source, 0, 0); // 1 blit per timer tick — no transparency math
            }
        }
    }
}
