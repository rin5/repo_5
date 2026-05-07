using System.Drawing.Drawing2D;

namespace PersonalFinanceApp.Helpers.UIEffects.Advanced
{
    public static class GradientAnimator
    {
        // ── Per-control state ──────────────────────────────────────────────
        private sealed class ShimmerState
        {
            public float   Position;
            public float   Speed;
            public float   BandWidth;
            public Color   HighlightColor;
            public float   Alpha;
            public float   TargetAlpha;
            public bool    Loop;
            public int     CornerRadius;
        }

        private static readonly Dictionary<Control, ShimmerState> _states = new();

        // ── Single shared timer ────────────────────────────────────────────
        private static readonly System.Windows.Forms.Timer _timer = BuildTimer();

        private static System.Windows.Forms.Timer BuildTimer()
        {
            var t = new System.Windows.Forms.Timer { Interval = 16 };
            t.Tick += SharedTick;
            return t;
        }

        private static void SharedTick(object? sender, EventArgs e)
        {
            bool anyActive = false;

            foreach (var kv in _states)
            {
                var state = kv.Value;

                float prevAlpha = state.Alpha;
                state.Alpha += (state.TargetAlpha - state.Alpha) * 0.12f;
                if (Math.Abs(state.Alpha - state.TargetAlpha) < 0.004f)
                    state.Alpha = state.TargetAlpha;

                if (state.Alpha < 0.01f) continue;

                state.Position += state.Speed;

                if (state.Position > 1f + state.BandWidth)
                {
                    if (state.Loop)
                        state.Position = -(state.BandWidth);
                    else
                    {
                        state.Position    = -(state.BandWidth);
                        state.TargetAlpha = 0f;
                    }
                }

                anyActive = true;
                var ctrl = kv.Key;
                if (ctrl.IsHandleCreated && !ctrl.IsDisposed)
                    ctrl.Invalidate();
            }

            if (!anyActive) _timer.Stop();
        }

        // ── Public API ─────────────────────────────────────────────────────

        public static void ApplyShimmer(
            Control ctrl,
            Color?  highlightColor = null,
            float   speed          = 0.012f,
            float   bandWidth      = 0.35f,
            int     cornerRadius   = 8)
        {
            var color = highlightColor ?? Color.FromArgb(255, 255, 255);

            if (_states.TryGetValue(ctrl, out var existing))
            {
                existing.HighlightColor = color;
                existing.Speed          = speed;
                existing.BandWidth      = bandWidth;
                existing.CornerRadius   = cornerRadius;
                existing.Loop           = true;
                existing.TargetAlpha    = 1f;
                _timer.Start();
                return;
            }

            var state = new ShimmerState
            {
                Position       = -bandWidth,
                Speed          = speed,
                BandWidth      = bandWidth,
                HighlightColor = color,
                Alpha          = 0f,
                TargetAlpha    = 1f,
                Loop           = true,
                CornerRadius   = cornerRadius,
            };
            _states[ctrl] = state;

            ctrl.Disposed += OnDisposed;
            _timer.Start();
        }

        public static void ApplyHoverShimmer(
            Control ctrl,
            Color?  highlightColor = null,
            float   speed          = 0.018f,
            float   bandWidth      = 0.40f,
            int     cornerRadius   = 8)
        {
            var color = highlightColor ?? Color.FromArgb(255, 255, 255);

            if (!_states.ContainsKey(ctrl))
            {
                var state = new ShimmerState
                {
                    Position       = -bandWidth,
                    Speed          = speed,
                    BandWidth      = bandWidth,
                    HighlightColor = color,
                    Alpha          = 0f,
                    TargetAlpha    = 0f,
                    Loop           = false,
                    CornerRadius   = cornerRadius,
                };
                _states[ctrl] = state;
                ctrl.MouseEnter += OnMouseEnter;
                ctrl.MouseLeave += OnMouseLeave;
                ctrl.Disposed   += OnDisposed;
            }
            else
            {
                var s = _states[ctrl];
                s.HighlightColor = color;
                s.Speed          = speed;
                s.BandWidth      = bandWidth;
                s.CornerRadius   = cornerRadius;
                s.Loop           = false;
            }
        }

