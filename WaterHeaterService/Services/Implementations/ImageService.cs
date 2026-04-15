using WaterHeaterService.Services.Interfaces;

namespace WaterHeaterService.Services.Implementations
{
    /// <summary>
    /// Service implementation for image handling operations
    /// </summary>
    public class ImageService : IImageService
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
        private const long MaxFileSize = 5 * 1024 * 1024; // 5MB

        public ImageService(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }

        /// <summary>
        /// Gets the allowed image extensions
        /// </summary>
        public string[] AllowedExtensions => _allowedExtensions;

        /// <summary>
        /// Saves an uploaded image to the server
        /// </summary>
        public async Task<string?> SaveImageAsync(IFormFile imageFile, string folderName)
        {
            if (imageFile == null || imageFile.Length == 0)
            {
                return null;
            }

            // Validate image
            if (!IsValidImage(imageFile))
            {
                throw new InvalidOperationException("Невалиден формат на изображението");
            }

            // Check file size
            if (imageFile.Length > MaxFileSize)
            {
                throw new InvalidOperationException("Размерът на файла не трябва да надвишава 5MB");
            }

            // Create folder if it doesn't exist
            var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", folderName);
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            // Generate unique filename
            var fileExtension = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            var fileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            // Save the file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            // Return relative path
            return $"/images/{folderName}/{fileName}";
        }

        /// <summary>
        /// Deletes an image by its path
        /// </summary>
        public bool DeleteImage(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath))
            {
                return false;
            }

            // Remove leading slash if present
            imagePath = imagePath.TrimStart('/');

            var fullPath = Path.Combine(_webHostEnvironment.WebRootPath, imagePath);

            if (File.Exists(fullPath))
            {
                try
                {
                    File.Delete(fullPath);
                    return true;
                }
                catch
                {
                    return false;
                }
            }

            return false;
        }

        /// <summary>
        /// Validates if the file is a valid image
        /// </summary>
        public bool IsValidImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return false;
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            return _allowedExtensions.Contains(extension);
        }
    }
}
