using WaterHeaterService.Data.Models;

namespace WaterHeaterService.Services.Interfaces
{
    /// <summary>
    /// Interface for service request operations
    /// </summary>
    public interface IServiceRequestService
    {
        /// <summary>
        /// Gets all service requests
        /// </summary>
        Task<IEnumerable<ServiceRequest>> GetAllAsync();

        /// <summary>
        /// Gets a service request by ID
        /// </summary>
        Task<ServiceRequest?> GetByIdAsync(int id);

        /// <summary>
        /// Gets all service requests for a specific customer
        /// </summary>
        Task<IEnumerable<ServiceRequest>> GetByCustomerIdAsync(string customerId);

        /// <summary>
        /// Gets all service requests for a specific customer filtered by status
        /// </summary>
        Task<IEnumerable<ServiceRequest>> GetByCustomerIdAndStatusAsync(string customerId, ServiceRequestStatus status);

        /// <summary>
        /// Gets all service requests assigned to a specific technician
        /// </summary>
        Task<IEnumerable<ServiceRequest>> GetByTechnicianIdAsync(string technicianId);

        /// <summary>
        /// Gets all service requests assigned to a technician for a specific device model
        /// </summary>
        Task<IEnumerable<ServiceRequest>> GetByTechnicianIdAndDeviceModelAsync(string technicianId, string deviceModel);

        /// <summary>
        /// Gets all service requests filtered by customer ID (for admin)
        /// </summary>
        Task<IEnumerable<ServiceRequest>> GetByCustomerIdForAdminAsync(string customerId);

        /// <summary>
        /// Creates a new service request
        /// </summary>
        Task<ServiceRequest> CreateAsync(ServiceRequest request);

        /// <summary>
        /// Updates a service request
        /// </summary>
        Task<ServiceRequest> UpdateAsync(ServiceRequest request);

        /// <summary>
        /// Updates service request status
        /// </summary>
        Task<bool> UpdateStatusAsync(int id, ServiceRequestStatus newStatus);

        /// <summary>
        /// Assigns a technician and visit date to a service request
        /// </summary>
        Task<bool> AssignTechnicianAsync(int id, string technicianId, DateTime visitDate);

        /// <summary>
        /// Deletes a service request
        /// </summary>
        Task<bool> DeleteAsync(int id);

        /// <summary>
        /// Gets all device models for a technician's assigned requests
        /// </summary>
        Task<IEnumerable<string>> GetDeviceModelsForTechnicianAsync(string technicianId);
    }
}
