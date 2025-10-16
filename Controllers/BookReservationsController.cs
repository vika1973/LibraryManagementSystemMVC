using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibraryManagementSystemMVC.Models;

namespace LibraryManagementSystemMVC.Controllers
{
    public class BookReservationsController : Controller
    {
        private readonly LibraryDbContext _context;

        public BookReservationsController(LibraryDbContext context)
        {
            _context = context;
        }

        // GET: BookReservations
        public async Task<IActionResult> Index()
        {
            var libraryDbContext = _context.BookReservations.Include(b => b.Book).Include(b => b.User);
            return View(await libraryDbContext.ToListAsync());
        }

        // GET: BookReservations/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookReservation = await _context.BookReservations
                .Include(b => b.Book)
                .Include(b => b.User)
                .FirstOrDefaultAsync(m => m.BookReservId == id);
            if (bookReservation == null)
            {
                return NotFound();
            }

            return View(bookReservation);
        }
     
        // GET: BookReservations/Create
        public IActionResult Create()
        {
            var isAdmin = User.IsInRole("Admin");

            if (isAdmin)
            {
                ViewBag.Users = new SelectList(_context.Users, "UserId", "UserName");
            }
            else
            {
                var currentUserId = _context.Users
                    .FirstOrDefault(u => u.UserName == User.Identity.Name)?.UserId;

                ViewBag.CurrentUserId = currentUserId;
            }

            ViewBag.Books = new SelectList(_context.Books, "BookId", "Title");         

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookReservation reservation)
        {
            ViewBag.IsBookTaken = false;

            // Назначение пользователя, если он не администратор
            if (!User.IsInRole("Admin"))
            {
                reservation.UserId = _context.Users
                    .FirstOrDefault(u => u.UserName == User.Identity.Name)?.UserId ?? Guid.Empty;
            }

            // Проверка: книга уже выдана (активная выдача)
            var isBookCurrentlyLoaned = await _context.BookLoans
                .AnyAsync(bl => bl.BookId == reservation.BookId && bl.ReturnDate == null);

            if (isBookCurrentlyLoaned)
            {
                ModelState.AddModelError("BookId", "Ця книга вже видана і недоступна для бронювання.");
                ViewBag.IsBookTaken = true;
            }

            // Проверка: книга уже заброньована іншим користувачем
            var isBookReservedByAnotherUser = await _context.BookReservations
                .AnyAsync(r => r.BookId == reservation.BookId
                            && r.ExpirationDate >= DateTime.Now
                            && r.IsActive
                            && r.UserId != reservation.UserId);

            if (isBookReservedByAnotherUser)
            {
                ModelState.AddModelError("BookId", "Ця книга вже заброньована іншим користувачем.");
                ViewBag.IsBookTaken = true;
            }

            // Поиск существующей активной брони текущего пользователя
            var oldReservation = await _context.BookReservations
                .FirstOrDefaultAsync(r => r.BookId == reservation.BookId
                                       && r.UserId == reservation.UserId
                                       && r.IsActive
                                       && r.ExpirationDate >= DateTime.Now);

            if (ModelState.IsValid)
            {
                if (oldReservation != null)
                {
                    // Деактивация старой брони
                    oldReservation.IsActive = false;
                    oldReservation.ReservedAt = DateTime.Now;
                    _context.BookReservations.Update(oldReservation);
                }

                // Создание новой брони
                reservation.BookReservId = Guid.NewGuid();
                reservation.ReservedAt = DateTime.Now;
                reservation.IsActive = true;              

                _context.BookReservations.Add(reservation);

                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Dashboard");
            }

            // Повторная загрузка списков при ошибке
            if (User.IsInRole("Admin"))
            {
                ViewBag.Users = new SelectList(_context.Users, "UserId", "UserName", reservation.UserId);
            }
            else
            {
                ViewBag.CurrentUserId = reservation.UserId;
            }

            ViewBag.Books = new SelectList(_context.Books, "BookId", "Title", reservation.BookId);

            return View(reservation);
        }

