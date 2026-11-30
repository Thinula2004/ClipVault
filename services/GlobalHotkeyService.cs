using System;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace ClipVault.Services
{
    public class GlobalHotkeyService : IDisposable
    {
        private const int HOTKEY_ID = 9000;
        private const int WM_HOTKEY = 0x0312;

        private const uint MOD_CONTROL = 0x0002;
        private const uint MOD_WIN = 0x0008;

        private const uint VK_Z = 0x5A;

        private readonly IntPtr windowHandle;
        private readonly HwndSource source;

        public event Action? HotkeyPressed;

        public GlobalHotkeyService(IntPtr handle)
        {
            windowHandle = handle;

            source = HwndSource.FromHwnd(windowHandle);
            source.AddHook(WindowHook);

            bool registered = RegisterHotKey(
                windowHandle,
                HOTKEY_ID,
                MOD_CONTROL | MOD_WIN,
                VK_Z
            );

            if (!registered)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Failed to register global hotkey."
                );
            }
        }

        private IntPtr WindowHook(
            IntPtr hwnd,
            int msg,
            IntPtr wParam,
            IntPtr lParam,
            ref bool handled)
        {
            if (msg == WM_HOTKEY && wParam.ToInt32() == HOTKEY_ID)
            {
                HotkeyPressed?.Invoke();
                handled = true;
            }

            return IntPtr.Zero;
        }

        public void Dispose()
        {
            UnregisterHotKey(windowHandle, HOTKEY_ID);
            source.RemoveHook(WindowHook);
        }

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(
            IntPtr hWnd,
            int id,
            uint fsModifiers,
            uint vk
        );

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(
            IntPtr hWnd,
            int id
        );
    }
}