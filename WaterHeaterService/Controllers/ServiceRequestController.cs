using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using WaterHeaterService.Data.Models;
using WaterHeaterService.Models.InputModels;
using WaterHeaterService.Models.ViewModels;
using WaterHeaterService.Services.Interfaces;

namespace WaterHeaterService.Controllers
{
    /// <summary>
    /// Controller for managing service requests
    /// </summary>
    [Authorize]
    public class ServiceRequestController : Controller
    {
        private readonly IServiceRequestService _serviceRequestService;
        private readonly IUserService _userService;
        private readonly IImageService _imageService;
        private readonly ILogger<ServiceRequestController> _logger;

        public ServiceRequestController(
            IServiceRequestService serviceRequestService,
            IUserService userService,
            IImageService imageService,
            ILogger<ServiceRequestController> logger)
        {
            _serviceRequestService = serviceRequestService;
            _userService = userService;
            _imageService = imageService;
            _logger = logger;
        }

        /// <summary>
        /// Admin: View all service requests
        /// </summary>
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Index(string? customerId)
        {
            IEnumerable<ServiceRequest> requests;

            if (!string.IsNullOrEmpty(customerId))
            {
                requests = await _serviceRequestService.GetByCustomerIdForAdminAsync(customerId);
                ViewBag.SelectedCustomerId = customerId;
            }
            else
            {
                requests = await _serviceRequestService.GetAllAsync();
            }

            // Load customers for filter dropdown
            var customers = await _userService.GetAllCustomersAsync();
            ViewBag.Customers = new SelectList(customers, "Id", "FullName");

            var viewModels = requests.Select(MapToViewModel).ToList();
            return View(viewModels);
        }

        /// <summary>
        /// Customer: View my service requests
        /// </summary>
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> MyRequests(ServiceRequestStatus? status)
        {
            var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            IEnumerable<ServiceRequest> requests;

            if (status.HasValue)
            {
                requests = await _serviceRequestService.GetByCustomerIdAndStatusAsync(customerId, status.Value);
                ViewBag.SelectedStatus = status.Value;
            }
            else
            {
                requests = await _serviceRequestService.GetByCustomerIdAsync(customerId);
            }

            // Load status list for filter
            ViewBag.StatusList = new SelectList(GetStatusList(), "Value", "Text");

            var viewModels = requests.Select(MapToViewModel).ToList();
            return View(viewModels);
        }

        /// <summary>
        /// Technician: View my assigned service requests
        /// </summary>
        [Authorize(Roles = "Tech")]
        public async Task<IActionResult> MyAssignments(string? deviceModel)
        {
            var technicianId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            IEnumerable<ServiceRequest> requests;

            if (!string.IsNullOrEmpty(deviceModel))
            {
                requests = await _serviceRequestService.GetByTechnicianIdAndDeviceModelAsync(technicianId, deviceModel);
                ViewBag.SelectedDeviceModel = deviceModel;
            }
            else
            {
                requests = await _serviceRequestService.GetByTechnicianIdAsync(technicianId);
            }

            // Load device models for filter
            var deviceModels = await _serviceRequestService.GetDeviceModelsForTechnicianAsync(technicianId);
            ViewBag.DeviceModels = new SelectList(deviceModels);

            var viewModels = requests.Select(MapToViewModel).ToList();
            return View(viewModels);
        }

        /// <summary>
        /// View service request details
        /// </summary>
        [Authorize]
        public async Task<IActionResult> Details(int id)
        {
            var request = await _serviceRequestService.GetByIdAsync(id);

            if (request == null)
            {
                return NotFound();
            }

            // Check authorization
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var isAdmin = User.IsInRole("Administrator");
            var isTech = User.IsInRole("Tech");
            var isCustomer = User.IsInRole("Customer");

            if (!isAdmin)
            {
                if (isCustomer && request.CustomerId != userId)
                {
                    return Forbid();
                }
                if (isTech && request.TechnicianId != userId)
                {
                    return Forbid();
                }
            }

            var viewModel = MapToViewModel(request);
            return View(viewModel);
        }

        /// <summary>
        /// Customer: Create new service request - GET
        /// </summary>
        [Authorize(Roles = "Customer")]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        /// <summary>
        /// Customer: Create new service request - POST
        /// </summary>
        [Authorize(Roles = "Customer")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateServiceRequestInputModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string? imagePath = null;

            // Handle image upload
            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                if (!_imageService.IsValidImage(model.ImageFile))
                {
                    ModelState.AddModelError("ImageFile", "Невалиден формат на изображението. Разрешени формати: jpg, jpeg, png, gif, bmp, webp");
                    return View(model);
                }

                try
                {
                    imagePath = await _imageService.SaveImageAsync(model.ImageFile, "service-requests");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("ImageFile", $"Грешка при качване на изображението: {ex.Message}");
                    return View(model);
                }
            }

