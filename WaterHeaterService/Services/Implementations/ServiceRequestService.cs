using Microsoft.EntityFrameworkCore;
using WaterHeaterService.Data;
using WaterHeaterService.Data.Models;
using WaterHeaterService.Services.Interfaces;

namespace WaterHeaterService.Services.Implementations
{
    /// <summary>
    /// Service implementation for service request operations
    /// </summary>
    public class ServiceRequestService : IServiceRequestService
    {
        private readonly ApplicationDbContext _context;

        public ServiceRequestService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Gets all service requests with related customer and technician data
        /// </summary>
        public async Task<IEnumerable<ServiceRequest>> GetAllAsync()
        {
            return await _context.ServiceRequests
                .Include(sr => sr.Customer)
                .Include(sr => sr.Technician)
                .OrderByDescending(sr => sr.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Gets a service request by ID with related data
        /// </summary>
        public async Task<ServiceRequest?> GetByIdAsync(int id)
        {
            return await _context.ServiceRequests
                .Include(sr => sr.Customer)
                .Include(sr => sr.Technician)
                .FirstOrDefaultAsync(sr => sr.Id == id);
        }

        /// <summary>
        /// Gets all service requests for a specific customer
        /// </summary>
        public async Task<IEnumerable<ServiceRequest>> GetByCustomerIdAsync(string customerId)
        {
            return await _context.ServiceRequests
                .Include(sr => sr.Customer)
                .Include(sr => sr.Technician)
                .Where(sr => sr.CustomerId == customerId)
                .OrderByDescending(sr => sr.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Gets all service requests for a specific customer filtered by status
        /// </summary>
        public async Task<IEnumerable<ServiceRequest>> GetByCustomerIdAndStatusAsync(string customerId, ServiceRequestStatus status)
        {
            return await _context.ServiceRequests
                .Include(sr => sr.Customer)
                .Include(sr => sr.Technician)
                .Where(sr => sr.CustomerId == customerId && sr.Status == status)
                .OrderByDescending(sr => sr.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Gets all service requests assigned to a specific technician
        /// </summary>
        public async Task<IEnumerable<ServiceRequest>> GetByTechnicianIdAsync(string technicianId)
        {
            return await _context.ServiceRequests
                .Include(sr => sr.Customer)
                .Include(sr => sr.Technician)
                .Where(sr => sr.TechnicianId == technicianId)
                .OrderByDescending(sr => sr.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Gets all service requests assigned to a technician for a specific device model
        /// </summary>
        public async Task<IEnumerable<ServiceRequest>> GetByTechnicianIdAndDeviceModelAsync(string technicianId, string deviceModel)
        {
            return await _context.ServiceRequests
                .Include(sr => sr.Customer)
                .Include(sr => sr.Technician)
                .Where(sr => sr.TechnicianId == technicianId && sr.DeviceModel == deviceModel)
                .OrderByDescending(sr => sr.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Gets all service requests filtered by customer ID (for admin)
        /// </summary>
        public async Task<IEnumerable<ServiceRequest>> GetByCustomerIdForAdminAsync(string customerId)
        {
            return await _context.ServiceRequests
                .Include(sr => sr.Customer)
                .Include(sr => sr.Technician)
                .Where(sr => sr.CustomerId == customerId)
                .OrderByDescending(sr => sr.CreatedAt)
                .ToListAsync();
        }

        /// <summary>
        /// Creates a new service request
        /// </summary>
        public async Task<ServiceRequest> CreateAsync(ServiceRequest request)
        {
            // Set initial status to Pending
            request.Status = ServiceRequestStatus.Pending;
            request.CreatedAt = DateTime.Now;
            request.VisitDate = null;
            request.TechnicianId = null;

            _context.ServiceRequests.Add(request);
            await _context.SaveChangesAsync();

            return request;
        }

        /// <summary>
        /// Updates a service request
        /// </summary>
        public async Task<ServiceRequest> UpdateAsync(ServiceRequest request)
        {
            var existingRequest = await _context.ServiceRequests.FindAsync(request.Id);

            if (existingRequest == null)
            {
                throw new InvalidOperationException("Заявката не е намерена");
            }

            // Update only allowed fields
            existingRequest.Name = request.Name;
            existingRequest.Description = request.Description;
            existingRequest.Address = request.Address;

            if (!string.IsNullOrEmpty(request.ImagePath))
            {
                existingRequest.ImagePath = request.ImagePath;
            }

            await _context.SaveChangesAsync();

            return existingRequest;
        }

        /// <summary>
        /// Updates service request status
        /// </summary>
        public async Task<bool> UpdateStatusAsync(int id, ServiceRequestStatus newStatus)
        {
            var request = await _context.ServiceRequests.FindAsync(id);

            if (request == null)
            {
                return false;
            }

            request.Status = newStatus;
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Assigns a technician and visit date to a service request
        /// </summary>
        public async Task<bool> AssignTechnicianAsync(int id, string technicianId, DateTime visitDate)
        {
            // Validate that visit date is not in the past
            if (visitDate < DateTime.Now.Date)
            {
                throw new InvalidOperationException("Датата за посещение не може да бъде в миналото");
            }

            var request = await _context.ServiceRequests.FindAsync(id);

            if (request == null)
            {
                return false;
            }

            request.TechnicianId = technicianId;
            request.VisitDate = visitDate;
            request.Status = ServiceRequestStatus.AwaitingVisit;

            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Deletes a service request
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var request = await _context.ServiceRequests.FindAsync(id);

            if (request == null)
            {
                return false;
            }

            _context.ServiceRequests.Remove(request);
            await _context.SaveChangesAsync();

            return true;
        }

        /// <summary>
        /// Gets all device models for a technician's assigned requests
        /// </summary>
        public async Task<IEnumerable<string>> GetDeviceModelsForTechnicianAsync(string technicianId)
        {
            return await _context.ServiceRequests
                .Where(sr => sr.TechnicianId == technicianId)
                .Select(sr => sr.DeviceModel)
                .Distinct()
                .ToListAsync();
        }
    }
}
