namespace ClipVault.Models
{
    public class ClipboardItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Text { get; set; } = string.Empty;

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
    }
}