            var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var request = new ServiceRequest
            {
                Name = model.Name,
                Description = model.Description,
                DeviceModel = model.DeviceModel,
                Address = model.Address,
                ImagePath = imagePath,
                CustomerId = customerId
            };

            await _serviceRequestService.CreateAsync(request);

            _logger.LogInformation("Създадена е нова заявка от клиент {CustomerId}", customerId);

            TempData["SuccessMessage"] = "Заявката е създадена успешно!";
            return RedirectToAction(nameof(MyRequests));
        }

        /// <summary>
        /// Customer: Edit service request - GET
        /// </summary>
        [Authorize(Roles = "Customer")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var request = await _serviceRequestService.GetByIdAsync(id);

            if (request == null)
            {
                return NotFound();
            }

            var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            // Verify ownership
            if (request.CustomerId != customerId)
            {
                return Forbid();
            }

            var model = new EditServiceRequestInputModel
            {
                Id = request.Id,
                Name = request.Name,
                Description = request.Description,
                Address = request.Address,
                CurrentImagePath = request.ImagePath
            };

            return View(model);
        }

        /// <summary>
        /// Customer: Edit service request - POST
        /// </summary>
        [Authorize(Roles = "Customer")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EditServiceRequestInputModel model)
        {
            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var request = await _serviceRequestService.GetByIdAsync(id);

            if (request == null)
            {
                return NotFound();
            }

            var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            // Verify ownership
            if (request.CustomerId != customerId)
            {
                return Forbid();
            }

            string? imagePath = request.ImagePath;

            // Handle image deletion
            if (model.DeleteCurrentImage && !string.IsNullOrEmpty(request.ImagePath))
            {
                _imageService.DeleteImage(request.ImagePath);
                imagePath = null;
            }

            // Handle new image upload
            if (model.NewImageFile != null && model.NewImageFile.Length > 0)
            {
                if (!_imageService.IsValidImage(model.NewImageFile))
                {
                    ModelState.AddModelError("NewImageFile", "Невалиден формат на изображението");
                    return View(model);
                }

                // Delete old image if exists
                if (!string.IsNullOrEmpty(request.ImagePath))
                {
                    _imageService.DeleteImage(request.ImagePath);
                }

                try
                {
                    imagePath = await _imageService.SaveImageAsync(model.NewImageFile, "service-requests");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("NewImageFile", $"Грешка при качване на изображението: {ex.Message}");
                    return View(model);
                }
            }

            // Update request
            request.Name = model.Name;
            request.Description = model.Description;
            request.Address = model.Address;
            request.ImagePath = imagePath;

            await _serviceRequestService.UpdateAsync(request);

            TempData["SuccessMessage"] = "Заявката е актуализирана успешно!";
            return RedirectToAction(nameof(MyRequests));
        }

        /// <summary>
        /// Customer: Delete service request (only if status is Pending)
        /// </summary>
        [Authorize(Roles = "Customer")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var request = await _serviceRequestService.GetByIdAsync(id);

            if (request == null)
            {
                return NotFound();
            }

            var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            // Verify ownership
            if (request.CustomerId != customerId)
            {
                return Forbid();
            }

            // Verify status is Pending
            if (request.Status != ServiceRequestStatus.Pending)
            {
                TempData["ErrorMessage"] = "Можете да изтривате само заявки със статус 'Изчакваща'";
                return RedirectToAction(nameof(MyRequests));
            }

            // Delete associated image
            if (!string.IsNullOrEmpty(request.ImagePath))
            {
                _imageService.DeleteImage(request.ImagePath);
            }

            await _serviceRequestService.DeleteAsync(id);

            TempData["SuccessMessage"] = "Заявката е изтрита успешно!";
            return RedirectToAction(nameof(MyRequests));
        }

