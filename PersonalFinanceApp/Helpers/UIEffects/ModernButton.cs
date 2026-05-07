using System.Drawing.Drawing2D;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;

namespace PersonalFinanceApp.Helpers.UIEffects
{
    public class ModernButton : Control
    {
        // ── Appearance ────────────────────────────────────────────────────────
        private int    _cornerRadius    = 8;
        private Color  _normalColor     = Color.FromArgb(0, 120, 212);
        private Color  _hoverColor      = Color.FromArgb(16, 137, 227);
        private Color  _pressedColor    = Color.FromArgb(0, 99, 177);
        private Color  _disabledColor   = Color.FromArgb(200, 200, 200);
        private Color  _textColor       = Color.White;
        private Color  _disabledTextColor = Color.FromArgb(130, 130, 130);
        private bool   _useGradient     = false;
        private Color  _gradientTop     = Color.FromArgb(60, 160, 255);
        private Color  _gradientBottom  = Color.FromArgb(0, 100, 200);
        private bool   _showShadow      = true;
        private int    _shadowDepth     = 4;
        private Color  _shadowColor     = Color.FromArgb(60, 0, 0, 0);
        private int    _borderWidth     = 0;
        private Color  _borderColor     = Color.Transparent;
        private ContentAlignment _textAlign = ContentAlignment.MiddleCenter;

        // ── Advanced effect toggles ───────────────────────────────────────────
        private bool  _enableRipple    = true;
        private bool  _enableGlow      = true;
        private bool  _enableElevation = true;
        private bool  _enableShimmer   = false;
        private bool  _enableLift      = true;
        private int   _elevationLevel  = 2;
        private Color _glowColor       = Color.FromArgb(0, 120, 212);

        public bool  EnableRipple    { get => _enableRipple;    set { _enableRipple    = value; ReWire(); } }
        public bool  EnableGlow      { get => _enableGlow;      set { _enableGlow      = value; ReWire(); } }
        public bool  EnableElevation { get => _enableElevation; set { _enableElevation = value; ReWire(); } }
        public bool  EnableShimmer   { get => _enableShimmer;   set { _enableShimmer   = value; ReWire(); } }
        public bool  EnableLift      { get => _enableLift;      set { _enableLift      = value; ReWire(); } }
        public int   ElevationLevel  { get => _elevationLevel;  set { _elevationLevel  = value; ReWire(); } }
        public Color GlowColor       { get => _glowColor;       set { _glowColor       = value; ReWire(); } }

