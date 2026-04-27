using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WinampPlayer
{
    public static class NativeMethods
    {

        [DllImport("Gdi32.dll")]
        private static extern IntPtr CreateRoundRectRgn(int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("user32.dll")]
        public static extern int ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hwnd, int msg, int wParam, int lParam);

        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;

        public static void ApplyRoundedCorners(Form form, int radius = 20)
        {
            IntPtr hRgn = CreateRoundRectRgn(0, 0, form.Width, form.Height, radius, radius);
            form.Region = Region.FromHrgn(hRgn);

            try
            {
                int preference = 2;
                DwmSetWindowAttribute(form.Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref preference, sizeof(int));
            }
            catch { }
        }

        internal static void SetCaptionColor(IntPtr handle, Color borderColor)
        {
            
        }
    }
}