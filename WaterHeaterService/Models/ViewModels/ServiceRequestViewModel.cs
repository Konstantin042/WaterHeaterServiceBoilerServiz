using WaterHeaterService.Data.Models;
using System.ComponentModel.DataAnnotations;

namespace WaterHeaterService.Models.ViewModels
{
    /// <summary>
    /// View model for displaying service request details
    /// </summary>
    public class ServiceRequestViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Име на заявката")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "Описание на проблема")]
        public string Description { get; set; } = string.Empty;

        [Display(Name = "Модел на уреда")]
        public string DeviceModel { get; set; } = string.Empty;

        [Display(Name = "Адрес")]
        public string Address { get; set; } = string.Empty;

        [Display(Name = "Изображение")]
        public string? ImagePath { get; set; }

        [Display(Name = "Статус")]
        public ServiceRequestStatus Status { get; set; }

        [Display(Name = "Статус (текст)")]
        public string StatusDisplayName { get; set; } = string.Empty;

        [Display(Name = "Дата на посещение")]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy HH:mm}")]
        public DateTime? VisitDate { get; set; }

        [Display(Name = "Дата на създаване")]
        [DisplayFormat(DataFormatString = "{0:dd.MM.yyyy HH:mm}")]
        public DateTime CreatedAt { get; set; }

        [Display(Name = "Клиент")]
        public string CustomerName { get; set; } = string.Empty;

        public string CustomerId { get; set; } = string.Empty;

        [Display(Name = "Отговорен техник")]
        public string? TechnicianName { get; set; }

        public string? TechnicianId { get; set; }

        [Display(Name = "Може да бъде изтрита")]
        public bool CanBeDeleted { get; set; }
    }
}
