using System.Runtime.InteropServices;

namespace PersonalFinanceApp.Helpers.UIEffects
{
    public static class WindowEffects
    {
        // DWM attribute IDs
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1 = 19;
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        private const int DWMWA_BORDER_COLOR = 34;
        private const int DWMWA_CAPTION_COLOR = 35;
        private const int DWMWA_NCRENDERING_POLICY = 2;

        private enum DWM_WINDOW_CORNER_PREFERENCE
        {
            DWMWCP_DEFAULT = 0,
            DWMWCP_DONOTROUND = 1,
            DWMWCP_ROUND = 2,
            DWMWCP_ROUNDSMALL = 3
        }

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("dwmapi.dll")]
        private static extern int DwmExtendFrameIntoClientArea(IntPtr hwnd, ref MARGINS pMarInset);

        [DllImport("dwmapi.dll")]
        private static extern int DwmIsCompositionEnabled(out bool pfEnabled);

        [StructLayout(LayoutKind.Sequential)]
        private struct MARGINS
        {
            public int cxLeftWidth;
            public int cxRightWidth;
            public int cyTopHeight;
            public int cyBottomHeight;
        }

        public static void EnableDarkMode(Form form, bool dark = true)
        {
            int value = dark ? 1 : 0;

            // Try Win 11 / Win 10 20H1+ attribute first, fall back to older one
            int hr = DwmSetWindowAttribute(form.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref value, sizeof(int));
            if (hr != 0)
                DwmSetWindowAttribute(form.Handle, DWMWA_USE_IMMERSIVE_DARK_MODE_BEFORE_20H1, ref value, sizeof(int));
        }

        public static void EnableRoundedCorners(Form form, bool small = false)
        {
            int pref = (int)(small
                ? DWM_WINDOW_CORNER_PREFERENCE.DWMWCP_ROUNDSMALL
                : DWM_WINDOW_CORNER_PREFERENCE.DWMWCP_ROUND);

            DwmSetWindowAttribute(form.Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref pref, sizeof(int));
        }

        public static void DisableRoundedCorners(Form form)
        {
            int pref = (int)DWM_WINDOW_CORNER_PREFERENCE.DWMWCP_DONOTROUND;
            DwmSetWindowAttribute(form.Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref pref, sizeof(int));
        }

        public static void EnableShadow(Form form)
        {
            DwmIsCompositionEnabled(out bool enabled);
            if (!enabled) return;

            var margins = new MARGINS { cxLeftWidth = 1, cxRightWidth = 1, cyTopHeight = 1, cyBottomHeight = 1 };
            DwmExtendFrameIntoClientArea(form.Handle, ref margins);
        }

        public static void SetCaptionColor(Form form, Color color)
        {
            // COLORREF = 0x00BBGGRR
            int colorRef = color.R | (color.G << 8) | (color.B << 16);
            DwmSetWindowAttribute(form.Handle, DWMWA_CAPTION_COLOR, ref colorRef, sizeof(int));
        }

        public static void SetBorderColor(Form form, Color color)
        {
            int colorRef = color.R | (color.G << 8) | (color.B << 16);
            DwmSetWindowAttribute(form.Handle, DWMWA_BORDER_COLOR, ref colorRef, sizeof(int));
        }

        public static void ApplyAll(Form form, bool darkMode = true, bool roundedCorners = true, bool shadow = true)
        {
            EnableDarkMode(form, darkMode);
            if (roundedCorners) EnableRoundedCorners(form);
            if (shadow) EnableShadow(form);
        }
    }
}
