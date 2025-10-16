using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystemMVC.Models
{
    //бронирование книги

    public class BookReservation
    {
        [Key]
        public Guid BookReservId { get; set; }

        [Required(ErrorMessage = "Оберіть книгу")]
        public Guid? BookId { get; set; }

        [ForeignKey("BookId")]
        public Book Book { get; set; }

        [Required(ErrorMessage = "Оберіть користувача")]
        public Guid? UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        [Required]
        public DateTime ReservedAt { get; set; } = DateTime.Now;

        // 📌 Статус брони (активна или отменена/исполнена)
        public bool IsActive { get; set; } = true;

        [Required(ErrorMessage = "Термін дії обов'язковий")]
        [DataType(DataType.Date)]
        [Display(Name = "Термін дії")]
        public DateTime? ExpirationDate { get; set; }

        [StringLength(300)]
        [Display(Name = "Причина скасування")]
        public string CancellationReason { get; set; }

        [NotMapped]
        public bool IsExpired => ExpirationDate.HasValue && DateTime.Now > ExpirationDate.Value;

        [NotMapped]
        public string Status
        {
            get
            {
                if (!IsActive) return "Скасовано";
                if (IsExpired) return "Прострочено";
                return "Активна";
            }
        }
    }
}
