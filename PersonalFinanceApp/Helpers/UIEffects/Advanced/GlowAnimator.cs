using System.Drawing.Drawing2D;

namespace PersonalFinanceApp.Helpers.UIEffects.Advanced
{
    public static class GlowAnimator
    {
        // ── Per-control state ──────────────────────────────────────────────
        private sealed class GlowState
        {
            public Color GlowColor;
            public int   Radius;          // max glow spread (px)
            public int   CornerRadius;
            public float Alpha;           // current alpha  0-1
            public float TargetAlpha;     // lerp target
            public bool  PulseActive;
            public float PulsePhase;      // 0 – 2π, advances each tick
            public float PulseSpeed;      // radians per tick (~0.05)
            public bool  Visible;         // glow shown at all
        }

        private static readonly Dictionary<Control, GlowState> _states = new();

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
                if (!state.Visible) continue;

                bool changed = false;

                // Pulse: sine wave drives alpha
                if (state.PulseActive)
                {
                    state.PulsePhase += state.PulseSpeed;
                    if (state.PulsePhase > MathF.Tau) state.PulsePhase -= MathF.Tau;
                    float sine = (MathF.Sin(state.PulsePhase) + 1f) * 0.5f; // 0-1
                    state.Alpha = 0.25f + sine * 0.75f;                       // 0.25 – 1.0
                    changed = true;
                }
                else
                {
                    // Hover fade-in / fade-out
                    float prev = state.Alpha;
                    state.Alpha += (state.TargetAlpha - state.Alpha) * 0.14f;
                    if (Math.Abs(state.Alpha - state.TargetAlpha) < 0.005f)
                        state.Alpha = state.TargetAlpha;
                    changed = Math.Abs(state.Alpha - prev) > 0.002f;
                }

                if (changed)
                {
                    anyActive = true;
                    var ctrl = kv.Key;
                    if (ctrl.IsHandleCreated && !ctrl.IsDisposed)
                        ctrl.Invalidate();
                }
            }

            if (!anyActive) _timer.Stop();
        }

        // ── Public API ─────────────────────────────────────────────────────

        public static void ApplyGlow(
            Control ctrl,
            Color? glowColor = null,
            int radius = 10,
            int cornerRadius = 8)
        {
            var color = glowColor ?? Color.FromArgb(0, 120, 212);

            if (_states.TryGetValue(ctrl, out var existing))
            {
                existing.GlowColor    = color;
                existing.Radius       = radius;
                existing.CornerRadius = cornerRadius;
                return;
            }

            var state = new GlowState
            {
                GlowColor    = color,
                Radius       = radius,
                CornerRadius = cornerRadius,
                Alpha        = 0f,
                TargetAlpha  = 0f,
                PulseActive  = false,
                PulsePhase   = 0f,
                PulseSpeed   = 0.05f,
                Visible      = false,
            };
            _states[ctrl] = state;

            ctrl.MouseEnter += OnMouseEnter;
            ctrl.MouseLeave += OnMouseLeave;
            ctrl.Disposed   += OnDisposed;
        }

        public static void StartPulse(
            Control ctrl,
            Color? glowColor = null,
            int radius = 14,
            int cornerRadius = 8,
            float pulseSpeed = 0.05f)
        {
            if (!_states.ContainsKey(ctrl))
                ApplyGlow(ctrl, glowColor, radius, cornerRadius);

            var state = _states[ctrl];
            if (glowColor.HasValue) state.GlowColor = glowColor.Value;
            state.Radius      = radius;
            state.PulseSpeed  = pulseSpeed;
            state.PulseActive = true;
            state.Visible     = true;
            state.Alpha       = 0f;
            _timer.Start();
        }

        public static void StopPulse(Control ctrl)
        {
            if (!_states.TryGetValue(ctrl, out var state)) return;
            state.PulseActive = false;
            state.TargetAlpha = 0f;
            _timer.Start();
        }

        public static void DrawGlow(Graphics g, Control ctrl, Rectangle bounds)
        {
            if (!_states.TryGetValue(ctrl, out var state)) return;
            if (!state.Visible || state.Alpha < 0.01f) return;
            DrawGlowCore(g, bounds, state.GlowColor, state.Radius, state.CornerRadius, state.Alpha);
        }

        public static void DrawGlowCore(
            Graphics g,
            Rectangle bounds,
            Color glowColor,
            int radius,
            int cornerRadius,
            float alpha)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int layers = radius;
            for (int i = layers; i >= 1; i--)
            {
                float ratio = (float)i / layers;
                // Alpha falls off quadratically outward
                int a = Clamp((int)(255 * alpha * (1f - ratio) * (1f - ratio) * 0.9f), 0, 255);
                if (a < 2) continue;

                int exp = i;
                var r = new Rectangle(
                    bounds.X - exp,
                    bounds.Y - exp,
                    bounds.Width  + exp * 2,
                    bounds.Height + exp * 2);

                using var path  = RoundedPath(r, cornerRadius + exp);
                using var brush = new SolidBrush(Color.FromArgb(a, glowColor));
                g.FillPath(brush, path);
            }
        }

        // ── Internal helpers ───────────────────────────────────────────────

        private static void OnMouseEnter(object? sender, EventArgs e)
        {
            if (sender is Control ctrl && _states.TryGetValue(ctrl, out var state))
            {
                state.Visible     = true;
                state.TargetAlpha = 1f;
                _timer.Start();
            }
        }

        private static void OnMouseLeave(object? sender, EventArgs e)
        {
            if (sender is Control ctrl && _states.TryGetValue(ctrl, out var state))
            {
                if (!state.PulseActive)
                {
                    state.TargetAlpha = 0f;
                    _timer.Start();
                }
            }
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

        private static GraphicsPath RoundedPath(Rectangle rect, int radius)
        {
            radius = Clamp(radius, 1, Math.Min(rect.Width, rect.Height) / 2);
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(rect.X,          rect.Y,          d, d, 180, 90);
            path.AddArc(rect.Right - d,  rect.Y,          d, d, 270, 90);
            path.AddArc(rect.Right - d,  rect.Bottom - d, d, d,   0, 90);
            path.AddArc(rect.X,          rect.Bottom - d, d, d,  90, 90);
            path.CloseFigure();
            return path;
        }

        private static int Clamp(int v, int min, int max)
            => Math.Max(min, Math.Min(max, v));
    }
}
