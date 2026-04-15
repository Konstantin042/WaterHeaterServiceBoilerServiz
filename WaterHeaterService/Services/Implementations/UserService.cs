using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WaterHeaterService.Data.Models;
using WaterHeaterService.Services.Interfaces;

namespace WaterHeaterService.Services.Implementations
{
    /// <summary>
    /// Service implementation for user management operations
    /// </summary>
    public class UserService : IUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UserService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        /// <summary>
        /// Gets all users
        /// </summary>
        public async Task<IEnumerable<ApplicationUser>> GetAllAsync()
        {
            return await _userManager.Users.ToListAsync();
        }

        /// <summary>
        /// Gets a user by ID
        /// </summary>
        public async Task<ApplicationUser?> GetByIdAsync(string id)
        {
            return await _userManager.FindByIdAsync(id);
        }

        /// <summary>
        /// Gets a user by email
        /// </summary>
        public async Task<ApplicationUser?> GetByEmailAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email);
        }

        /// <summary>
        /// Creates a new user with specified role
        /// </summary>
        public async Task<(bool Success, string ErrorMessage)> CreateAsync(ApplicationUser user, string password, string role)
        {
            // Check if email already exists
            var existingUser = await _userManager.FindByEmailAsync(user.Email!);
            if (existingUser != null)
            {
                return (false, "Потребител с този имейл вече съществува");
            }

            // Create the user
            var result = await _userManager.CreateAsync(user, password);

            if (!result.Succeeded)
            {
                return (false, string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            // Assign role
            if (!string.IsNullOrEmpty(role))
            {
                var roleExists = await _roleManager.RoleExistsAsync(role);
                if (roleExists)
                {
                    await _userManager.AddToRoleAsync(user, role);
                }
            }

            return (true, string.Empty);
        }

        /// <summary>
        /// Updates a user
        /// </summary>
        public async Task<(bool Success, string ErrorMessage)> UpdateAsync(ApplicationUser user)
        {
            var existingUser = await _userManager.FindByIdAsync(user.Id);

            if (existingUser == null)
            {
                return (false, "Потребителят не е намерен");
            }

            // Update properties
            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.Email = user.Email;
            existingUser.UserName = user.Email;
            existingUser.PhoneNumber = user.PhoneNumber;

            var result = await _userManager.UpdateAsync(existingUser);

            if (!result.Succeeded)
            {
                return (false, string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            return (true, string.Empty);
        }

        /// <summary>
        /// Deletes a user
        /// </summary>
        public async Task<(bool Success, string ErrorMessage)> DeleteAsync(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user == null)
            {
                return (false, "Потребителят не е намерен");
            }

            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                return (false, string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            return (true, string.Empty);
        }

        /// <summary>
        /// Changes user's role
        /// </summary>
        public async Task<(bool Success, string ErrorMessage)> ChangeRoleAsync(string userId, string newRole)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return (false, "Потребителят не е намерен");
            }

            // Check if role exists
            var roleExists = await _roleManager.RoleExistsAsync(newRole);
            if (!roleExists)
            {
                return (false, "Ролята не съществува");
            }

            // Remove current roles
            var currentRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

            // Add new role
            var result = await _userManager.AddToRoleAsync(user, newRole);

            if (!result.Succeeded)
            {
                return (false, string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            return (true, string.Empty);
        }

        /// <summary>
        /// Gets all available roles
        /// </summary>
        public async Task<IEnumerable<string>> GetAllRolesAsync()
        {
            return await _roleManager.Roles
                .Select(r => r.Name!)
                .ToListAsync();
        }

        /// <summary>
        /// Gets user's current role
        /// </summary>
        public async Task<string?> GetUserRoleAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return null;
            }

            var roles = await _userManager.GetRolesAsync(user);
            return roles.FirstOrDefault();
        }

        /// <summary>
        /// Gets all users with Tech role
        /// </summary>
        public async Task<IEnumerable<ApplicationUser>> GetAllTechniciansAsync()
        {
            var users = await _userManager.GetUsersInRoleAsync("Tech");
            return users;
        }

        /// <summary>
        /// Gets all users with Customer role
        /// </summary>
        public async Task<IEnumerable<ApplicationUser>> GetAllCustomersAsync()
        {
            var users = await _userManager.GetUsersInRoleAsync("Customer");
            return users;
        }
    }
}
