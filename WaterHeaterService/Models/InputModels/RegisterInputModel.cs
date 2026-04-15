using System.ComponentModel.DataAnnotations;

namespace WaterHeaterService.Models.InputModels
{
    /// <summary>
    /// Input model for user registration
    /// </summary>
    public class RegisterInputModel
    {
        [Required(ErrorMessage = "Името е задължително")]
        [Display(Name = "Име")]
        [StringLength(50, ErrorMessage = "Името не може да бъде по-дълго от 50 символа")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Фамилията е задължителна")]
        [Display(Name = "Фамилия")]
        [StringLength(50, ErrorMessage = "Фамилията не може да бъде по-дълга от 50 символа")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Имейлът е задължителен")]
        [Display(Name = "Имейл")]
        [EmailAddress(ErrorMessage = "Невалиден имейл адрес")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Паролата е задължителна")]
        [Display(Name = "Парола")]
        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "Паролата трябва да е поне {2} символа", MinimumLength = 6)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Потвърждението на паролата е задължително")]
        [Display(Name = "Потвърди паролата")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Паролите не съвпадат")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Display(Name = "Телефон")]
        [Phone(ErrorMessage = "Невалиден телефонен номер")]
        public string? PhoneNumber { get; set; }
    }
}
