using System.Drawing.Drawing2D;

namespace PersonalFinanceApp.Helpers.UIEffects.Advanced
{
    public static class InteractionEffects
    {
        // ── Per-control state ──────────────────────────────────────────────
        private sealed class InteractState
        {
            public float LiftCurrent;
            public float LiftTarget;
            public float LiftMax;

            public float ScaleCurrent;
            public float ScaleTarget;
            public float PressScale;

            public Point  OriginalLocation;
            public bool   LocationSaved;

            public bool IsHovered;
            public bool IsPressed;
        }

        private static readonly Dictionary<Control, InteractState> _states = new();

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
                var ctrl  = kv.Key;

                bool changed = false;

                // ── Lift animation ──────────────────────────────────────
                float prevLift = state.LiftCurrent;
                state.LiftCurrent += (state.LiftTarget - state.LiftCurrent) * 0.18f;
                if (Math.Abs(state.LiftCurrent - state.LiftTarget) < 0.2f)
                    state.LiftCurrent = state.LiftTarget;

                if (Math.Abs(state.LiftCurrent - prevLift) > 0.05f)
                {
                    changed = true;
                    if (ctrl.IsHandleCreated && !ctrl.IsDisposed)
                    {
                        if (!state.LocationSaved)
                        {
                            state.OriginalLocation = ctrl.Location;
                            state.LocationSaved    = true;
                        }
                        int newY = state.OriginalLocation.Y + (int)Math.Round(state.LiftCurrent);
                        if (ctrl.Location.Y != newY)
                            ctrl.Location = new Point(ctrl.Location.X, newY);
                    }
                }

                // ── Scale animation ─────────────────────────────────────
                float prevScale = state.ScaleCurrent;
                state.ScaleCurrent += (state.ScaleTarget - state.ScaleCurrent) * 0.20f;
                if (Math.Abs(state.ScaleCurrent - state.ScaleTarget) < 0.001f)
                    state.ScaleCurrent = state.ScaleTarget;

                if (Math.Abs(state.ScaleCurrent - prevScale) > 0.0005f)
                {
                    changed = true;
                    if (ctrl.IsHandleCreated && !ctrl.IsDisposed)
                        ctrl.Invalidate();
                }

                if (changed) anyActive = true;
            }

            if (!anyActive) _timer.Stop();
        }

        // ── Public API ─────────────────────────────────────────────────────

        public static void Attach(Control ctrl, float liftPx = 3f, float pressScale = 0.96f)
        {
            if (_states.ContainsKey(ctrl))
            {
                var ex = _states[ctrl];
                ex.LiftMax    = liftPx;
                ex.PressScale = pressScale;
                return;
            }

            var state = new InteractState
            {
                LiftCurrent     = 0f,
                LiftTarget      = 0f,
                LiftMax         = liftPx,
                ScaleCurrent    = 1f,
                ScaleTarget     = 1f,
                PressScale      = pressScale,
                IsHovered       = false,
                IsPressed       = false,
                LocationSaved   = false,
            };
            _states[ctrl] = state;

            ctrl.MouseEnter += OnMouseEnter;
            ctrl.MouseLeave += OnMouseLeave;
            ctrl.MouseDown  += OnMouseDown;
            ctrl.MouseUp    += OnMouseUp;
            ctrl.Disposed   += OnDisposed;

            ctrl.Paint += OnPaint;
        }

        public static void ApplyScaleTransform(Graphics g, Control ctrl)
        {
            if (!_states.TryGetValue(ctrl, out var state)) return;
            if (Math.Abs(state.ScaleCurrent - 1f) < 0.001f) return;

            float s  = state.ScaleCurrent;
            float cx = ctrl.Width  / 2f;
            float cy = ctrl.Height / 2f;

            g.TranslateTransform(cx, cy);
            g.ScaleTransform(s, s);
            g.TranslateTransform(-cx, -cy);
        }

        public static float GetScale(Control ctrl)
            => _states.TryGetValue(ctrl, out var state) ? state.ScaleCurrent : 1f;

        public static float GetLift(Control ctrl)
            => _states.TryGetValue(ctrl, out var state) ? state.LiftCurrent : 0f;

        // ── Event handlers ─────────────────────────────────────────────────

        private static void OnMouseEnter(object? sender, EventArgs e)
        {
            if (sender is Control ctrl && _states.TryGetValue(ctrl, out var state))
            {
                state.IsHovered  = true;
                state.LiftTarget = -state.LiftMax;
                _timer.Start();
            }
        }

        private static void OnMouseLeave(object? sender, EventArgs e)
        {
            if (sender is Control ctrl && _states.TryGetValue(ctrl, out var state))
            {
                state.IsHovered  = false;
                state.IsPressed  = false;
                state.LiftTarget  = 0f;
                state.ScaleTarget = 1f;
                _timer.Start();
            }
        }

        private static void OnMouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            if (sender is Control ctrl && _states.TryGetValue(ctrl, out var state))
            {
                state.IsPressed   = true;
                state.LiftTarget  = 0f;
                state.ScaleTarget = state.PressScale;
                _timer.Start();
            }
        }

        private static void OnMouseUp(object? sender, MouseEventArgs e)
        {
            if (sender is Control ctrl && _states.TryGetValue(ctrl, out var state))
            {
                state.IsPressed   = false;
                state.LiftTarget  = state.IsHovered ? -state.LiftMax : 0f;
                state.ScaleTarget = 1f;
                _timer.Start();
            }
        }

        private static void OnPaint(object? sender, PaintEventArgs e)
        {
            if (sender is not Control ctrl) return;
            if (!_states.TryGetValue(ctrl, out var state)) return;
            if (Math.Abs(state.ScaleCurrent - 1f) < 0.001f) return;

            ApplyScaleTransform(e.Graphics, ctrl);
        }

        private static void OnDisposed(object? sender, EventArgs e)
        {
            if (sender is Control ctrl)
            {
                ctrl.MouseEnter -= OnMouseEnter;
                ctrl.MouseLeave -= OnMouseLeave;
                ctrl.MouseDown  -= OnMouseDown;
                ctrl.MouseUp    -= OnMouseUp;
                ctrl.Paint      -= OnPaint;
                ctrl.Disposed   -= OnDisposed;

                if (_states.TryGetValue(ctrl, out var state) && state.LocationSaved)
                {
                    if (!ctrl.IsDisposed)
                        ctrl.Location = state.OriginalLocation;
                }

                _states.Remove(ctrl);
            }
        }
    }
}
