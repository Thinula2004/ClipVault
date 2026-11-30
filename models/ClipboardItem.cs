using System.IO;
using System.Text.Json.Serialization;
using System.Windows.Media.Imaging;

namespace ClipVault.Models
{
    public class ClipboardItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Text { get; set; } = string.Empty;

        public byte[]? ImageData { get; set; }

        [JsonIgnore]
        public bool IsImage => ImageData is { Length: > 0 };

        [JsonIgnore]
        public BitmapSource? ImagePreview => CreateImageSource();

        public string PreviewText
        {
            get
            {
                var lines = Text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
                return lines.Length > 3
                    ? string.Join(Environment.NewLine, lines.Take(3)) + Environment.NewLine + "..."
                    : Text;
            }
        }

        public DateTime CopiedAt { get; set; } = DateTime.Now;

        public BitmapSource? CreateImageSource()
        {
            if (ImageData is not { Length: > 0 })
            {
                return null;
            }

            var image = new BitmapImage();
            using var stream = new MemoryStream(ImageData);
            image.BeginInit();
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.StreamSource = stream;
            image.EndInit();
            image.Freeze();
            return image;
        }
    }
}
