using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace PersonalFinanceApp.UI.Forms
{
    internal sealed class RoundedTextBox : UserControl
    {
        private const int Radius = 10;

        private static readonly Color BgColor       = Color.FromArgb(0x2A, 0x2A, 0x40);
        private static readonly Color BorderIdle    = Color.FromArgb(80, 80, 120);
        private static readonly Color BorderFocused = Color.FromArgb(200, 137, 180, 250);

        // ── Win32: placeholder banner ──────────────────────────────────────
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern bool SendMessage(IntPtr hWnd, int msg, bool wParam, string lParam);
        private const int EM_SETCUEBANNER = 0x1501;

        // ── Win32: internal text margin ────────────────────────────────────
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
        private const uint EM_SETMARGINS   = 0x00D3;
        private const int  EC_LEFTMARGIN   = 0x0001;
        private const int  EC_RIGHTMARGIN  = 0x0002;

        // ── State ──────────────────────────────────────────────────────────
        private bool   _focused;
        private string _placeholder = "";

        // ── Public surface ─────────────────────────────────────────────────
        public readonly TextBox InnerBox;

        // Delegated properties so callers can use RoundedTextBox like a TextBox
        public new string Text
        {
            get => InnerBox.Text;
            set => InnerBox.Text = value;
        }
        public new Font Font
        {
            get => InnerBox.Font;
            set { base.Font = value; InnerBox.Font = value; }
        }
        public int  MaxLength    { get => InnerBox.MaxLength;    set => InnerBox.MaxLength    = value; }
        public char PasswordChar { get => InnerBox.PasswordChar; set => InnerBox.PasswordChar = value; }

        public string PlaceholderText
        {
            get => _placeholder;
            set
            {
                _placeholder = value;
                if (InnerBox.IsHandleCreated && !string.IsNullOrEmpty(value))
                    SendMessage(InnerBox.Handle, EM_SETCUEBANNER, true, value);
            }
        }

        // ── Constructor ─────────────────────────────────────────────────────
        public RoundedTextBox()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.UserPaint             |
                ControlStyles.ResizeRedraw, true);

            BackColor = BgColor;
            // Padding gives the InnerBox 8px horizontal and 5px vertical breathing room
            // so its text doesn't touch the rounded arcs.
            Padding = new Padding(8, 5, 8, 5);

            InnerBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor   = BgColor,
                ForeColor   = Color.White,
                Dock        = DockStyle.Fill,
            };

            // Apply placeholder and margins as soon as the native handle exists
            InnerBox.HandleCreated += (_, _) =>
            {
                if (!string.IsNullOrEmpty(_placeholder))
                    SendMessage(InnerBox.Handle, EM_SETCUEBANNER, true, _placeholder);
                ApplyTextMargins();
            };

            // Focus change → redraw border with the correct colour/thickness
            InnerBox.Enter += (_, _) => { _focused = true;  Invalidate(); };
            InnerBox.Leave += (_, _) => { _focused = false; Invalidate(); };

            Controls.Add(InnerBox);
        }

        // ── Forward Tab: when UserControl itself receives focus, pass it into InnerBox ──
        protected override void OnEnter(EventArgs e)
        {
            base.OnEnter(e);
            InnerBox.Focus();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            UpdateRegion();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateRegion();
        }

        private void UpdateRegion()
        {
            if (Width <= 0 || Height <= 0) return;
            using var path = MakeRoundedPath(new Rectangle(0, 0, Width, Height), Radius);
            Region = new Region(path);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode   = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            var bounds = new Rectangle(0, 0, Width, Height);

            using var path = MakeRoundedPath(bounds, Radius);

            // 1. Fill — renders behind the InnerBox (native control paints over this in its area)
            using var fill = new SolidBrush(BgColor);
            g.FillPath(fill, path);

            // 2. Border — drawn on the frame outside the InnerBox's Padding zone
            var   borderColor = _focused ? BorderFocused : BorderIdle;
            float thickness   = _focused ? 2f : 1f;
            using var pen = new Pen(borderColor, thickness);
            g.DrawPath(pen, path);
        }

        // ── EM_SETMARGINS: push text inward from the rounded arcs ─────────
        private void ApplyTextMargins()
        {
            const int margin = 4;
            var lParam = (IntPtr)(margin | (margin << 16));
            SendMessage(InnerBox.Handle, EM_SETMARGINS,
                        (IntPtr)(EC_LEFTMARGIN | EC_RIGHTMARGIN), lParam);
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
