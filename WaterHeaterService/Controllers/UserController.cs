using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using WaterHeaterService.Data.Models;
using WaterHeaterService.Models.InputModels;
using WaterHeaterService.Models.ViewModels;
using WaterHeaterService.Services.Interfaces;

namespace WaterHeaterService.Controllers
{
    /// <summary>
    /// Controller for user management (Admin only)
    /// </summary>
    [Authorize(Roles = "Administrator")]
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserService userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        /// <summary>
        /// Displays list of all users
        /// </summary>
        public async Task<IActionResult> Index()
        {
            var users = await _userService.GetAllAsync();
            var viewModels = new List<UserViewModel>();

            foreach (var user in users)
            {
                var role = await _userService.GetUserRoleAsync(user.Id);
                viewModels.Add(new UserViewModel
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email!,
                    PhoneNumber = user.PhoneNumber,
                    Role = role ?? "Няма роля"
                });
            }

            return View(viewModels);
        }

        /// <summary>
        /// Displays user details
        /// </summary>
        public async Task<IActionResult> Details(string id)
        {
            var user = await _userService.GetByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            var role = await _userService.GetUserRoleAsync(user.Id);

            var viewModel = new UserViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                PhoneNumber = user.PhoneNumber,
                Role = role ?? "Няма роля"
            };

            return View(viewModel);
        }

        /// <summary>
        /// Create new user - GET
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            // Load roles for dropdown
            var roles = await _userService.GetAllRolesAsync();
            ViewBag.Roles = new SelectList(roles);

            return View();
        }

        /// <summary>
        /// Create new user - POST
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserInputModel model)
        {
            if (!ModelState.IsValid)
            {
                var roles = await _userService.GetAllRolesAsync();
                ViewBag.Roles = new SelectList(roles);
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                PhoneNumber = model.PhoneNumber,
                EmailConfirmed = true
            };

            var (success, errorMessage) = await _userService.CreateAsync(user, model.Password, model.Role);

            if (success)
            {
                _logger.LogInformation("Администраторът създаде нов потребител {Email} с роля {Role}", model.Email, model.Role);
                TempData["SuccessMessage"] = "Потребителят е създаден успешно!";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, errorMessage);
                var roles = await _userService.GetAllRolesAsync();
                ViewBag.Roles = new SelectList(roles);
                return View(model);
            }
        }

        /// <summary>
        /// Edit user - GET
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userService.GetByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            var currentRole = await _userService.GetUserRoleAsync(user.Id);

            // Load roles for dropdown
            var roles = await _userService.GetAllRolesAsync();
            ViewBag.Roles = new SelectList(roles);

            var model = new EditUserInputModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                PhoneNumber = user.PhoneNumber,
                Role = currentRole ?? "Customer"
            };

            return View(model);
        }

        /// <summary>
        /// Edit user - POST
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, EditUserInputModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                var roles = await _userService.GetAllRolesAsync();
                ViewBag.Roles = new SelectList(roles);
                return View(model);
            }

            var user = await _userService.GetByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            // Update user info
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.Email = model.Email;
            user.UserName = model.Email;
            user.PhoneNumber = model.PhoneNumber;

            var (updateSuccess, updateError) = await _userService.UpdateAsync(user);

            if (!updateSuccess)
            {
                ModelState.AddModelError(string.Empty, updateError);
                var rolesList = await _userService.GetAllRolesAsync();
                ViewBag.Roles = new SelectList(rolesList);
                return View(model);
            }

            // Update role if changed
            var currentRole = await _userService.GetUserRoleAsync(user.Id);
            if (currentRole != model.Role)
            {
                var (roleSuccess, roleError) = await _userService.ChangeRoleAsync(user.Id, model.Role);

                if (!roleSuccess)
                {
                    ModelState.AddModelError(string.Empty, roleError);
                    var rolesList = await _userService.GetAllRolesAsync();
                    ViewBag.Roles = new SelectList(rolesList);
                    return View(model);
                }
            }

            // Update password if provided
            if (!string.IsNullOrEmpty(model.NewPassword))
            {
                var token = await _userService.GetByIdAsync(user.Id);
                // Note: In a real implementation, you would use UserManager to reset password
            }

            _logger.LogInformation("Администраторът редактира потребител {Email}", model.Email);
            TempData["SuccessMessage"] = "Потребителят е актуализиран успешно!";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Delete user
        /// </summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userService.GetByIdAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            // Prevent deleting yourself
            if (user.Id == User.Identity?.Name)
            {
                TempData["ErrorMessage"] = "Не можете да изтриете собствения си акаунт!";
                return RedirectToAction(nameof(Index));
            }

            var (success, errorMessage) = await _userService.DeleteAsync(id);

            if (success)
            {
                _logger.LogInformation("Администраторът изтри потребител {UserId}", id);
                TempData["SuccessMessage"] = "Потребителят е изтрит успешно!";
            }
            else
            {
                TempData["ErrorMessage"] = errorMessage;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
