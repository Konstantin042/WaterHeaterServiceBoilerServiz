using System.ComponentModel.DataAnnotations;

namespace WaterHeaterService.Models.InputModels
{
    /// <summary>
    /// Input model for user login
    /// </summary>
    public class LoginInputModel
    {
        [Required(ErrorMessage = "Имейлът е задължителен")]
        [Display(Name = "Имейл")]
        [EmailAddress(ErrorMessage = "Невалиден имейл адрес")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Паролата е задължителна")]
        [Display(Name = "Парола")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Запомни ме")]
        public bool RememberMe { get; set; }
    }
}
