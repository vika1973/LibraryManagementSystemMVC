using System.Collections.Generic;

namespace LibraryManagementSystemMVC.Models
{
    //Модель для сторінки керування
    public class AdminPanelViewModel
    {
        public List<Book> Books { get; set; }
        public List<User> Users { get; set; }
        public List<BookLoan> Borrowings { get; set; }
    }
}
