using System.Drawing.Drawing2D;
using PersonalFinanceApp.Helpers.UIEffects.Advanced;

namespace PersonalFinanceApp.Helpers.UIEffects
{
    public class ModernPanel : Panel
    {
        // ── Appearance ────────────────────────────────────────────────────────
        private int   _cornerRadius  = 12;
        private int   _shadowDepth   = 6;
        private int   _shadowOffsetX = 0;
        private int   _shadowOffsetY = 2;
        private Color _shadowColor   = Color.FromArgb(60, 0, 0, 0);
        private Color _fillColor     = Color.White;
        private Color _borderColor   = Color.Transparent;
        private int   _borderWidth   = 0;
        private bool  _useGradient   = false;
        private Color _gradientTop   = Color.White;
        private Color _gradientBottom = Color.FromArgb(255, 240, 240, 245);
        private bool  _showShadow    = true;
        private bool  _useAcrylic    = false;

        // ── Advanced effect toggles ───────────────────────────────────────────
        private bool  _enableElevation = false;
        private bool  _enableGlow      = false;
        private bool  _enableShimmer   = false;
        private int   _elevationLevel  = 1;
        private Color _glowColor       = Color.FromArgb(0, 120, 212);

        public bool  EnableElevation { get => _enableElevation; set { _enableElevation = value; ReWire(); } }
        public bool  EnableGlow      { get => _enableGlow;      set { _enableGlow      = value; ReWire(); } }
        public bool  EnableShimmer   { get => _enableShimmer;   set { _enableShimmer   = value; ReWire(); } }
        public int   ElevationLevel  { get => _elevationLevel;  set { _elevationLevel  = value; ReWire(); } }
        public Color GlowColor       { get => _glowColor;       set { _glowColor       = value; ReWire(); } }

        // ── Appearance properties ─────────────────────────────────────────────
        public int CornerRadius
        {
            get => _cornerRadius;
            set { _cornerRadius = value; Invalidate(); }
        }
        public int ShadowDepth
        {
            get => _shadowDepth;
            set { _shadowDepth = value; Invalidate(); }
        }
        public int ShadowOffsetX
        {
            get => _shadowOffsetX;
            set { _shadowOffsetX = value; Invalidate(); }
        }
        public int ShadowOffsetY
        {
            get => _shadowOffsetY;
            set { _shadowOffsetY = value; Invalidate(); }
        }
        public Color ShadowColor
        {
            get => _shadowColor;
            set { _shadowColor = value; Invalidate(); }
        }
        public Color FillColor
        {
            get => _fillColor;
            set { _fillColor = value; Invalidate(); }
        }
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }
        public int BorderWidth
        {
            get => _borderWidth;
            set { _borderWidth = value; Invalidate(); }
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
        public bool UseAcrylic
        {
            get => _useAcrylic;
            set
            {
                _useAcrylic = value;
                if (value) BackColor = Color.Transparent;
                Invalidate();
            }
        }

        // ── Constructor ───────────────────────────────────────────────────────
        public ModernPanel()
        {
            SetStyle(
                ControlStyles.UserPaint             |
                ControlStyles.AllPaintingInWmPaint  |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw          |
                ControlStyles.SupportsTransparentBackColor,
                true);
            BackColor = Color.Transparent;
            Padding   = new Padding(_shadowDepth + 2);
        }

        // ── Wire advanced effects after handle available ───────────────────────
        private bool _effectsWired;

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
                GlowAnimator.ApplyGlow(this, _glowColor, 14, _cornerRadius);

            if (_enableShimmer)
                GradientAnimator.ApplyHoverShimmer(this, cornerRadius: _cornerRadius);
        }

        private void ReWire()
        {
            _effectsWired = false;
            if (IsHandleCreated) WireAdvancedEffects();
            Invalidate();
        }

        // ── Paint ─────────────────────────────────────────────────────────────
        protected override void OnPaintBackground(PaintEventArgs e) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            var g = e.Graphics;
            g.SmoothingMode   = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            int pad = _enableElevation ? 12 : (_showShadow ? _shadowDepth + 1 : 1);
            var bounds = new Rectangle(pad, pad, Width - pad * 2, Height - pad * 2);
            if (bounds.Width <= 0 || bounds.Height <= 0) return;

            // 1. Depth shadow
            if (_enableElevation)
                ElevationRenderer.DrawElevation(g, this, bounds);
            else if (_showShadow)
                ShadowRenderer.DrawShadow(g, bounds, _cornerRadius, _shadowDepth,
                    _shadowColor, _shadowOffsetX, _shadowOffsetY);

            // 2. Glow halo (behind body)
            if (_enableGlow)
                GlowAnimator.DrawGlow(g, this, bounds);

            // 3. Body fill
            using var path = ShadowRenderer.RoundedRect(bounds, _cornerRadius);

            if (_useAcrylic)
            {
                using var acrylicBrush = new SolidBrush(Color.FromArgb(120, _fillColor));
                g.FillPath(acrylicBrush, path);
            }
            else if (_useGradient)
            {
                using var brush = new LinearGradientBrush(
                    bounds, _gradientTop, _gradientBottom, LinearGradientMode.Vertical);
                g.FillPath(brush, path);
            }
            else
            {
                using var brush = new SolidBrush(_fillColor);
                g.FillPath(brush, path);
            }

            // 4. Border
            if (_borderWidth > 0 && _borderColor != Color.Transparent)
            {
                using var pen = new Pen(_borderColor, _borderWidth) { Alignment = PenAlignment.Inset };
                g.DrawPath(pen, path);
            }

            // 5. Shimmer sweep (topmost overlay)
            if (_enableShimmer)
                GradientAnimator.DrawShimmer(g, this, bounds);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            int pad = _enableElevation ? 12 : (_showShadow ? _shadowDepth + 2 : 1);
            Padding = new Padding(pad);
        }
    }
}
