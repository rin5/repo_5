using System.Drawing.Drawing2D;

namespace PersonalFinanceApp.Helpers.UIEffects.Advanced
{
    public static class ElevationRenderer
    {
        // ── Elevation level descriptors ────────────────────────────────────
        private readonly struct ElevationDef
        {
            public readonly int NearOffsetY;   // near shadow Y offset (px)
            public readonly int NearDepth;     // near shadow layers
            public readonly int NearAlpha;     // near shadow base alpha
            public readonly int FarOffsetY;    // far shadow Y offset (px)
            public readonly int FarDepth;      // far shadow layers (spread)
            public readonly int FarAlpha;      // far shadow base alpha

            public ElevationDef(int nearOffY, int nearDepth, int nearAlpha,
                                int farOffY,  int farDepth,  int farAlpha)
            {
                NearOffsetY = nearOffY; NearDepth = nearDepth; NearAlpha = nearAlpha;
                FarOffsetY  = farOffY;  FarDepth  = farDepth;  FarAlpha  = farAlpha;
            }
        }

        // Levels 0-5  (index = elevation level)
        // Reduced alpha for realistic appearance; directional offset applied at draw time.
        private static readonly ElevationDef[] Levels =
        {
            new(0, 0,  0,   0, 0,  0),   // 0 – flat, no shadow
            new(1, 2, 32,   2, 4, 13),   // 1 – subtle card lift
            new(2, 3, 40,   4, 6, 17),   // 2 – card
            new(3, 5, 46,   6, 9, 21),   // 3 – raised button
            new(5, 7, 52,   9,13, 25),   // 4 – modal / dialog
            new(7, 9, 58,  12,18, 30),   // 5 – floating / tooltip
        };

        // ── Per-control state ──────────────────────────────────────────────
        private sealed class CtrlState
        {
            public float Current;    // current animated level (float, 0-5)
            public float Target;     // target level
            public int BaseLevel;    // resting level assigned by caller
            public int HoverLevel;   // level on hover (BaseLevel + 2, capped at 5)
            public int CornerRadius; // for matching the host control's shape
        }

        private static readonly Dictionary<Control, CtrlState> _states = new();

        // ── Shared timer (one timer for ALL controls) ──────────────────────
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
                if (Math.Abs(state.Current - state.Target) < 0.02f)
                {
                    state.Current = state.Target;
                    continue;
                }

                state.Current += (state.Target - state.Current) * 0.15f;
                anyActive = true;

                var ctrl = kv.Key;
                if (ctrl.IsHandleCreated && !ctrl.IsDisposed)
                    ctrl.Invalidate();
            }

            if (!anyActive) _timer.Stop();
        }

        // ── Public API ─────────────────────────────────────────────────────

        public static void ApplyElevation(Control ctrl, int level, int cornerRadius = 8)
        {
            level = Clamp(level, 0, 5);

            if (_states.TryGetValue(ctrl, out var existing))
            {
                existing.BaseLevel    = level;
                existing.HoverLevel   = Clamp(level + 2, 0, 5);
                existing.Target       = level;
                existing.CornerRadius = cornerRadius;
                return;
            }

            var state = new CtrlState
            {
                Current       = level,
                Target        = level,
                BaseLevel     = level,
                HoverLevel    = Clamp(level + 2, 0, 5),
                CornerRadius  = cornerRadius
            };
            _states[ctrl] = state;

            ctrl.MouseEnter += OnMouseEnter;
            ctrl.MouseLeave += OnMouseLeave;
            ctrl.Disposed   += OnDisposed;
        }

        public static void DrawElevation(Graphics g, Control ctrl, Rectangle bounds)
        {
            if (!_states.TryGetValue(ctrl, out var state)) return;
            DrawElevationAtLevel(g, bounds, state.Current, state.CornerRadius);
        }

        public static void DrawElevationAtLevel(Graphics g, Rectangle bounds, float level, int cornerRadius = 8)
        {
            if (level < 0.05f) return;

            // Interpolate between adjacent int levels
            int lo = (int)Math.Floor(level);
            int hi = Math.Min(lo + 1, 5);
            float t = level - lo;

            var dLo = Levels[lo];
            var dHi = Levels[hi];

            int nearOffY  = (int)Lerp(dLo.NearOffsetY, dHi.NearOffsetY, t);
            int nearDepth = Math.Max(1, (int)Lerp(dLo.NearDepth,  dHi.NearDepth,  t));
            int nearAlpha = (int)Lerp(dLo.NearAlpha,  dHi.NearAlpha,  t);
            int farOffY   = (int)Lerp(dLo.FarOffsetY,  dHi.FarOffsetY,  t);
            int farDepth  = Math.Max(1, (int)Lerp(dLo.FarDepth,   dHi.FarDepth,   t));
            int farAlpha  = (int)Lerp(dLo.FarAlpha,   dHi.FarAlpha,   t);

            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Far shadow (spread, soft) — drawn first (below near); slight rightward bias
            if (farDepth > 0 && farAlpha > 0)
                DrawShadowPass(g, bounds, cornerRadius, farDepth, farAlpha, 1, farOffY);

            // Near shadow (tight, sharper); more pronounced bottom-right to simulate top-left light
            if (nearDepth > 0 && nearAlpha > 0)
                DrawShadowPass(g, bounds, cornerRadius, nearDepth, nearAlpha, 2, nearOffY);
        }

        // ── Internal helpers ───────────────────────────────────────────────

        private static void DrawShadowPass(
            Graphics g, Rectangle bounds, int radius,
            int depth, int baseAlpha, int offX, int offY)
        {
            for (int i = depth; i >= 1; i--)
            {
                float ratio = (float)i / depth;
                int alpha = Clamp((int)(baseAlpha * ratio * ratio), 0, 255);
                if (alpha == 0) continue;

                int expand = i;
                var r = new Rectangle(
                    bounds.X - expand + offX,
                    bounds.Y - expand + offY,
                    bounds.Width  + expand * 2,
                    bounds.Height + expand * 2);

                using var path = RoundedPath(r, radius + expand);
                using var brush = new SolidBrush(Color.FromArgb(alpha, 0, 0, 0));
                g.FillPath(brush, path);
            }
        }

        private static GraphicsPath RoundedPath(Rectangle rect, int radius)
        {
            radius = Clamp(radius, 1, Math.Min(rect.Width, rect.Height) / 2);
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(rect.X,           rect.Y,            d, d, 180, 90);
            path.AddArc(rect.Right - d,   rect.Y,            d, d, 270, 90);
            path.AddArc(rect.Right - d,   rect.Bottom - d,   d, d,   0, 90);
            path.AddArc(rect.X,           rect.Bottom - d,   d, d,  90, 90);
            path.CloseFigure();
            return path;
        }

        private static void OnMouseEnter(object? sender, EventArgs e)
        {
            if (sender is Control ctrl && _states.TryGetValue(ctrl, out var state))
            {
                state.Target = state.HoverLevel;
                _timer.Start();
            }
        }

        private static void OnMouseLeave(object? sender, EventArgs e)
        {
            if (sender is Control ctrl && _states.TryGetValue(ctrl, out var state))
            {
                state.Target = state.BaseLevel;
                _timer.Start();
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

        private static float Lerp(float a, float b, float t) => a + (b - a) * t;
        private static int Clamp(int v, int min, int max) => Math.Max(min, Math.Min(max, v));
        private static int Clamp(int v, int min, int max, bool _) => Clamp(v, min, max);
    }
}
