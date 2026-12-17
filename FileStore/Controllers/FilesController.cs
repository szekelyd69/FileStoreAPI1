using FileStore.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FileStore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController : ControllerBase
    {
        private readonly IStore _store;

        public FilesController(IStore store)
        {
            _store = store;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var files = await _store.GetAllAsync();

                return StatusCode(200, new { message = "Sikeres lekérdezés.", result = files });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = ex.Message });
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Download(Guid id)
        {
            try
            {
                var file = await _store.GetAsync(id);

                if (file?.FileData is null)
                    return StatusCode(404, new { message = "Nincs ilyen fájl." });

                return File(file.FileData, file.ContentType ?? "application/octet-stream", file.FileName);
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Upload(IFormFile? file)
        {
            try
            {
                if (file is null || file.Length == 0)
                    return StatusCode(400, new { message = "Nincs fájl kiválasztva." });

                var created = await _store.UploadAsync(file);

                return StatusCode(201, new { message = "Sikeres feltöltés.", result = created });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = ex.Message });
            }
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Put(Guid id, IFormFile? file)
        {
            try
            {
                if (file is null || file.Length == 0)
                    return StatusCode(400, new { message = "Nincs fájl kiválasztva." });

                if (!await _store.PutAsync(id, file))
                    return StatusCode(404, new { message = "Nincs ilyen fájl." });

                return StatusCode(200, new { message = "Sikeres módosítás." });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = ex.Message });
            }
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                if (!await _store.DeleteAsync(id))
                    return StatusCode(404, new { message = "Nincs ilyen fájl." });

                return StatusCode(200, new { message = "Sikeres törlés." });
            }
            catch (Exception ex)
            {
                return StatusCode(400, new { message = ex.Message });
            }
        }
    }
}
