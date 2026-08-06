using System;
using System.Collections.Generic;

namespace Task1.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public DateTime PublishedDate { get; set; }

        // Foreign Key & Navigation Property
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;

        public ICollection<BookCategory> BookCategories { get; set; } = new List<BookCategory>();
    }
}