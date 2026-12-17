using FileStore.Models;
using FileStore.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FileStore.Services
{
    public class Store : IStore
    {
        private readonly FilestoreContext _context;

        public Store(FilestoreContext context)
        {
            _context = context;
        }

        public async Task<List<FileDto>> GetAllAsync()
        {
            return await _context.Files
                .Select(f => new FileDto(f.Id, f.FileName, f.ContentType, f.RegTime))
                .ToListAsync();
        }

        public async Task<Models.File?> GetAsync(Guid id)
        {
            return await _context.Files.FindAsync(id);
        }

        public async Task<FileDto> UploadAsync(IFormFile file)
        {
            var entity = new Models.File { Id = Guid.NewGuid() };
            await FillAsync(entity, file);

            _context.Files.Add(entity);
            await _context.SaveChangesAsync();

            return new FileDto(entity.Id, entity.FileName, entity.ContentType, entity.RegTime);
        }

        public async Task<bool> PutAsync(Guid id, IFormFile file)
        {
            var entity = await _context.Files.FindAsync(id);

            if (entity is null)
                return false;

            await FillAsync(entity, file);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var deleted = await _context.Files.Where(f => f.Id == id).ExecuteDeleteAsync();

            return deleted > 0;
        }

        private static async Task FillAsync(Models.File entity, IFormFile file)
        {
            using var memory = new MemoryStream();
            await file.CopyToAsync(memory);

            entity.FileData = memory.ToArray();
            entity.FileName = file.FileName;
            entity.ContentType = file.ContentType;
            entity.RegTime = DateTime.Now;
        }
    }
}
