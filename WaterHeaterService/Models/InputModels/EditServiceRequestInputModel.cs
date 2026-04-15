using System.ComponentModel.DataAnnotations;

namespace WaterHeaterService.Models.InputModels
{
    /// <summary>
    /// Input model for editing a service request (customer can only edit certain fields)
    /// </summary>
    public class EditServiceRequestInputModel
    {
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

        [Required(ErrorMessage = "Адресът е задължителен")]
        [Display(Name = "Адрес")]
        [StringLength(200, ErrorMessage = "Адресът не може да бъде по-дълъг от 200 символа")]
        public string Address { get; set; } = string.Empty;

        [Display(Name = "Текущо изображение")]
        public string? CurrentImagePath { get; set; }

        [Display(Name = "Ново изображение (по избор)")]
        [DataType(DataType.Upload)]
        public IFormFile? NewImageFile { get; set; }

        [Display(Name = "Изтрий текущото изображение")]
        public bool DeleteCurrentImage { get; set; }
    }
}
