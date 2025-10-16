using LibraryManagementSystemMVC.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystemMVC.ViewModels
{
    public class BookFilterViewModel
    {
        public string SearchString { get; set; }
        public Guid? AuthorId { get; set; }
        public Guid? CategoryId { get; set; }

        public string SortOrder { get; set; }

        public List<Author> Authors { get; set; }
        public List<BookCategory> Categories { get; set; }
        public List<Book> Results { get; set; }
    }
}
