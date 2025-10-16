using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystemMVC.Models
{
    //рейтинг книги
    public class BookRating
    {
        [Key]
        public Guid BookRatingId { get; set; }

        [Required]
        public Guid BookId { get; set; }

        [ForeignKey("BookId")]
        public Book Book { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Оцінка має бути від 1 до 5")]
        public int Stars { get; set; } // Від 1 до 5
    }
}
