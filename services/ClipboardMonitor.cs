
using System;
using System.Runtime.InteropServices;
using System.IO;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media.Imaging;

namespace ClipVault.Services
{
    public class ClipboardMonitor : IDisposable
    {
        private const int WM_CLIPBOARDUPDATE = 0x031D;

        private readonly Window window;
        private readonly HwndSource source;

        public event Action<string>? ClipboardTextChanged;
        public event Action<byte[]>? ClipboardImageChanged;

        public ClipboardMonitor(Window window)
        {
            this.window = window;

            source = HwndSource.FromHwnd(
                new WindowInteropHelper(window).Handle
            );

            source.AddHook(WindowHook);

            AddClipboardFormatListener(source.Handle);
        }

        private IntPtr WindowHook(
            IntPtr hwnd,
            int msg,
            IntPtr wParam,
            IntPtr lParam,
            ref bool handled)
        {
            if (msg == WM_CLIPBOARDUPDATE)
            {
                ReadClipboard();
            }

            return IntPtr.Zero;
        }

        private void ReadClipboard()
        {
            try
            {
                if (System.Windows.Clipboard.ContainsImage())
                {
                    var image = System.Windows.Clipboard.GetImage();
                    if (image is not null)
                    {
                        var encoder = new PngBitmapEncoder();
                        encoder.Frames.Add(BitmapFrame.Create(image));
                        using var stream = new MemoryStream();
                        encoder.Save(stream);
                        ClipboardImageChanged?.Invoke(stream.ToArray());
                    }
                }
                else if (System.Windows.Clipboard.ContainsText())
                {
                    string text = System.Windows.Clipboard.GetText();

                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        ClipboardTextChanged?.Invoke(text);
                    }
                }
            }
            catch
            {
                // Clipboard may temporarily be unavailable
            }
        }

        public void Dispose()
        {
            RemoveClipboardFormatListener(source.Handle);
            source.RemoveHook(WindowHook);
        }

        [DllImport("user32.dll")]
        private static extern bool AddClipboardFormatListener(IntPtr hwnd);

        [DllImport("user32.dll")]
        private static extern bool RemoveClipboardFormatListener(IntPtr hwnd);
    }
}
