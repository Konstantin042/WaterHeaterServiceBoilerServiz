using System.ComponentModel.DataAnnotations;

namespace WaterHeaterService.Models.ViewModels
{
    /// <summary>
    /// View model for displaying user details
    /// </summary>
    public class UserViewModel
    {
        public string Id { get; set; } = string.Empty;

        [Display(Name = "Име")]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Фамилия")]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Пълно име")]
        public string FullName => $"{FirstName} {LastName}";

        [Display(Name = "Имейл")]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Телефон")]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Роля")]
        public string Role { get; set; } = string.Empty;
    }
}
