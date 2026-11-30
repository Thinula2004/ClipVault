
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Linq;
using ClipVault.Models;

namespace ClipVault.Services
{
    public class ClipboardHistoryService
    {
        private const int MAX_ITEMS = 20;

        private readonly List<ClipboardItem> items = new();

        private readonly string storagePath =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData
                ),
                "ClipVault",
                "history.json"
            );

        public IReadOnlyList<ClipboardItem> Items => items.AsReadOnly();

        public event Action? HistoryChanged;

        public ClipboardHistoryService()
        {
            Load();
        }

        public void Add(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return;

            if (items.Count > 0 && !items[0].IsImage && items[0].Text == text)
            {
                items[0].CopiedAt = DateTime.Now;
                Save();
                HistoryChanged?.Invoke();
                return;
            }

            items.Insert(0, new ClipboardItem
            {
                Text = text,
                CopiedAt = DateTime.Now
            });

            TrimAndNotify();
        }

        public void AddImage(byte[] imageData)
        {
            if (imageData.Length == 0)
                return;

            if (items.Count > 0 && items[0].IsImage && items[0].ImageData!.SequenceEqual(imageData))
            {
                items[0].CopiedAt = DateTime.Now;
                Save();
                HistoryChanged?.Invoke();
                return;
            }

            items.Insert(0, new ClipboardItem
            {
                ImageData = imageData,
                CopiedAt = DateTime.Now
            });

            TrimAndNotify();
        }

        private void TrimAndNotify()
        {
            if (items.Count > MAX_ITEMS)
            {
                items.RemoveAt(items.Count - 1);
            }

            Save();
            HistoryChanged?.Invoke();
        }

        public void Remove(Guid id)
        {
            items.RemoveAll(item => item.Id == id);

            Save();

            HistoryChanged?.Invoke();
        }

        public void Clear()
        {
            items.Clear();

            Save();

            HistoryChanged?.Invoke();
        }

        private void Save()
        {
            try
            {
                string? directory = Path.GetDirectoryName(storagePath);

                if (directory != null)
                {
                    Directory.CreateDirectory(directory);
                }

                string json = JsonSerializer.Serialize(items);

                File.WriteAllText(storagePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Clipboard history save failed: {ex.Message}"
                );
            }
        }

        private void Load()
        {
            try
            {
                if (!File.Exists(storagePath))
                    return;

                string json = File.ReadAllText(storagePath);

                var savedItems =
                    JsonSerializer.Deserialize<List<ClipboardItem>>(json);

                if (savedItems != null)
                {
                    items.AddRange(
                        savedItems
                            .Take(MAX_ITEMS)
                    );
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Clipboard history load failed: {ex.Message}"
                );
            }

            HistoryChanged?.Invoke();
        }
    }
}
