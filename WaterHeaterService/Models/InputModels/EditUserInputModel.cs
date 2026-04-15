using System.ComponentModel.DataAnnotations;

namespace WaterHeaterService.Models.InputModels
{
    /// <summary>
    /// Input model for editing a user (admin only)
    /// </summary>
    public class EditUserInputModel
    {
        public string Id { get; set; } = string.Empty;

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

        [Required(ErrorMessage = "Ролята е задължителна")]
        [Display(Name = "Роля")]
        public string Role { get; set; } = string.Empty;

        [Display(Name = "Телефон")]
        [Phone(ErrorMessage = "Невалиден телефонен номер")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Нова парола (оставете празно, ако не искате да я променяте)")]
        [DataType(DataType.Password)]
        [StringLength(100, ErrorMessage = "Паролата трябва да е поне {2} символа", MinimumLength = 6)]
        public string? NewPassword { get; set; }
    }
}
