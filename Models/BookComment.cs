using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystemMVC.Models
{
    public class BookComment
    {
        [Key]
        public Guid CommentId { get; set; }

        [Required]
        public Guid BookId { get; set; }

        [ForeignKey("BookId")]
        public Book Book { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        [Required(ErrorMessage = "Коментар не може бути порожнім")]
        [StringLength(1000, ErrorMessage = "Коментар має бути до 1000 символів")]
        public string Content { get; set; }

        public DateTime PostedAt { get; set; } = DateTime.Now;
    }

}
