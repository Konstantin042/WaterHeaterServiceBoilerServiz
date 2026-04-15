namespace WaterHeaterService.Services.Interfaces
{
    /// <summary>
    /// Interface for image handling operations
    /// </summary>
    public interface IImageService
    {
        /// <summary>
        /// Saves an uploaded image and returns the file path
        /// </summary>
        /// <param name="imageFile">The uploaded image file</param>
        /// <param name="folderName">The folder name to save the image</param>
        /// <returns>The relative path to the saved image</returns>
        Task<string?> SaveImageAsync(IFormFile imageFile, string folderName);

        /// <summary>
        /// Deletes an image by its path
        /// </summary>
        /// <param name="imagePath">The path to the image</param>
        /// <returns>True if deleted successfully, false otherwise</returns>
        bool DeleteImage(string imagePath);

        /// <summary>
        /// Validates if the file is a valid image
        /// </summary>
        /// <param name="file">The file to validate</param>
        /// <returns>True if valid image, false otherwise</returns>
        bool IsValidImage(IFormFile file);

        /// <summary>
        /// Gets the allowed image extensions
        /// </summary>
        string[] AllowedExtensions { get; }
    }
}
