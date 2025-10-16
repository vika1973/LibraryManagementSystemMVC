using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystemMVC.Models
{
    // 📚 Книга, которая у пользователя
    public class BookLoan
    {
        [Key]
        public Guid LoanId { get; set; }
       
        [Required(ErrorMessage = "Оберіть користувача")]
        public Guid? UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        [Required(ErrorMessage = "Оберіть книгу")]     
        public Guid? BookId { get; set; }

        [ForeignKey("BookId")]
        public Book Book { get; set; }
       
        [Required(ErrorMessage = "Дата видачі обов'язкова")]
        //public DateTime LoanDate { get; set; } = DateTime.Now;
        public DateTime? LoanDate { get; set; } 

        public DateTime? ReturnDate { get; set; }

        // 📌 Удобное свойство для проверки возврата
        public bool IsReturned => ReturnDate.HasValue;

        [DataType(DataType.Date)]
        [Display(Name = "Термін повернення")]
        public DateTime? DueDate { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Штраф")]
        public decimal? FineAmount { get; set; }

        [Display(Name = "Статус")]
        public string Status
        {
            get
            {
                if (IsReturned) return "Повернено";
                if (DueDate.HasValue && DateTime.Now > DueDate.Value) return "Прострочено";
                return "В процесі";
            }
        }
    }
}
