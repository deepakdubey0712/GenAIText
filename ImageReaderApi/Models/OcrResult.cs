namespace ImageReaderApi.Models
{
    public class OcrResult
    {
        public string Text { get; set; } = string.Empty;
        public int BlockCount { get; set; }
        public int LineCount { get; set; }
    }
}