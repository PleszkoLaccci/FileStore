using FileStore.Models;
using FileStore.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace FileStore.Services
{
    public class Store : iStore
    {
        private readonly FileStoreContext adatbazis;
        private readonly MemoryStream memory;

        public Store(FileStoreContext adatbazis, MemoryStream memory)
        {
            this.adatbazis = adatbazis;
            this.memory = memory;
        }

        public async Task<object?> DownloadAsync(Guid id)
        {
            return await adatbazis.Files.FindAsync(id);
        }

        public async Task<object> GetAllAsync()
        {
            // A FileData-t szándékosan nem kérjük le, mert nagy lehet.
            return await adatbazis.Files
                .AsNoTracking()
                .Select(f => new { f.Id, f.FileName, f.ContentType, f.Regtime })
                .ToListAsync();
        }

        public async Task<bool> UpdateAsync(Guid id, IFormFile formFile)
        {
            var file = await adatbazis.Files.FindAsync(id);
            if (file is null)
            {
                return false;
            }

            using var ms = new MemoryStream();
            await formFile.CopyToAsync(ms);

            file.FileData = ms.ToArray();
            file.FileName = formFile.FileName;
            file.ContentType = formFile.ContentType;

            await adatbazis.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var file = await adatbazis.Files.FindAsync(id);
            if (file is null)
            {
                return false;
            }

            adatbazis.Files.Remove(file);
            await adatbazis.SaveChangesAsync();
            return true;
        }

        public async Task<object> UploadAsync(IFormFile formFile)
        {
            try
            {
                await formFile.CopyToAsync(memory);

                var file = new Models.File
                {
                    Id = Guid.NewGuid(),
                    FileData = memory.ToArray(),
                    FileName = formFile.FileName,
                    ContentType = formFile.ContentType,
                    Regtime = DateTime.Now
                };

                await adatbazis.Files.AddAsync(file);
                await adatbazis.SaveChangesAsync();

                return "fasza";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
