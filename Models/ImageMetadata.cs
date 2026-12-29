namespace JoVisionBackend.Models
{
    public class ImageMetadata
    {
        public string FileName { get; set; } = string.Empty;
        public string Owner { get; set; } = string.Empty;
        public DateTime CreationTime { get; set; }
        public DateTime LastModificationTime { get; set; }
    }
}
