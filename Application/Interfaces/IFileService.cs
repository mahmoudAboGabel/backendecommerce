namespace CommerceShop.Application.Interfaces
{
    public interface IFileService
    {
        Task<List<string>> SaveImagesAsync(List<IFormFile> files, string folder);
        Task<string> SaveImagesAsync(IFormFile? file, string folder);
        Task<string?> MoveRegistrationImageAsync(string? tempImagePath,string userId);
        Task<List<string>> SaveVideosAsync(List<IFormFile> files,string folderName);
        Task DeleteFile(string fileUrl);
        Task DeleteFile(List<string> fileUrls);
    }
}
