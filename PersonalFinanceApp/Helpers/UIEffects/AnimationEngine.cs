namespace PersonalFinanceApp.Helpers.UIEffects
{
    public class AnimationEngine : IDisposable
    {
        private readonly System.Windows.Forms.Timer _timer;
        private float _current;
        private float _target;
        private float _speed;
        private Action<float>? _onUpdate;
        private Action? _onComplete;
        private bool _disposed;

        public float Value => _current;
        public bool IsRunning => _timer.Enabled;

        public AnimationEngine(int intervalMs = 16)
        {
            _timer = new System.Windows.Forms.Timer { Interval = intervalMs };
            _timer.Tick += OnTick;
        }

        // Animate a float from current value toward target
        public void AnimateTo(float from, float to, float speed, Action<float> onUpdate, Action? onComplete = null)
        {
            _current = from;
            _target = to;
            _speed = Math.Max(0.01f, speed);
            _onUpdate = onUpdate;
            _onComplete = onComplete;
            _timer.Start();
        }

        // Animate a float, keeping current value and changing only target
        public void AnimateTo(float to, float speed, Action<float> onUpdate, Action? onComplete = null)
        {
            _target = to;
            _speed = Math.Max(0.01f, speed);
            _onUpdate = onUpdate;
            _onComplete = onComplete;
            if (!_timer.Enabled) _timer.Start();
        }

        private void OnTick(object? sender, EventArgs e)
        {
            _current = EaseInOut(_current, _target, _speed);

            _onUpdate?.Invoke(_current);

            if (Math.Abs(_current - _target) < 0.001f)
            {
                _current = _target;
                _onUpdate?.Invoke(_current);
                _timer.Stop();
                _onComplete?.Invoke();
            }
        }

        // EaseInOut lerp: smooth acceleration and deceleration
        public static float EaseInOut(float current, float target, float speed)
        {
            return current + (target - current) * Clamp01(speed);
        }

        // Linear lerp
        public static float Lerp(float a, float b, float t)
        {
            return a + (b - a) * Clamp01(t);
        }

        // Smoothstep easing (0 → 1)
        public static float SmoothStep(float t)
        {
            t = Clamp01(t);
            return t * t * (3f - 2f * t);
        }

        // Interpolate between two colors
        public static Color LerpColor(Color a, Color b, float t)
        {
            t = Clamp01(t);
            return Color.FromArgb(
                (int)(a.A + (b.A - a.A) * t),
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t)
            );
        }

        // Fade a control in or out by animating its opacity (Form only) or via a Panel approach
        public void FadeIn(Form form, float speed = 0.08f)
        {
            form.Opacity = 0;
            form.Visible = true;
            AnimateTo(0f, 1f, speed, v => form.Opacity = v);
        }

        public void FadeOut(Form form, float speed = 0.08f, Action? onDone = null)
        {
            AnimateTo((float)form.Opacity, 0f, speed, v => form.Opacity = v, onDone);
        }

        // Slide a control horizontally from offsetX to 0
        public void SlideIn(Control control, int fromOffsetX, float speed = 0.12f)
        {
            var baseLeft = control.Left;
            control.Left = baseLeft + fromOffsetX;
            AnimateTo(fromOffsetX, 0f, speed, v =>
            {
                control.Left = baseLeft + (int)v;
            });
        }

        public void Stop()
        {
            _timer.Stop();
        }

        private static float Clamp01(float v) => Math.Max(0f, Math.Min(1f, v));

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _timer.Stop();
            _timer.Dispose();
        }
    }
}
