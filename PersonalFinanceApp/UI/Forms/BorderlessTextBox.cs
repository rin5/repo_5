using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.InteropServices;

namespace PersonalFinanceApp.UI.Forms
{
    internal sealed class BorderlessTextBox : TextBox
    {
        private const int CornerRadius = 10;  // 10px — matches instruct spec
        private const int TextHMargin  = 6;   // 6px — within the 5-8px spec

        // Must match WrapPanel_Paint fill exactly — 1 unit difference = visible hairline
        private static readonly Color BgColor = Color.FromArgb(0x2A, 0x2A, 0x40);

        // ── Win32: internal text margin ────────────────────────────────────
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint msg,
                                                 IntPtr wParam, IntPtr lParam);
        private const uint EM_SETMARGINS  = 0x00D3;
        private const int  EC_LEFTMARGIN  = 0x0001;
        private const int  EC_RIGHTMARGIN = 0x0002;

        // ── Constructor ────────────────────────────────────────────────────
        public BorderlessTextBox()
        {
            BorderStyle = BorderStyle.None;
            BackColor   = BgColor;
            AutoSize    = false;

            // Enable double-buffering for the native control via the non-public property.
            // Reduces the one-frame flicker that can appear on focus gain/loss.
            typeof(Control)
                .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(this, true);
        }

        // ── Handle created ─────────────────────────────────────────────────
        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            // Re-enforce — Designer may have reset these after the constructor ran
            BorderStyle = BorderStyle.None;
            BackColor   = BgColor;

            UpdateRoundedRegion();
            ApplyTextMargins();
        }

        // ── Resize: Region must match new size on every layout pass ────────
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateRoundedRegion();
        }
        private void UpdateRoundedRegion()
        {
            if (Width <= 0 || Height <= 0) return;
            var path = MakeRoundedPath(new Rectangle(0, 0, Width, Height), CornerRadius);
            Region   = new Region(path);
            path.Dispose();
        }

        // ── Text margins: push text inward to clear the rounded arcs ───────
        private void ApplyTextMargins()
        {
            // MAKELONG(left, right): left margin in low word, right in high word.
            var lParam = (IntPtr)(TextHMargin | (TextHMargin << 16));
            SendMessage(Handle, EM_SETMARGINS,
                        (IntPtr)(EC_LEFTMARGIN | EC_RIGHTMARGIN), lParam);
        }

        // ── Focus repaint: cover any leaked native border immediately ───────
        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Parent?.Invalidate();
            Parent?.Update();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Parent?.Invalidate();
            Parent?.Update();
        }

        // ── Shared helper ──────────────────────────────────────────────────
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
    }
}
