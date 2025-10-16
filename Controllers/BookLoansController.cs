using LibraryManagementSystemMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;

namespace LibraryManagementSystemMVC.Controllers
{
    public class BookLoansController : Controller
    {
        private readonly LibraryDbContext _context;

        public BookLoansController(LibraryDbContext context)
        {
            _context = context;
        }

        // GET: BookLoans
        public async Task<IActionResult> Index()
        {
            var libraryDbContext = _context.BookLoans.Include(b => b.Book).Include(b => b.User);
            return View(await libraryDbContext.ToListAsync());
        }

        // GET: BookLoans/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookLoan = await _context.BookLoans
                .Include(b => b.Book)
                .Include(b => b.User)
                .FirstOrDefaultAsync(m => m.LoanId == id);
            if (bookLoan == null)
            {
                return NotFound();
            }

            return View(bookLoan);
        }

        // GET: BookLoans/Create
        public IActionResult Create()
        {
            if (User.IsInRole("Admin"))
            {
                ViewBag.Users = new SelectList(_context.Users, "UserId", "UserName");
            }
            else
            {
                var currentUserId = GetCurrentUserId();
                ViewBag.CurrentUserId = currentUserId;
            }

            ViewBag.Books = new SelectList(_context.Books, "BookId", "Title");
            return View();
        }

        // POST: BookLoans/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BookLoan loan)
        {
            ViewBag.IsBookTaken = false;
           
            if (!User.IsInRole("Admin"))
            {
                loan.UserId = GetCurrentUserId();
            }

            var isBookOnLoan = await _context.BookLoans
                .AnyAsync(bl => bl.BookId == loan.BookId && bl.ReturnDate == null);

            var isBookTakenByAnotherUser = await _context.BookLoans
                .AnyAsync(bl => bl.BookId == loan.BookId
                 && bl.ReturnDate == null
                 && bl.UserId != loan.UserId);

            if (isBookTakenByAnotherUser)
            {
                ModelState.AddModelError("BookId", "Ця книга вже видана іншому користувачеві.");
                ViewBag.IsBookTaken = true;
            }

            var isBookTakenByCurrentUser = await _context.BookLoans
                .AnyAsync(bl => bl.BookId == loan.BookId
                 && bl.ReturnDate == null
                 && bl.UserId == loan.UserId);

            if (isBookTakenByCurrentUser)
            {
                ModelState.AddModelError("BookId", "Ця книга вже видана Вам.");
            }

            //Если вы хотите разрешить выдачу книги тому, кто её забронировал:
            var isBookReservedByAnotherUser = await _context.BookReservations
                .AnyAsync(r => r.BookId == loan.BookId
                && r.ExpirationDate >= DateTime.Now
                && r.IsActive
                && r.UserId != loan.UserId);

            if (isBookReservedByAnotherUser)
            {
                ModelState.AddModelError("BookId", "Ця книга заброньована іншим користувачем.");
                ViewBag.IsBookTaken = true;
            }
            else
            {
                // обрабатываем активную бронь, если она принадлежит текущему пользователю
                // делаем ее скасованой
                var reservation = await _context.BookReservations
                    .FirstOrDefaultAsync(r => r.BookId == loan.BookId
                    && r.UserId == loan.UserId
                    && r.ExpirationDate >= DateTime.Now);

                if (reservation != null)
                {
                    reservation.IsActive = false;
                    _context.BookReservations.Update(reservation);
                }
            }

            if (ModelState.IsValid)
            {
                loan.LoanId = Guid.NewGuid();
                loan.LoanDate = loan.LoanDate == default ? DateTime.Now : loan.LoanDate;
                loan.DueDate = DateTime.Now.AddDays(14);  //термін повернення книги             
                _context.BookLoans.Add(loan);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Dashboard");
            }

            if (User.IsInRole("Admin"))
            {
                ViewBag.Users = new SelectList(_context.Users, "UserId", "UserName", loan.UserId);
            }
            else
            {
                ViewBag.CurrentUserId = GetCurrentUserId();
            }
            ViewBag.Books = new SelectList(_context.Books, "BookId", "Title", loan.BookId);            
            return View(loan);
        }

        // GET: BookLoans/Return/5
        public async Task<IActionResult> Return(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookLoan = await _context.BookLoans
                .Include(bl => bl.Book)
                .Include(bl => bl.User)
                .FirstOrDefaultAsync(bl => bl.LoanId == id);

            if (bookLoan == null || bookLoan.ReturnDate != null)
            {
                return NotFound();
            }

            return View(bookLoan); // Показываем форму подтверждения возврата
        }

        // POST: BookLoans/Return/5
        [HttpPost, ActionName("Return")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Return(Guid id)
        {
            var bookLoan = await _context.BookLoans.FindAsync(id);

            if (bookLoan == null)
            {
                return NotFound();
            }

            if (!User.IsInRole("Admin"))
            {
                bookLoan.UserId = GetCurrentUserId();
            }

            if (bookLoan.ReturnDate != null)
            {
                ModelState.AddModelError("", "Книга уже была возвращена.");
                return View(bookLoan);
            }

            //книгу можно заказывать
            var notification = await _context.BookNotifications
                   .FirstOrDefaultAsync(n => n.BookId == bookLoan.BookId
                   && !n.IsAvailable);

            if (notification != null)
            {
                notification.IsAvailable = true;
                notification.AvailableSince = DateTime.Now;
                _context.BookNotifications.Update(notification);
            }

            bookLoan.ReturnDate = DateTime.Now;
            _context.Update(bookLoan);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Dashboard");
        }

        // GET: BookLoans/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookLoan = await _context.BookLoans.FindAsync(id);
            if (bookLoan == null)
            {
                return NotFound();
            }
            ViewData["BookId"] = new SelectList(_context.Books, "BookId", "Title", bookLoan.BookId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "Email", bookLoan.UserId);
            return View(bookLoan);
        }

        // POST: BookLoans/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("LoanId,UserId,BookId,LoanDate,ReturnDate,DueDate,FineAmount")] BookLoan bookLoan)
        {
            if (id != bookLoan.LoanId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(bookLoan);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookLoanExists(bookLoan.LoanId))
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
            ViewData["BookId"] = new SelectList(_context.Books, "BookId", "Title", bookLoan.BookId);
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "Email", bookLoan.UserId);
            return View(bookLoan);
        }

        // GET: BookLoans/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var bookLoan = await _context.BookLoans
                .Include(b => b.Book)
                .Include(b => b.User)
                .FirstOrDefaultAsync(m => m.LoanId == id);
            if (bookLoan == null)
            {
                return NotFound();
            }

            return View(bookLoan);
        }

        // POST: BookLoans/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var bookLoan = await _context.BookLoans.FindAsync(id);
            if (bookLoan != null)
            {
                _context.BookLoans.Remove(bookLoan);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Dashboard");
            //return RedirectToAction(nameof(Index));
        }

        private bool BookLoanExists(Guid id)
        {
            return _context.BookLoans.Any(e => e.LoanId == id);
        }

        private Guid GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            return userIdClaim != null ? Guid.Parse(userIdClaim.Value) : Guid.Empty;
        }
    }
}