        public async Task<IActionResult> History()
        {
            Guid currentUserId = _context.Users
                .FirstOrDefault(u => u.UserName == User.Identity.Name)?.UserId ?? Guid.Empty;

            var reservationsQuery = _context.BookReservations
                .Include(r => r.Book)
                .Include(r => r.User)
                .OrderByDescending(r => r.ReservedAt)
                .AsQueryable();

            if (!User.IsInRole("Admin"))
            {
                reservationsQuery = reservationsQuery.Where(r => r.UserId == currentUserId);
            }

            var reservations = await reservationsQuery.ToListAsync();

            return View(reservations);
        }
   
        // GET: BookReservations/MyReservations
        public IActionResult MyReservations()
        {
            var isAdmin = User.IsInRole("Admin");
            var currentUserName = User.Identity.Name;

            var reservations = _context.BookReservations
                .Include(r => r.Book).ThenInclude(b => b.Author)
                .Include(r => r.User)
                .Where(r => isAdmin || r.User.UserName == currentUserName)
                .OrderByDescending(r => r.ReservedAt)
                .ToList();

            return View(reservations);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(Guid id, string reason)
        {
            var reservation = await _context.BookReservations.FindAsync(id);

            if (reservation == null || !reservation.IsActive)
            {
                return NotFound();
            }

            var currentUser = User.Identity.Name;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == currentUser);

            if (user == null)
            {
                return Unauthorized();
            }

            var isAdmin = User.IsInRole("Admin");
            if (!isAdmin && reservation.UserId != user.UserId)
            {
                return Forbid();
            }

            if (string.IsNullOrWhiteSpace(reason))
            {
                ModelState.AddModelError("reason", "Причина отмены обязательна.");
                return View(reservation);
            }

            reservation.IsActive = false;
            reservation.CancellationReason = reason;
            await _context.SaveChangesAsync();

            return RedirectToAction("MyReservations");
        }


        // GET: BookReservations/Create
        //public IActionResult Create()
        //{
        //    ViewData["BookId"] = new SelectList(_context.Books, "BookId", "Title");
        //    ViewData["UserId"] = new SelectList(_context.Users, "UserId", "Email");
        //    return View();
        //}

        // POST: BookReservations/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create([Bind("BookReservId,BookId,UserId,ReservedAt,IsActive,ExpirationDate,CancellationReason")] BookReservation bookReservation)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        bookReservation.BookReservId = Guid.NewGuid();
        //        _context.Add(bookReservation);
        //        await _context.SaveChangesAsync();
        //        return RedirectToAction(nameof(Index));
        //    }
        //    ViewData["BookId"] = new SelectList(_context.Books, "BookId", "Title", bookReservation.BookId);
        //    ViewData["UserId"] = new SelectList(_context.Users, "UserId", "Email", bookReservation.UserId);
        //    return View(bookReservation);
        //}

        // GET: BookReservations/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookReservation = await _context.BookReservations.FindAsync(id);
            if (bookReservation == null)
            {
                return NotFound();
            }
            ViewData["BookId"] = new SelectList(_context.Books, "BookId", "Title", bookReservation.BookId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "Email", bookReservation.UserId);
            return View(bookReservation);
        }

        // POST: BookReservations/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("BookReservId,BookId,UserId,ReservedAt,IsActive,ExpirationDate,CancellationReason")] BookReservation bookReservation)
        {
            if (id != bookReservation.BookReservId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bookReservation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookReservationExists(bookReservation.BookReservId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["BookId"] = new SelectList(_context.Books, "BookId", "Title", bookReservation.BookId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "Email", bookReservation.UserId);
            return View(bookReservation);
        }

        // GET: BookReservations/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookReservation = await _context.BookReservations
                .Include(b => b.Book)
                .Include(b => b.User)
                .FirstOrDefaultAsync(m => m.BookReservId == id);
            if (bookReservation == null)
            {
                return NotFound();
            }

            return View(bookReservation);
        }   

        // POST: BookReservations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var bookReservation = await _context.BookReservations.FindAsync(id);
            if (bookReservation != null)
            {
                _context.BookReservations.Remove(bookReservation);
            }

            await _context.SaveChangesAsync();
            //return RedirectToAction(nameof(Index));
            return RedirectToAction("Index", "Dashboard");
        }

        private bool BookReservationExists(Guid id)
        {
            return _context.BookReservations.Any(e => e.BookReservId == id);
        }
    }
}
