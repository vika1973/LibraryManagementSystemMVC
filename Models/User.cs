using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystemMVC.Models
{
    public enum UserRole
    {
        User,
        Admin
    }

    public class User
    {
        [Key]
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "Ім’я користувача є обов’язковим")]
        [StringLength(50, ErrorMessage = "Ім’я має бути до 50 символів")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "Email є обов’язковим")]
        [EmailAddress(ErrorMessage = "Невірний формат email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Пароль є обов’язковим")]
        public string PasswordHash { get; set; }

        [Required]
        public UserRole Role { get; set; }

        // 📚 Список книг, которые у пользователя
        public ICollection<BookLoan> BookLoans { get; set; } = new List<BookLoan>();

        // 📌 Бронирования книг
        public ICollection<BookReservation> Reservations { get; set; } = new List<BookReservation>();

        public ICollection<BookRating> Ratings { get; set; } = new List<BookRating>();

        public ICollection<BookComment> Comments { get; set; } = new List<BookComment>();
    }
}



