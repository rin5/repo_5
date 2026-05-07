using System.Drawing.Drawing2D;

namespace PersonalFinanceApp.Helpers.UIEffects.Advanced
{
    /// <summary>
    /// Animated sun/moon toggle for light/dark theme switching.
    /// Pill-shaped track with spring-physics thumb, sun rays, moon craters, and star fade.
    /// </summary>
    public sealed class ThemeToggleSwitch : Control
    {
        // ── Public API ─────────────────────────────────────────────────────
        private bool _checked;
        public bool Checked
        {
            get => _checked;
            set
            {
                if (_checked == value) return;
                _checked = value;
                _targetX  = value ? _rightX : _leftX;
                _glowDir  = 1f;
                _timer.Start();
                CheckedChanged?.Invoke(this, EventArgs.Empty);
            }
        }
        public event EventHandler? CheckedChanged;

        // ── Layout ─────────────────────────────────────────────────────────
        private const int TrackH   = 28;
        private const int ThumbD   = 22;
        private const int ThumbPad = 3;

        // ── Animation ──────────────────────────────────────────────────────
        private float _thumbX;
        private float _velX;
        private float _targetX;
        private float _leftX;
        private float _rightX;
        private float _glowAlpha = 0.4f;
        private float _glowDir   = 1f;
        private float _starAlpha;

        private readonly System.Windows.Forms.Timer _timer;

        // ── Palette ────────────────────────────────────────────────────────
        private static readonly Color TrackLight = Color.FromArgb(0xEB, 0xED, 0xF0);
        private static readonly Color TrackDark  = Color.FromArgb(0x2D, 0x34, 0x36);
        private static readonly Color ThumbSun   = Color.FromArgb(0xFD, 0xCB, 0x6E);
        private static readonly Color ThumbMoon  = Color.FromArgb(0xF8, 0xE3, 0x9A);
        private static readonly Color MoonGlow   = Color.FromArgb(0x89, 0xB4, 0xFA);

        private (float x, float y, float r)[] _stars = [];
        private readonly Random _rng = new(42);

        public ThemeToggleSwitch()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            Size   = new Size(80, 36);
            Cursor = Cursors.Hand;

            _timer = new System.Windows.Forms.Timer { Interval = 16 };
            _timer.Tick += OnTick;

            SizeChanged += (_, _) => Recalc();
            Recalc();
        }

        private void Recalc()
        {
            _leftX   = ThumbPad + ThumbD / 2f;
            _rightX  = Width - ThumbPad - ThumbD / 2f;
            _thumbX  = _checked ? _rightX : _leftX;
            _targetX = _thumbX;

            _stars = new (float, float, float)[10];
            int trackY = (Height - TrackH) / 2;
            for (int i = 0; i < _stars.Length; i++)
                _stars[i] = (
                    ThumbPad + (float)(_rng.NextDouble() * (Width * 0.48f)),
                    trackY + ThumbPad + (float)(_rng.NextDouble() * (TrackH - ThumbPad * 2)),
                    0.7f + (float)_rng.NextDouble() * 1.3f
                );
        }

