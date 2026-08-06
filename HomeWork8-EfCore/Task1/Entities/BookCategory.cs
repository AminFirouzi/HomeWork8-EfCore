namespace Task1.Entities
{
    // Many-to-Many Join Entity
    public class BookCategory
    {
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
    }
}