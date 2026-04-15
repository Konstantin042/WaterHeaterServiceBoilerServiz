using WaterHeaterService.Data.Models;

namespace WaterHeaterService.Services.Interfaces
{
    /// <summary>
    /// Interface for user management operations
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Gets all users
        /// </summary>
        Task<IEnumerable<ApplicationUser>> GetAllAsync();

        /// <summary>
        /// Gets a user by ID
        /// </summary>
        Task<ApplicationUser?> GetByIdAsync(string id);

        /// <summary>
        /// Gets a user by email
        /// </summary>
        Task<ApplicationUser?> GetByEmailAsync(string email);

        /// <summary>
        /// Creates a new user
        /// </summary>
        Task<(bool Success, string ErrorMessage)> CreateAsync(ApplicationUser user, string password, string role);

        /// <summary>
        /// Updates a user
        /// </summary>
        Task<(bool Success, string ErrorMessage)> UpdateAsync(ApplicationUser user);

        /// <summary>
        /// Deletes a user
        /// </summary>
        Task<(bool Success, string ErrorMessage)> DeleteAsync(string id);

        /// <summary>
        /// Changes user's role
        /// </summary>
        Task<(bool Success, string ErrorMessage)> ChangeRoleAsync(string userId, string newRole);

        /// <summary>
        /// Gets all roles
        /// </summary>
        Task<IEnumerable<string>> GetAllRolesAsync();

        /// <summary>
        /// Gets user's role
        /// </summary>
        Task<string?> GetUserRoleAsync(string userId);

        /// <summary>
        /// Gets all technicians
        /// </summary>
        Task<IEnumerable<ApplicationUser>> GetAllTechniciansAsync();

        /// <summary>
        /// Gets all customers
        /// </summary>
        Task<IEnumerable<ApplicationUser>> GetAllCustomersAsync();
    }
}