        private void OnTick(object? sender, EventArgs e)
        {
            // Spring physics: natural elastic overshoot
            float diff = _targetX - _thumbX;
            _velX += diff * 0.20f;
            _velX *= 0.68f;
            _thumbX += _velX;

            // Glow pulse in dark mode
            _glowAlpha += _glowDir * 0.025f;
            if      (_glowAlpha >= 1.0f) { _glowAlpha = 1.0f; _glowDir = -1f; }
            else if (_glowAlpha <= 0.35f){ _glowAlpha = 0.35f; _glowDir =  1f; }

            // Star fade
            float t = Lerp01((_thumbX - _leftX) / Math.Max(_rightX - _leftX, 1f));
            _starAlpha = Math.Max(0f, (t - 0.45f) / 0.55f);

            Invalidate();

            if (Math.Abs(_velX) < 0.1f && Math.Abs(_targetX - _thumbX) < 0.15f)
            {
                _thumbX = _targetX;
                _velX   = 0;
                if (!_checked) _timer.Stop();
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) Checked = !_checked;
            base.OnMouseClick(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int trackY    = (Height - TrackH) / 2;
            var trackRect = new Rectangle(0, trackY, Width, TrackH);

            float t     = Lerp01((_thumbX - _leftX) / Math.Max(_rightX - _leftX, 1f));
            float thumbCX = _thumbX;
            float thumbCY = trackY + TrackH / 2f;
            float thumbR  = ThumbD / 2f;

            // ── Track ────────────────────────────────────────────────────
            var trackClr = LerpColor(TrackLight, TrackDark, t);
            using var trackPath  = PillPath(trackRect);
            using var trackBrush = new SolidBrush(trackClr);
            g.FillPath(trackBrush, trackPath);

            // Inner shadow (depth illusion)
            using var innerTop = new LinearGradientBrush(
                new Rectangle(trackRect.X, trackRect.Y, trackRect.Width, trackRect.Height / 2),
                Color.FromArgb(35, 0, 0, 0), Color.Transparent, LinearGradientMode.Vertical);
            g.FillPath(innerTop, trackPath);

            // ── Stars ─────────────────────────────────────────────────────
            if (_starAlpha > 0.02f)
            {
                foreach (var (sx, sy, sr) in _stars)
                {
                    int sa = (int)(220 * _starAlpha);
                    using var sb = new SolidBrush(Color.FromArgb(sa, 255, 255, 255));
                    g.FillEllipse(sb, sx - sr, sy - sr, sr * 2, sr * 2);
                }
            }

            // ── Moon glow (dark mode outer glow on thumb) ─────────────────
            if (t > 0.4f)
            {
                float glowT = Math.Min((t - 0.4f) / 0.6f, 1f) * _glowAlpha;
                for (int i = 7; i >= 1; i--)
                {
                    int ga = (int)(52 * glowT / i);
                    if (ga < 2) continue;
                    float exp = i * 1.8f;
                    using var gb = new SolidBrush(Color.FromArgb(ga, MoonGlow));
                    g.FillEllipse(gb,
                        thumbCX - thumbR - exp, thumbCY - thumbR - exp,
                        ThumbD + exp * 2, ThumbD + exp * 2);
                }
            }

            // ── Thumb shadow ───────────────────────────────────────────────
            for (int i = 4; i >= 1; i--)
            {
                int sa = 12 * i;
                using var sb = new SolidBrush(Color.FromArgb(sa, 0, 0, 0));
                g.FillEllipse(sb,
                    thumbCX - thumbR - i * 0.5f,
                    thumbCY - thumbR + i * 0.6f,
                    ThumbD + i, ThumbD + i);
            }

            // ── Thumb body ────────────────────────────────────────────────
            var thumbClr = LerpColor(ThumbSun, ThumbMoon, t);
            using var thumbBrush = new SolidBrush(thumbClr);
            g.FillEllipse(thumbBrush, thumbCX - thumbR, thumbCY - thumbR, ThumbD, ThumbD);

            // ── Sun highlight (light mode) ────────────────────────────────
            if (t < 0.75f)
            {
                float sunT = 1f - t / 0.75f;

                // Rays
                using var rayPen = new Pen(Color.FromArgb((int)(190 * sunT), ThumbSun), 1.5f);
                rayPen.StartCap = LineCap.Round;
                rayPen.EndCap   = LineCap.Round;
                for (int a = 0; a < 360; a += 45)
                {
                    double rad = a * Math.PI / 180.0;
                    float c = (float)Math.Cos(rad), s = (float)Math.Sin(rad);
                    float inner = thumbR + 3.5f, outer = thumbR + 7.5f;
                    g.DrawLine(rayPen,
                        thumbCX + c * inner, thumbCY + s * inner,
                        thumbCX + c * outer, thumbCY + s * outer);
                }

                // Sun shimmer (top-left highlight)
                using var shine = new SolidBrush(Color.FromArgb((int)(80 * sunT), 255, 255, 255));
                g.FillEllipse(shine, thumbCX - thumbR + 3, thumbCY - thumbR + 3, ThumbD * 0.45f, ThumbD * 0.45f);
            }

            // ── Moon craters (dark mode) ───────────────────────────────────
            if (t > 0.55f)
            {
                float moonT = (t - 0.55f) / 0.45f;
                var darkCrater  = Color.FromArgb((int)(55 * moonT), 0xBB, 0x8A, 0x00);
                var lightCrater = Color.FromArgb((int)(30 * moonT), 255, 255, 200);
                foreach (var (cx, cy, cr) in new[] {
                    (thumbCX + thumbR * 0.25f, thumbCY - thumbR * 0.22f, 3.8f),
                    (thumbCX - thumbR * 0.28f, thumbCY + thumbR * 0.32f, 2.8f),
                    (thumbCX + thumbR * 0.38f, thumbCY + thumbR * 0.28f, 2.2f),
                })
                {
                    using var dc = new SolidBrush(darkCrater);
                    g.FillEllipse(dc, cx - cr, cy - cr, cr * 2, cr * 2);
                    using var lc = new SolidBrush(lightCrater);
                    g.FillEllipse(lc, cx - cr * 0.55f, cy - cr * 0.7f, cr * 0.9f, cr * 0.9f);
                }
            }
        }

        // ── Helpers ────────────────────────────────────────────────────────

        private static GraphicsPath PillPath(Rectangle r)
        {
            int rad = Math.Min(r.Width, r.Height) / 2;
            return RoundedRect(r, rad);
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            radius = Math.Max(1, Math.Min(radius, Math.Min(r.Width, r.Height) / 2));
            int d = radius * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        private static Color LerpColor(Color a, Color b, float t)
        {
            t = Math.Clamp(t, 0f, 1f);
            return Color.FromArgb(
                (int)(a.A + (b.A - a.A) * t),
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }

        private static float Lerp01(float v) => Math.Clamp(v, 0f, 1f);

        protected override void Dispose(bool disposing)
        {
            if (disposing) _timer.Dispose();
            base.Dispose(disposing);
        }
    }
}
