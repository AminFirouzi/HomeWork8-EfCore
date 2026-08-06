using System.Collections.Generic;

namespace Task1.Entities
{
    public class Author
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;

        // Navigation Property
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}