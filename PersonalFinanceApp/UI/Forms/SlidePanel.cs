using System.Drawing.Drawing2D;

namespace PersonalFinanceApp.UI.Forms
{
    internal sealed class SlidePanel : Panel
    {
        public SlidePanel()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // Let WinForms render the BackgroundImage (set externally via Properties.Resources.anhnen)
            base.OnPaintBackground(e);

            // Dark overlay so text is legible over the image
            using var overlay = new SolidBrush(Color.FromArgb(100, 0, 0, 0));
            e.Graphics.FillRectangle(overlay, ClientRectangle);
        }
    }
}
