using System.ComponentModel.DataAnnotations;

namespace WaterHeaterService.Models.InputModels
{
    /// <summary>
    /// Input model for assigning a technician to a service request
    /// </summary>
    public class AssignTechnicianInputModel
    {
        public int ServiceRequestId { get; set; }

        [Required(ErrorMessage = "Трябва да изберете техник")]
        [Display(Name = "Техник")]
        public string TechnicianId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Датата на посещение е задължителна")]
        [Display(Name = "Дата на посещение")]
        [DataType(DataType.DateTime)]
        public DateTime VisitDate { get; set; }
    }
}
