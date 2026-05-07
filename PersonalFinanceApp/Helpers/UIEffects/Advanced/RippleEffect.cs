using System.Drawing.Drawing2D;

namespace PersonalFinanceApp.Helpers.UIEffects.Advanced
{
    public static class RippleEffect
    {
        // ── Ripple instance ────────────────────────────────────────────────
        private sealed class Ripple
        {
            public float X;
            public float Y;
            public float Radius; 
            public float MaxRadius;
            public float Alpha;
            public Color Color;
        }

        // ── Per-control state ──────────────────────────────────────────────
        private sealed class CtrlState
        {
            public readonly List<Ripple> Ripples = new();
            public Color RippleColor;
            public float SpeedFactor; // radius growth per tick (px)
        }

        private static readonly Dictionary<Control, CtrlState> _states = new();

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
                if (state.Ripples.Count == 0) continue;

                bool dirty = false;
                for (int i = state.Ripples.Count - 1; i >= 0; i--)
                {
                    var rip = state.Ripples[i];

                    rip.Radius += state.SpeedFactor;

                    float progress = rip.Radius / rip.MaxRadius;
                    rip.Alpha = Clamp01(1f - progress);

                    if (rip.Alpha < 0.01f || rip.Radius >= rip.MaxRadius)
                    {
                        state.Ripples.RemoveAt(i);
                    }

                    dirty = true;
                }

                if (dirty)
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

        public static void Attach(
            Control ctrl,
            Color? rippleColor = null,
            float speedFactor = 6f)
        {
            var color = rippleColor ?? Color.FromArgb(255, 255, 255);

            if (_states.TryGetValue(ctrl, out var existing))
            {
                existing.RippleColor = color;
                existing.SpeedFactor = speedFactor;
                return;
            }

            var state = new CtrlState
            {
                RippleColor = color,
                SpeedFactor = speedFactor
            };
            _states[ctrl] = state;

            ctrl.MouseDown += OnMouseDown;
            ctrl.Disposed  += OnDisposed;

            // Ensure double-buffered painting on the control
            if (ctrl is Panel panel)
                typeof(Panel)
                    .GetProperty("DoubleBuffered",
                        System.Reflection.BindingFlags.Instance |
                        System.Reflection.BindingFlags.NonPublic)
                    ?.SetValue(panel, true);
        }

        public static void DrawRipples(Graphics g, Control ctrl, Rectangle bounds, int cornerRadius = 0)
        {
            if (!_states.TryGetValue(ctrl, out var state)) return;
            if (state.Ripples.Count == 0) return;

            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Clip to rounded bounds so ripple doesn't bleed outside
            GraphicsPath? clip = null;
            Region? oldClip = null;
            if (cornerRadius > 1)
            {
                clip    = RoundedPath(bounds, cornerRadius);
                oldClip = g.Clip;
                g.SetClip(clip);
            }

            foreach (var rip in state.Ripples)
            {
                int alpha = Clamp((int)(rip.Alpha * 80), 0, 255); // semi-transparent
                if (alpha < 2) continue;

                float d = rip.Radius * 2f;
                using var brush = new SolidBrush(Color.FromArgb(alpha, rip.Color));
                g.FillEllipse(brush,
                    rip.X - rip.Radius,
                    rip.Y - rip.Radius,
                    d, d);
            }

            if (cornerRadius > 1 && oldClip != null)
            {
                g.Clip = oldClip;
                clip?.Dispose();
                oldClip.Dispose();
            }
        }

        // ── Internal helpers ───────────────────────────────────────────────

        private static void OnMouseDown(object? sender, MouseEventArgs e)
        {
            if (sender is not Control ctrl) return;
            if (!_states.TryGetValue(ctrl, out var state)) return;
            if (e.Button != MouseButtons.Left) return;

            // Max radius = diagonal of the control so ripple covers entire surface
            float maxR = MathF.Sqrt(
                ctrl.Width  * ctrl.Width +
                ctrl.Height * ctrl.Height);

            var ripple = new Ripple
            {
                X         = e.X,
                Y         = e.Y,
                Radius    = 0f,
                MaxRadius = maxR,
                Alpha     = 1f,
                Color     = state.RippleColor
            };

            state.Ripples.Add(ripple);
            _timer.Start();
        }

        private static void OnDisposed(object? sender, EventArgs e)
        {
            if (sender is Control ctrl)
            {
                ctrl.MouseDown -= OnMouseDown;
                ctrl.Disposed  -= OnDisposed;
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

        private static float Clamp01(float v) => Math.Max(0f, Math.Min(1f, v));
        private static int Clamp(int v, int lo, int hi) => Math.Max(lo, Math.Min(hi, v));
    }
}
