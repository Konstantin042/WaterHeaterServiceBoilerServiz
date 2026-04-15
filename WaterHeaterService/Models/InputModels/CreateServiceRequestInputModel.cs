using System.ComponentModel.DataAnnotations;

namespace WaterHeaterService.Models.InputModels
{
    /// <summary>
    /// Input model for creating a new service request
    /// </summary>
    public class CreateServiceRequestInputModel
    {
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

        [Display(Name = "Изображение (по избор)")]
        [DataType(DataType.Upload)]
        public IFormFile? ImageFile { get; set; }
    }
}
