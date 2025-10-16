using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystemMVC.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Ім’я користувача є обов’язковим")]
        [StringLength(50, ErrorMessage = "Ім’я має бути до 50 символів")]
        [MinLength(3, ErrorMessage = "Ім’я має містити щонайменше 3 символи")]
        [Display(Name = "Ваше ім'я")]
        public string UserName { get; set; }    

        [Required(ErrorMessage = "Пароль є обов’язковим")]
        [MinLength(6, ErrorMessage = "Пароль має містити щонайменше 8 символів")]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; }      
    }
}
