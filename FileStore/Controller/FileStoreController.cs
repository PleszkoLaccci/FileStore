using FileStore.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace FileStore.Controller
{
    [Route("files")]
    [ApiController]
    public class FileStoreController : ControllerBase
    {
        private readonly iStore store;


        public FileStoreController(iStore store)
        {
            this.store = store;
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload(IFormFile formFile)
        {
            var uplo = await store.UploadAsync(formFile);

            if (uplo is null)
            {
                return StatusCode(404, new
                {
                    message = uplo
                });
            }
            

                return StatusCode(201, new
                {
                    message = uplo
                });
            
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await store.GetAllAsync());
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, IFormFile formFile)
        {
            var updated = await store.UpdateAsync(id, formFile);

            if (!updated)
            {
                return NotFound(new { message = "A fájl nem található." });
            }

            return StatusCode(200, new
            {
                message = "fasza minden itt van nema",
                result = updated
            });
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var deleted = await store.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound(new { message = "A fájl nem található." });
            }

            return StatusCode(200, new
            {
                message = "fasza le van toltve"
            });
        }

        [HttpPost("download")]
        public async Task<IActionResult> Download(Guid id)
        {
            var download = await store.DownloadAsync(id) as Models.File;

            if(download is null)
            {
                return StatusCode(404, new
                {
                    message = "nemfasza"
                });
            }
            
            
                return File(download.FileData!, download.ContentType!, download.FileName);
            
        }

    }
}
