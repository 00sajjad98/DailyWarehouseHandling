using DailyWarehouseHandling.Services.Enums;
using Microsoft.AspNetCore.Http;

namespace DailyWarehouseHandling.Services.ApplicationService.interfaces
{
    public interface IImageUploadService
    {
        bool CheckContentImage(IFormFile file);
        Task CreateMainImageAsync(string address, IFormFile file);
        public void CreateThumbnailImage(string sourcePath, string targetPath);
        string GenerateImageNameWithFormat(IFormFile file);
        string PhotoPath(ImageType imageType, ImageFolders imageFolders, string imageName);
        bool DeletePhoto(ImageType imageType, ImageFolders imageFolders, string imageName);
    }
}
