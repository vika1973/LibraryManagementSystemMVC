using LibraryManagementSystemMVC.Models;
using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystemMVC.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Ім’я користувача є обов’язковим")]
        [StringLength(50, ErrorMessage = "Ім’я має бути до 50 символів")]
        [MinLength(3, ErrorMessage = "Ім’я має містити щонайменше 3 символи")]
        [Display(Name = "Ваше ім'я")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Email є обов’язковим")]
        [EmailAddress(ErrorMessage = "Невірний формат email")]
        [Display(Name = "Ваш Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Пароль є обов’язковим")]
        [MinLength(6, ErrorMessage = "Пароль має містити щонайменше 8 символів")]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Будь ласка, підтвердіть пароль")]
        [Compare("Password", ErrorMessage = "Паролі не співпадають")]
        [DataType(DataType.Password)]
        [Display(Name = "Підтвердження пароля")]
        public string PasswordConfirm { get; set; }
    }

}
