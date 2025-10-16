using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystemMVC.Models
{
    public class Author
    {
        [Key]
        public Guid AuthorId { get; set; }

        [Required(ErrorMessage = "Ім’я автора є обов’язковим")]
        [StringLength(100, ErrorMessage = "Ім’я має бути до 100 символів")]
        [Display(Name = "Ім’я автора")]
        public string Name { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Дата народження")]
        public DateTime? BirthDate { get; set; }

        [StringLength(100)]
        [Display(Name = "Країна походження")]
        public string Country { get; set; }

        [StringLength(1000)]
        [Display(Name = "Біографія")]
        public string Biography { get; set; }

        [Url(ErrorMessage = "Неправильний формат URL для фото")]
        [Display(Name = "Фото автора")]
        public string PhotoUrl { get; set; }

        [StringLength(100)]
        //[Display(Name = "Основний жанр")]
        [Display(Name = "Жанр")]
        public string GenreSpecialization { get; set; }

        // Навігаційна властивість: книги автора
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