        /// <summary>
        /// Admin: Delete any service request
        /// </summary>
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AdminDelete(int id)
        {
            var request = await _serviceRequestService.GetByIdAsync(id);

            if (request == null)
            {
                return NotFound();
            }

            // Delete associated image
            if (!string.IsNullOrEmpty(request.ImagePath))
            {
                _imageService.DeleteImage(request.ImagePath);
            }

            await _serviceRequestService.DeleteAsync(id);

            TempData["SuccessMessage"] = "Заявката е изтрита успешно!";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Technician: Update service request status
        /// </summary>
        [Authorize(Roles = "Tech")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, ServiceRequestStatus newStatus)
        {
            var request = await _serviceRequestService.GetByIdAsync(id);

            if (request == null)
            {
                return NotFound();
            }

            var technicianId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            // Verify assignment
            if (request.TechnicianId != technicianId)
            {
                return Forbid();
            }

            var result = await _serviceRequestService.UpdateStatusAsync(id, newStatus);

            if (result)
            {
                TempData["SuccessMessage"] = "Статусът е актуализиран успешно!";
            }
            else
            {
                TempData["ErrorMessage"] = "Възникна грешка при актуализиране на статуса";
            }

            return RedirectToAction(nameof(MyAssignments));
        }

        /// <summary>
        /// Admin: Assign technician to service request - GET
        /// </summary>
        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public async Task<IActionResult> AssignTechnician(int id)
        {
            var request = await _serviceRequestService.GetByIdAsync(id);

            if (request == null)
            {
                return NotFound();
            }

            // Get all technicians
            var technicians = await _userService.GetAllTechniciansAsync();
            ViewBag.Technicians = new SelectList(technicians, "Id", "FullName");

            var model = new AssignTechnicianInputModel
            {
                ServiceRequestId = id,
                VisitDate = DateTime.Now.AddDays(1)
            };

            return View(model);
        }

        /// <summary>
        /// Admin: Assign technician to service request - POST
        /// </summary>
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignTechnician(AssignTechnicianInputModel model)
        {
            if (!ModelState.IsValid)
            {
                // Reload technicians dropdown
                var technicians = await _userService.GetAllTechniciansAsync();
                ViewBag.Technicians = new SelectList(technicians, "Id", "FullName");
                return View(model);
            }

            // Validate visit date is not in the past
            if (model.VisitDate < DateTime.Now.Date)
            {
                ModelState.AddModelError("VisitDate", "Датата за посещение не може да бъде в миналото");
                var technicians = await _userService.GetAllTechniciansAsync();
                ViewBag.Technicians = new SelectList(technicians, "Id", "FullName");
                return View(model);
            }

            try
            {
                var result = await _serviceRequestService.AssignTechnicianAsync(
                    model.ServiceRequestId,
                    model.TechnicianId,
                    model.VisitDate);

                if (result)
                {
                    TempData["SuccessMessage"] = "Техникът е назначен успешно!";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Заявката не е намерена");
                }
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("VisitDate", ex.Message);
            }

            // Reload technicians dropdown on error
            var techs = await _userService.GetAllTechniciansAsync();
            ViewBag.Technicians = new SelectList(techs, "Id", "FullName");
            return View(model);
        }

        /// <summary>
        /// Maps ServiceRequest entity to ViewModel
        /// </summary>
        private ServiceRequestViewModel MapToViewModel(ServiceRequest request)
        {
            return new ServiceRequestViewModel
            {
                Id = request.Id,
                Name = request.Name,
                Description = request.Description,
                DeviceModel = request.DeviceModel,
                Address = request.Address,
                ImagePath = request.ImagePath,
                Status = request.Status,
                StatusDisplayName = request.StatusDisplayName,
                VisitDate = request.VisitDate,
                CreatedAt = request.CreatedAt,
                CustomerName = request.Customer?.FullName ?? "Неизвестен",
                CustomerId = request.CustomerId,
                TechnicianName = request.Technician?.FullName,
                TechnicianId = request.TechnicianId,
                CanBeDeleted = request.CanBeDeletedByCustomer
            };
        }

        /// <summary>
        /// Gets status list for dropdown
        /// </summary>
        private List<SelectListItem> GetStatusList()
        {
            return Enum.GetValues(typeof(ServiceRequestStatus))
                .Cast<ServiceRequestStatus>()
                .Select(s => new SelectListItem
                {
                    Value = ((int)s).ToString(),
                    Text = s switch
                    {
                        ServiceRequestStatus.Pending => "Изчакваща",
                        ServiceRequestStatus.AwaitingVisit => "Очаква посещение",
                        ServiceRequestStatus.InProgress => "В прогрес",
                        ServiceRequestStatus.Completed => "Приключена",
                        _ => s.ToString()
                    }
                })
                .ToList();
        }
    }
}
