
using System;
using System.Windows.Input;
using System.Windows;
using ClipVault.Services;
using ClipVault.Models;
using Forms = System.Windows.Forms;
using Drawing = System.Drawing;
using System.ComponentModel;

namespace ClipVault
{
    public partial class MainWindow : Window
    {
        private Forms.NotifyIcon? trayIcon;

        private bool allowExit = false;
        private ClipboardMonitor? clipboardMonitor;
        private GlobalHotkeyService? hotkeyService;

        private readonly ClipboardHistoryService historyService = new();

        public MainWindow()
        {
            InitializeComponent();

            OnHistoryChanged();

            InitializeTrayIcon();

            SourceInitialized += MainWindow_SourceInitialized;
            historyService.HistoryChanged += OnHistoryChanged;

            Closing += MainWindow_Closing;

        }

        private void MainWindow_Closing(
            object? sender,
        CancelEventArgs e)
        {
            if (!allowExit)
            {
                e.Cancel = true;
                HideWindow();
            }
            else
            {
                clipboardMonitor?.Dispose();
                hotkeyService?.Dispose();
                trayIcon?.Dispose();
            }
        }

        private void MainWindow_SourceInitialized(object? sender, EventArgs e)
        {
            clipboardMonitor = new ClipboardMonitor(this);
            clipboardMonitor.ClipboardTextChanged += OnClipboardTextChanged;
            clipboardMonitor.ClipboardImageChanged += OnClipboardImageChanged;

            hotkeyService = new GlobalHotkeyService(
                new System.Windows.Interop.WindowInteropHelper(this).Handle
            );

            hotkeyService.HotkeyPressed += ShowWindow;
        }

        private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void HistoryItem_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (sender is not FrameworkElement { DataContext: ClipboardItem item })
            {
                return;
            }

            e.Handled = true;
            if (item.IsImage)
            {
                if (item.CreateImageSource() is { } image)
                {
                    System.Windows.Clipboard.SetImage(image);
                }
            }
            else
            {
                System.Windows.Clipboard.SetText(item.Text);
            }

            WindowState = WindowState.Minimized;
        }

        private void OnClipboardTextChanged(string text)
        {
            historyService.Add(text);
        }

        private void OnClipboardImageChanged(byte[] imageData)
        {
            historyService.AddImage(imageData);
        }

        private void OnHistoryChanged()
        {
            HistoryList.ItemsSource = historyService.Items.ToList();
            HistoryEmptyMessage.Visibility = historyService.Items.Count == 0
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        private void MainWindow_Closed(object? sender, EventArgs e)
        {
            clipboardMonitor?.Dispose();
        }

        private void InitializeTrayIcon()
        {
            var menu = new Forms.ContextMenuStrip();

            var openItem = new Forms.ToolStripMenuItem("Open ClipVault");
            openItem.Click += (s, e) => ShowWindow();

            var exitItem = new Forms.ToolStripMenuItem("Exit");
            exitItem.Click += (s, e) => ExitApplication();

            menu.Items.Add(openItem);
            menu.Items.Add(new Forms.ToolStripSeparator());
            menu.Items.Add(exitItem);

            trayIcon = new Forms.NotifyIcon
            {
                Icon = LoadTrayIcon(),
                Text = "ClipVault",
                ContextMenuStrip = menu,
                Visible = true
            };

            trayIcon.DoubleClick += (s, e) => ShowWindow();
        }

        private static Drawing.Icon LoadTrayIcon()
        {
            var uri = new Uri("pack://application:,,,/assets/ClipVault.ico");
            using var stream = System.Windows.Application.GetResourceStream(uri)?.Stream
                ?? throw new InvalidOperationException("The ClipVault tray icon resource could not be loaded.");
            return new Drawing.Icon(stream);
        }

        private void ShowWindow()
        {
            ShowInTaskbar = true;

            Show();

            if (WindowState == WindowState.Minimized)
                WindowState = WindowState.Normal;

            Activate();
        }

        private void HideWindow()
        {
            Hide();
            ShowInTaskbar = false;
        }

        private void ExitApplication()
        {
            allowExit = true;

            trayIcon?.Dispose();
            trayIcon = null;

            Close();
        }


        public void StartInBackground()
        {
            ShowInTaskbar = false;

            Show();

            Hide();
        }

    }


}
