using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystemMVC.Models
{

    //Пример: пользователь нажимает кнопку «Уведомить, когда книга будет доступна»

    public class BookNotification
    {
        [Key]
        public Guid NotificationId { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        [Required]
        public Guid BookId { get; set; }

        [ForeignKey("BookId")]
        public Book Book { get; set; }

        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;

        public bool IsAvailable { get; set; } = false;

        public DateTime? AvailableSince { get; set; }
    }
}
