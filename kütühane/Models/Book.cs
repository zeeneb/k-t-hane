namespace kütühane.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string? Genre { get; set; } // Kategori için
        public string? ImageUrl { get; set; } // Kitap kapağı için
    }
}
