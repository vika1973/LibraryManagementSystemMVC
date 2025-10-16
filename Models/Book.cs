using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystemMVC.Models
{
    public class Book
    {
        [Key]
        public Guid BookId { get; set; }

        [Required(ErrorMessage = "Назва книги є обов’язковою")]
        [StringLength(150, ErrorMessage = "Назва має бути до 150 символів")]
        [Display(Name = "Назва книги")]
        public string Title { get; set; }
    
        [Required]
        public Guid AuthorId { get; set; }

        [ForeignKey("AuthorId")]       
        public Author Author { get; set; }

        //[Required(ErrorMessage = "Description є обов’язковою")]
        //[StringLength(1000)]
        public string Description { get; set; }

        [DataType(DataType.Date)]
        public DateTime? PublicationDate { get; set; }
     
        [Url(ErrorMessage = "Неправильний формат URL для обкладинки")]
        public string CoverImageUrl { get; set; }

        [StringLength(50)]
        public string Language { get; set; }

        [Required(ErrorMessage = "Вкажіть кількість сторінок")]
        [Range(1, 10000, ErrorMessage = "Кількість сторінок має бути від 1 до 10000")]
        [Display(Name = "Кількість сторінок")]
        public int? PageCount { get; set; }

        [Required]
        public Guid BookCategoryId { get; set; }

        [StringLength(20)]
        [Display(Name = "ISBN")]
        public string ISBN { get; set; }

        [Display(Name = "Доступна для выдачи")]
        public bool IsAvailable { get; set; } = true;

        [DataType(DataType.Date)]
        [Display(Name = "Дата добавлення")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("BookCategoryId")]
        public BookCategory BookCategory { get; set; }

        // 🔁 Кто взял эту книгу
        public ICollection<BookLoan> BookLoans { get; set; } = new List<BookLoan>();

        // 📌 Кто забронировал эту книгу
        public ICollection<BookReservation> Reservations { get; set; } = new List<BookReservation>();

        public ICollection<BookRating> Ratings { get; set; } = new List<BookRating>();

        public ICollection<BookComment> Comments { get; set; } = new List<BookComment>();
    }
}

