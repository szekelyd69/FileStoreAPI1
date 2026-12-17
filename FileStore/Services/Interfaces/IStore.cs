using FileStore.Models;

namespace FileStore.Services.Interfaces
{
    public interface IStore
    {
        Task<List<FileDto>> GetAllAsync();

        Task<Models.File?> GetAsync(Guid id);

        Task<FileDto> UploadAsync(IFormFile file);

        Task<bool> PutAsync(Guid id, IFormFile file);

        Task<bool> DeleteAsync(Guid id);
    }
}