        public static void StopShimmer(Control ctrl)
        {
            if (_states.TryGetValue(ctrl, out var state))
            {
                state.TargetAlpha = 0f;
                _timer.Start();
            }
        }

        public static void DrawShimmer(Graphics g, Control ctrl, Rectangle bounds)
        {
            if (!_states.TryGetValue(ctrl, out var state)) return;
            if (state.Alpha < 0.01f) return;
            DrawShimmerCore(g, bounds, state);
        }

        // ── Core drawing ───────────────────────────────────────────────────

        private static void DrawShimmerCore(Graphics g, Rectangle bounds, ShimmerState state)
        {
            if (bounds.Width <= 0 || bounds.Height <= 0) return;

            g.SmoothingMode = SmoothingMode.AntiAlias;

            using var clipPath = RoundedPath(bounds, state.CornerRadius);
            var savedClip = g.Clip;
            g.SetClip(clipPath);

            float bandPx  = state.BandWidth * bounds.Width;
            float centerX = bounds.X + state.Position * bounds.Width;
            float left    = centerX - bandPx * 0.5f;
            float right   = centerX + bandPx * 0.5f;

            var gradRect = new RectangleF(left - 1, bounds.Y, right - left + 2, bounds.Height);
            if (gradRect.Width < 2) gradRect.Width = 2;

            int baseAlpha = Clamp((int)(state.Alpha * 55), 0, 120);

            using var brush = new LinearGradientBrush(
                new PointF(left,  bounds.Y),
                new PointF(right, bounds.Y),
                Color.Transparent,
                Color.Transparent)
            {
                InterpolationColors = new ColorBlend
                {
                    Colors = new[]
                    {
                        Color.Transparent,
                        Color.FromArgb(baseAlpha,     state.HighlightColor),
                        Color.FromArgb(baseAlpha + 30, state.HighlightColor),
                        Color.FromArgb(baseAlpha,     state.HighlightColor),
                        Color.Transparent,
                    },
                    Positions = new[] { 0f, 0.2f, 0.5f, 0.8f, 1f }
                }
            };

            g.FillRectangle(brush, bounds);

            g.Clip = savedClip;
            savedClip.Dispose();
        }

        // ── Event handlers ─────────────────────────────────────────────────

        private static void OnMouseEnter(object? sender, EventArgs e)
        {
            if (sender is Control ctrl && _states.TryGetValue(ctrl, out var state))
            {
                state.Position    = -state.BandWidth;
                state.TargetAlpha = 1f;
                _timer.Start();
            }
        }

        private static void OnMouseLeave(object? sender, EventArgs e)
        {
            if (sender is Control ctrl && _states.TryGetValue(ctrl, out var state))
                state.TargetAlpha = 0f;
        }

        private static void OnDisposed(object? sender, EventArgs e)
        {
            if (sender is Control ctrl)
            {
                ctrl.MouseEnter -= OnMouseEnter;
                ctrl.MouseLeave -= OnMouseLeave;
                ctrl.Disposed   -= OnDisposed;
                _states.Remove(ctrl);
            }
        }

        // ── Helpers ────────────────────────────────────────────────────────

        private static GraphicsPath RoundedPath(Rectangle rect, int radius)
        {
            radius = Clamp(radius, 1, Math.Min(rect.Width, rect.Height) / 2);
            int d  = radius * 2;
            var p  = new GraphicsPath();
            p.AddArc(rect.X,          rect.Y,          d, d, 180, 90);
            p.AddArc(rect.Right - d,  rect.Y,          d, d, 270, 90);
            p.AddArc(rect.Right - d,  rect.Bottom - d, d, d,   0, 90);
            p.AddArc(rect.X,          rect.Bottom - d, d, d,  90, 90);
            p.CloseFigure();
            return p;
        }

        private static int Clamp(int v, int lo, int hi)
            => Math.Max(lo, Math.Min(hi, v));
    }
}
