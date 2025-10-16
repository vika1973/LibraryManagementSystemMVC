using LibraryManagementSystemMVC.Models;
using System.Collections.Generic;

namespace LibraryManagementSystemMVC.ViewModels
{
    public class UserProfileViewModel
    {
        public string UserName { get; set; }
        public List<BookLoan> ActiveLoans { get; set; }
        public List<BookLoan> ReturnedLoans { get; set; }
        public List<BookReservation> Reservations { get; set; }
    }
}
