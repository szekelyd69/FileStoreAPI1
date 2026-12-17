namespace FileStore.Models
{
    public record FileDto(Guid Id, string? FileName, string? ContentType, DateTime? RegTime);
}
