using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WaterHeaterService.Data.Models
{
    /// <summary>
    /// Service request status enumeration
    /// </summary>
    public enum ServiceRequestStatus
    {
        [Display(Name = "Изчакваща")]
        Pending = 0,

        [Display(Name = "Очаква посещение")]
        AwaitingVisit = 1,

        [Display(Name = "В прогрес")]
        InProgress = 2,

        [Display(Name = "Приключена")]
        Completed = 3
    }

    /// <summary>
    /// Service request model representing a water heater service request
    /// </summary>
    public class ServiceRequest
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Името на заявката е задължително")]
        [Display(Name = "Име на заявката")]
        [StringLength(100, ErrorMessage = "Името не може да бъде по-дълго от 100 символа")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Описанието на проблема е задължително")]
        [Display(Name = "Описание на проблема")]
        [StringLength(1000, ErrorMessage = "Описанието не може да бъде по-дълго от 1000 символа")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Моделът на уреда е задължителен")]
        [Display(Name = "Модел на уреда")]
        [StringLength(100, ErrorMessage = "Моделът не може да бъде по-дълъг от 100 символа")]
        public string DeviceModel { get; set; } = string.Empty;

        [Required(ErrorMessage = "Адресът е задължителен")]
        [Display(Name = "Адрес")]
        [StringLength(200, ErrorMessage = "Адресът не може да бъде по-дълъг от 200 символа")]
        public string Address { get; set; } = string.Empty;

        [Display(Name = "Изображение")]
        public string? ImagePath { get; set; }

        [Required]
        [Display(Name = "Статус")]
        public ServiceRequestStatus Status { get; set; } = ServiceRequestStatus.Pending;

        [Display(Name = "Дата на посещение")]
        [DataType(DataType.DateTime)]
        public DateTime? VisitDate { get; set; }

        [Display(Name = "Дата на създаване")]
        [DataType(DataType.DateTime)]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Foreign key for customer
        [Required]
        [Display(Name = "Клиент")]
        public string CustomerId { get; set; } = string.Empty;

        [ForeignKey("CustomerId")]
        public virtual ApplicationUser Customer { get; set; } = null!;

        // Foreign key for assigned technician (optional)
        [Display(Name = "Отговорен техник")]
        public string? TechnicianId { get; set; }

        [ForeignKey("TechnicianId")]
        public virtual ApplicationUser? Technician { get; set; }

        /// <summary>
        /// Checks if the request can be deleted by the customer
        /// </summary>
        [NotMapped]
        public bool CanBeDeletedByCustomer => Status == ServiceRequestStatus.Pending;

        /// <summary>
        /// Gets the display name of the status
        /// </summary>
        [NotMapped]
        public string StatusDisplayName
        {
            get
            {
                return Status switch
                {
                    ServiceRequestStatus.Pending => "Изчакваща",
                    ServiceRequestStatus.AwaitingVisit => "Очаква посещение",
                    ServiceRequestStatus.InProgress => "В прогрес",
                    ServiceRequestStatus.Completed => "Приключена",
                    _ => "Неизвестен"
                };
            }
        }
    }
}
