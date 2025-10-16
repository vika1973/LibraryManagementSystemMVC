using Microsoft.EntityFrameworkCore;
using System;
using LibraryManagementSystemMVC.Models;

namespace LibraryManagementSystemMVC.Models
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }      
        public DbSet<Book> Books { get; set; }
        public DbSet<BookLoan> BookLoans { get; set; }
        public DbSet<BookCategory> BookCategorys { get; set; }
        public DbSet<BookComment> BookComments { get; set; }
        public DbSet<BookRating> BookRatings { get; set; }
        public DbSet<BookReservation> BookReservations { get; set; }
        public DbSet<LibraryManagementSystemMVC.Models.Author> Author { get; set; }
        public DbSet<BookNotification> BookNotifications { get; set; }
    }
}
