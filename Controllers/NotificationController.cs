using LibraryManagementSystemMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LibraryManagementSystemMVC.Controllers
{
    public class NotificationController : Controller
    {
        private readonly LibraryDbContext _context;

        public NotificationController(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> RequestNotification()
        {
            if (User.IsInRole("Admin"))
            {
                var users = await _context.Users
                    .Select(u => new { u.UserId, u.UserName })
                    .ToListAsync();

                ViewBag.Users = new SelectList(users, "UserId", "UserName");
            }
            else
            {
                var currentUserId = GetCurrentUserId();
                ViewBag.CurrentUserId = currentUserId;
            }

            var books = await _context.Books
                .Select(b => new { b.BookId, b.Title })
                .ToListAsync();

            ViewBag.Books = new SelectList(books, "BookId", "Title");

            return View();
        }

        /// <summary>
        ///  Запит повідомлення про наявність книги
        /// </summary>
        /// <param name="bookId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestNotification(Guid? bookId, Guid? userId)
        {
            if (userId == null)
                return BadRequest(); // Лучше вернуть ошибку, чем null

            Guid resolvedUserId = userId.Value;

            var existing = await _context.BookNotifications
                .FirstOrDefaultAsync(n => n.UserId == resolvedUserId && n.BookId == bookId && !n.IsAvailable);

            if (existing == null)
            {
                var notification = new BookNotification
                {
                    UserId = resolvedUserId,
                    BookId = (Guid)bookId,
                    IsAvailable = false,
                    RequestedAt = DateTime.Now
                };

                await _context.BookNotifications.AddAsync(notification);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("Index", "Dashboard");
        }

        public async Task<IActionResult> MyNotifications()
        {
            Guid currentUserId = Guid.Empty;

            var currentUser = await _context.Users
                .Where(u => u.UserName == User.Identity.Name)
                .Select(u => u.UserId)
                .FirstOrDefaultAsync();

            if (currentUser != Guid.Empty)
            {
                currentUserId = currentUser;
            }

            var notificationsQuery = _context.BookNotifications
                .Include(n => n.Book)
                .Include(n => n.User)
                .OrderByDescending(n => n.RequestedAt)
                .AsQueryable();

            if (!User.IsInRole("Admin"))
            {
                notificationsQuery = notificationsQuery.Where(n => n.UserId == currentUserId);
            }

            var notifications = await notificationsQuery.ToListAsync();

            return View(notifications);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var notification = await _context.BookNotifications
               .FirstOrDefaultAsync(n => n.NotificationId == id);

            if (notification != null)
            {
                _context.BookNotifications.Remove(notification);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("MyNotifications");
        }

        public void CheckBookAvailability()
        {
            var pending = _context.BookNotifications
                .Where(n => !n.IsAvailable)
                .Include(n => n.Book)
                .ToList();

            foreach (var n in pending)
            {
                var book = n.Book;
                bool isFree = book.IsAvailable &&
                    !book.BookLoans.Any(bl => !bl.IsReturned) &&
                    !book.Reservations.Any(r => r.IsActive && !r.IsExpired);

                if (isFree)
                {
                    n.IsAvailable = true;
                    n.AvailableSince = DateTime.UtcNow;
                }
            }

            _context.SaveChanges();
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            return userIdClaim != null ? Guid.Parse(userIdClaim.Value) : Guid.Empty;
        }

    }
}

