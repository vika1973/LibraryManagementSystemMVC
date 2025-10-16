using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystemMVC.Models
{
    public class BookCategory
    {
        [Key]
        public Guid BookCategoryId { get; set; }

        [Required(ErrorMessage = "Назва жанра є обов’язковою")]
        [StringLength(100, ErrorMessage = "Назва має бути до 100 символів")]
        [Display(Name = "Назва")]
        public string Name { get; set; }

        [StringLength(500, ErrorMessage = "Опис має бути до 500 символів")]
        public string Description { get; set; }

        // 🔁 Список книг у цій категорії
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }  
}
