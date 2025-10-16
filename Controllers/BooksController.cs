using LibraryManagementSystemMVC.Models;
using LibraryManagementSystemMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryManagementSystemMVC.Controllers
{
    public class BooksController : Controller
    {
        private readonly LibraryDbContext _context;

        public BooksController(LibraryDbContext context)
        {
            _context = context;
        }


        // GET: Books
        public async Task<IActionResult> Index(BookFilterViewModel filter)
        {
            //var books = _context.Books
            //    .Include(b => b.Author)
            //    .Include(b => b.BookCategory)
            //    .AsQueryable();

            var books = _context.Books
              .Include(b => b.Author)
              .Include(b => b.BookCategory)
               .OrderByDescending(b => b.BookId) // сортировка по BookId
              .AsQueryable();

            //    var books = _context.Books
            //.Include(b => b.Author)
            //.Include(b => b.BookCategory)
            //.OrderByDescending(b => b.BookId); // сортировка по BookId


            if (!string.IsNullOrWhiteSpace(filter.SearchString))
            {
                var lower = filter.SearchString.ToLower();
                books = books.Where(b =>
                    b.Title.ToLower().Contains(lower) ||
                    b.Author.Name.ToLower().Contains(lower) ||
                    b.BookCategory.Name.ToLower().Contains(lower));
            }

            if (filter.AuthorId.HasValue)
                books = books.Where(b => b.AuthorId == filter.AuthorId.Value);

            if (filter.CategoryId.HasValue)
                books = books.Where(b => b.BookCategoryId == filter.CategoryId.Value);

            filter.Authors = await _context.Author.ToListAsync();
            filter.Categories = await _context.BookCategorys.ToListAsync();
            filter.Results = await books.ToListAsync();

            return View(filter);
        }


        // GET: Books/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.BookCategory)
                .FirstOrDefaultAsync(m => m.BookId == id);
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // GET: Books/Create
        public IActionResult Create()
        {
            ViewData["AuthorId"] = new SelectList(_context.Author, "AuthorId", "Name");
            ViewData["BookCategoryId"] = new SelectList(_context.BookCategorys, "BookCategoryId", "Name");
            return View();
        }

        // POST: Books/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookId,Title,AuthorId,Description,PublicationDate,CoverImageUrl,Language,PageCount,BookCategoryId")] Book book)
        {
            if (ModelState.IsValid)
            {
                book.BookId = Guid.NewGuid();
                _context.Add(book);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AuthorId"] = new SelectList(_context.Author, "AuthorId", "Name", book.AuthorId);
            //ViewData["AuthorId"] = new SelectList(_context.Author.OrderBy(a => a.Name), "AuthorId", "Name", book.AuthorId);
            ViewData["BookCategoryId"] = new SelectList(_context.BookCategorys, "BookCategoryId", "Name", book.BookCategoryId);
            return View(book);
        }

        // GET: Books/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            ViewData["AuthorId"] = new SelectList(_context.Author, "AuthorId", "Name", book.AuthorId);
            ViewData["BookCategoryId"] = new SelectList(_context.BookCategorys, "BookCategoryId", "Name", book.BookCategoryId);
            return View(book);
        }

        // POST: Books/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("BookId,Title,AuthorId,Description,PublicationDate,CoverImageUrl,Language,PageCount,BookCategoryId")] Book book)
        {
            if (id != book.BookId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(book);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookExists(book.BookId))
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
            ViewData["AuthorId"] = new SelectList(_context.Author, "AuthorId", "Name", book.AuthorId);
            ViewData["BookCategoryId"] = new SelectList(_context.BookCategorys, "BookCategoryId", "Name", book.BookCategoryId);
            return View(book);
        }

        // GET: Books/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.BookCategory)
                .FirstOrDefaultAsync(m => m.BookId == id);
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BookExists(Guid id)
        {
            return _context.Books.Any(e => e.BookId == id);
        }
    }
}
