namespace FileStore.Models
{
    public class File
    {
        public Guid Id { get; set; }
        public byte[]? FileData { get; set; }
        public string? FileName { get; set; }
        public string? ContentType { get; set; }
        public DateTime? RegTime { get; set; }
    }
}
