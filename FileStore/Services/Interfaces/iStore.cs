namespace FileStore.Services.Interfaces
{
    public interface iStore
    {
        Task<object> UploadAsync(IFormFile formFile);
        Task<object?> DownloadAsync(Guid id);
        Task<object> GetAllAsync();
        Task<bool> UpdateAsync(Guid id, IFormFile formFile);
        Task<bool> DeleteAsync(Guid id);
    }
}
