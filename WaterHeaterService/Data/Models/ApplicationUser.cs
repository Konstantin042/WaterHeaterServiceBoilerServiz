using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace WaterHeaterService.Data.Models
{
    /// <summary>
    /// Application user model extending IdentityUser
    /// Contains additional properties for first and last name
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        [Required(ErrorMessage = "Името е задължително")]
        [Display(Name = "Име")]
        [StringLength(50, ErrorMessage = "Името не може да бъде по-дълго от 50 символа")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Фамилията е задължителна")]
        [Display(Name = "Фамилия")]
        [StringLength(50, ErrorMessage = "Фамилията не може да бъде по-дълга от 50 символа")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Пълно име")]
        public string FullName => $"{FirstName} {LastName}";

        // Navigation property for service requests created by this user
        public virtual ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();

        // Navigation property for service requests assigned to this technician
        public virtual ICollection<ServiceRequest> AssignedServiceRequests { get; set; } = new List<ServiceRequest>();
    }
}
