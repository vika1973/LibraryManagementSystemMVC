using System.Collections.Generic;

namespace LibraryManagementSystemMVC.ViewModels
{
    public class DashboardViewModel
    {
        public string UserName { get; set; }
        public bool IsAdmin { get; set; }

        public UserProfileViewModel CurrentUser { get; set; } // для всех
        public List<UserProfileViewModel> AllUsers { get; set; } // только для админа
    }
}