        // ── Appearance properties ─────────────────────────────────────────────
        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = value; Invalidate(); }
        }
        public Color NormalColor
        {
            get => _normalColor;
            set { _normalColor = value; _currentColor = value; Invalidate(); }
        }
        public Color HoverColor
        {
            get => _hoverColor;
            set { _hoverColor = value; Invalidate(); }
        }
        public Color PressedColor
        {
            get => _pressedColor;
            set { _pressedColor = value; Invalidate(); }
        }
        public Color DisabledColor
        {
            get => _disabledColor;
            set { _disabledColor = value; Invalidate(); }
        }
        public Color TextColor
        {
            get => _textColor;
            set { _textColor = value; Invalidate(); }
        }
        public Color DisabledTextColor
        {
            get => _disabledTextColor;
            set { _disabledTextColor = value; Invalidate(); }
        }
        public bool UseGradient
        {
            get => _useGradient;
            set { _useGradient = value; Invalidate(); }
        }
        public Color GradientTop
        {
            get => _gradientTop;
            set { _gradientTop = value; Invalidate(); }
        }
        public Color GradientBottom
        {
            get => _gradientBottom;
            set { _gradientBottom = value; Invalidate(); }
        }
        public bool ShowShadow
        {
            get => _showShadow;
            set { _showShadow = value; Invalidate(); }
        }
        public int ShadowDepth
        {
            get => _shadowDepth;
            set { _shadowDepth = value; Invalidate(); }
        }
        public Color ShadowColor
        {
            get => _shadowColor;
            set { _shadowColor = value; Invalidate(); }
        }
        public int BorderWidth
        {
            get => _borderWidth;
            set { _borderWidth = value; Invalidate(); }
        }
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }
        public ContentAlignment TextAlign
        {
            get => _textAlign;
            set { _textAlign = value; Invalidate(); }
        }

        // ── Shared color-animation timer (one for ALL ModernButton instances) ─
        private static readonly System.Windows.Forms.Timer _sharedColorTimer;
        private static readonly HashSet<ModernButton> _colorAnimQueue = new();

        static ModernButton()
        {
            _sharedColorTimer = new System.Windows.Forms.Timer { Interval = 16 };
            _sharedColorTimer.Tick += SharedColorTick;
        }

        private static void SharedColorTick(object? sender, EventArgs e)
        {
            var done = new List<ModernButton>();
            foreach (var btn in _colorAnimQueue)
            {
                if (btn.IsDisposed) { done.Add(btn); continue; }
                Color target = btn.GetTargetColor();
                btn._currentColor = AnimationEngine.LerpColor(btn._currentColor, target, 0.18f);
                if (ColorsClose(btn._currentColor, target))
                {
                    btn._currentColor = target;
                    done.Add(btn);
                }
                if (!btn.IsDisposed) btn.Invalidate();
            }
            foreach (var b in done) _colorAnimQueue.Remove(b);
            if (_colorAnimQueue.Count == 0) _sharedColorTimer.Stop();
        }

        // ── Per-instance animation state ──────────────────────────────────────
        private Color _currentColor;
        private bool  _isHovered;
        private bool  _isPressed;
        private bool  _effectsWired;

        // ── Constructor ───────────────────────────────────────────────────────
        public ModernButton()
        {
            SetStyle(
                ControlStyles.UserPaint             |
                ControlStyles.AllPaintingInWmPaint  |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw          |
                ControlStyles.SupportsTransparentBackColor,
                true);

            BackColor     = Color.Transparent;
            _currentColor = _normalColor;
            Size          = new Size(120, 36);
            Cursor        = Cursors.Hand;
        }

        // ── Wire advanced effects after handle is available ───────────────────
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            WireAdvancedEffects();
        }

        private void WireAdvancedEffects()
        {
            if (_effectsWired) return;
            _effectsWired = true;

            if (_enableElevation)
                ElevationRenderer.ApplyElevation(this, _elevationLevel, _cornerRadius);

            if (_enableGlow)
                GlowAnimator.ApplyGlow(this, _glowColor, 12, _cornerRadius);

            if (_enableRipple)
                RippleEffect.Attach(this, Color.FromArgb(210, 255, 255, 255));

            if (_enableShimmer)
                GradientAnimator.ApplyHoverShimmer(this, cornerRadius: _cornerRadius);

            if (_enableLift)
                InteractionEffects.Attach(this, liftPx: 3f, pressScale: 0.96f);
        }

        private void ReWire()
        {
            // Reset so effects re-attach on next handle-created or on next paint
            _effectsWired = false;
            if (IsHandleCreated) WireAdvancedEffects();
            Invalidate();
        }

        // ── Color animation ───────────────────────────────────────────────────
        private void StartAnimation()
        {
            _colorAnimQueue.Add(this);
            _sharedColorTimer.Start();
        }

        private Color GetTargetColor()
        {
            if (!Enabled)   return _disabledColor;
            if (_isPressed) return _pressedColor;
            if (_isHovered) return _hoverColor;
            return _normalColor;
        }

        private static bool ColorsClose(Color a, Color b)
            => Math.Abs(a.R - b.R) < 2 &&
               Math.Abs(a.G - b.G) < 2 &&
               Math.Abs(a.B - b.B) < 2 &&
               Math.Abs(a.A - b.A) < 2;

        // ── Mouse events ──────────────────────────────────────────────────────
        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            StartAnimation();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            _isPressed = false;
            StartAnimation();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                _isPressed = true;
                StartAnimation();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _isPressed = false;
            StartAnimation();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            StartAnimation();
        }

        // ── Paint ─────────────────────────────────────────────────────────────
        protected override void OnPaintBackground(PaintEventArgs e) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode      = SmoothingMode.AntiAlias;
            g.PixelOffsetMode    = PixelOffsetMode.HighQuality;
            g.InterpolationMode  = InterpolationMode.HighQualityBicubic;

            // Pad enough for the elevation/shadow to breathe
            int pad = _enableElevation ? 12 : (_showShadow ? _shadowDepth + 1 : 1);
            var bounds = new Rectangle(pad, pad, Width - pad * 2, Height - pad * 2);
            if (bounds.Width <= 0 || bounds.Height <= 0) return;

            // 1. Depth shadow — elevation renderer or legacy flat shadow
            if (_enableElevation)
                ElevationRenderer.DrawElevation(g, this, bounds);
            else if (_showShadow && Enabled)
                ShadowRenderer.DrawShadow(g, bounds, _cornerRadius, _shadowDepth,
                    _shadowColor, 0, _isPressed ? 1 : 2);

            // 2. Glow halo (drawn behind body)
            if (_enableGlow)
                GlowAnimator.DrawGlow(g, this, bounds);

            // 3. Body fill
            using var path = ShadowRenderer.RoundedRect(bounds, _cornerRadius);

            if (!Enabled)
            {
                using var db = new SolidBrush(_disabledColor);
                g.FillPath(db, path);
            }
            else if (_useGradient && !_isPressed)
            {
                Color top = AnimationEngine.LerpColor(_gradientTop, _pressedColor, _isHovered ? 0.2f : 0f);
                Color bot = AnimationEngine.LerpColor(_gradientBottom, _pressedColor, _isHovered ? 0.2f : 0f);
                using var brush = new LinearGradientBrush(bounds, top, bot, LinearGradientMode.Vertical);
                g.FillPath(brush, path);
            }
            else
            {
                using var brush = new SolidBrush(_currentColor);
                g.FillPath(brush, path);
            }

            // 4. Border
            if (_borderWidth > 0 && _borderColor != Color.Transparent)
            {
                using var pen = new Pen(_borderColor, _borderWidth) { Alignment = PenAlignment.Inset };
                g.DrawPath(pen, path);
            }

            // 5. Shimmer sweep (above body, below ripple)
            if (_enableShimmer)
                GradientAnimator.DrawShimmer(g, this, bounds);

            // 6. Ripple waves (topmost overlay, below text)
            if (_enableRipple)
                RippleEffect.DrawRipples(g, this, bounds, _cornerRadius);

            // 7. Text — always last so it is never obscured
            Color fc = Enabled ? _textColor : _disabledTextColor;
            TextRenderer.DrawText(g, Text, Font, bounds, fc, GetTextFormatFlags(_textAlign));
        }

        private static TextFormatFlags GetTextFormatFlags(ContentAlignment align) => align switch
        {
            ContentAlignment.TopLeft      => TextFormatFlags.Top    | TextFormatFlags.Left,
            ContentAlignment.TopCenter    => TextFormatFlags.Top    | TextFormatFlags.HorizontalCenter,
            ContentAlignment.TopRight     => TextFormatFlags.Top    | TextFormatFlags.Right,
            ContentAlignment.MiddleLeft   => TextFormatFlags.VerticalCenter | TextFormatFlags.Left,
            ContentAlignment.MiddleRight  => TextFormatFlags.VerticalCenter | TextFormatFlags.Right,
            ContentAlignment.BottomLeft   => TextFormatFlags.Bottom | TextFormatFlags.Left,
            ContentAlignment.BottomCenter => TextFormatFlags.Bottom | TextFormatFlags.HorizontalCenter,
            ContentAlignment.BottomRight  => TextFormatFlags.Bottom | TextFormatFlags.Right,
            _ => TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter
        };

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _colorAnimQueue.Remove(this);
            base.Dispose(disposing);
        }
    }
}
