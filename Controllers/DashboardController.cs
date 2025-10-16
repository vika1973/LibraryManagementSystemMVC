using LibraryManagementSystemMVC.Models;
using LibraryManagementSystemMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryManagementSystemMVC.Controllers
{
    public class DashboardController : Controller
    {
        private readonly LibraryDbContext _context;

        public DashboardController(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var username = User.Identity.Name;
            var isAdmin = User.IsInRole("Admin");

            DashboardViewModel model = null;

            if (username != null)
            {
                var currentUser = await _context.Users
                    .Include(u => u.BookLoans)
                        .ThenInclude(l => l.Book)
                        .ThenInclude(b => b.Author)
                    .Include(u => u.Reservations)
                        .ThenInclude(r => r.Book)
                        .ThenInclude(b => b.Author)
                    .Select(u => new User
                    {
                        UserId = u.UserId,
                        UserName = u.UserName,
                        BookLoans = u.BookLoans,
                        Reservations = u.Reservations
                            .Where(r => r.IsActive)
                            .ToList()
                    })
                    .FirstOrDefaultAsync(u => u.UserName == username);

                if (currentUser != null)
                {
                    model = new DashboardViewModel
                    {
                        UserName = currentUser.UserName,
                        IsAdmin = isAdmin,
                        CurrentUser = new UserProfileViewModel
                        {
                            UserName = currentUser.UserName,
                            ActiveLoans = currentUser.BookLoans
                                .Where(l => l.ReturnDate == null)
                                .ToList(),
                            ReturnedLoans = currentUser.BookLoans
                                .Where(l => l.ReturnDate != null)
                                .ToList(),
                            Reservations = currentUser.Reservations.ToList()
                        },
                        AllUsers = isAdmin
                            ? await _context.Users
                                .Include(u => u.BookLoans)
                                    .ThenInclude(l => l.Book)
                                    .ThenInclude(b => b.Author)
                                .Include(u => u.Reservations)
                                    .ThenInclude(r => r.Book)
                                    .ThenInclude(b => b.Author)
                                .Select(u => new UserProfileViewModel
                                {
                                    UserName = u.UserName,
                                    ActiveLoans = u.BookLoans
                                        .Where(l => l.ReturnDate == null)
                                        .ToList(),
                                    ReturnedLoans = u.BookLoans
                                        .Where(l => l.ReturnDate != null)
                                        .ToList(),
                                    Reservations = u.Reservations
                                        .Where(r => r.IsActive)
                                        .ToList()
                                })
                                .ToListAsync()
                            : null
                    };
                }
            }

            return View(model);
        }      
    }
}
