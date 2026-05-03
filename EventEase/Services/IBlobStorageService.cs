namespace EventEase.Services
{
    public interface IBlobStorageService
    {
        Task<string?> UploadImageAsync(IFormFile file);
        Task<string?> GetImageUrlAsync(string fileName);
        Task DeleteImageAsync(string fileName);
    }
}