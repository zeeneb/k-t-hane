using Microsoft.AspNetCore.Mvc;
using kütühane.Models;
using System.Linq;

namespace kütühane.Controllers
{
    public class BookController : Controller
    {
        private readonly AppDbContext _context;

        // Veritabanı bağlantısını burada içeri alıyoruz
        public BookController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Eğer veritabanında hiç kitap yoksa, test için bir tane ekleyelim
            if (!_context.Books.Any())
            {
                _context.Books.Add(new Book
                {
                    Title = "Nutuk",
                    Author = "Mustafa Kemal Atatürk",
                    Genre = "Tarih",
                    ImageUrl = "https://via.placeholder.com/150"
                });
                _context.SaveChanges(); // DB Coding: Değişiklikleri veritabanına kaydet
            }

            var books = _context.Books.ToList();
            return View(books);


        }

        // SİLME İŞLEMİ
        public IActionResult Delete(int id)
        {
            var book = _context.Books.Find(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Book/Create (Sayfayı açar)
        public IActionResult Create()
        {
            return View();
        }

        // POST: Book/Create (Formdan gelen veriyi alır)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Book book)
        {
            if (ModelState.IsValid)
            {
                _context.Books.Add(book); // Kitabı listeye ekle
                _context.SaveChanges();   // Veritabanına fiziksel olarak kaydet
                return RedirectToAction(nameof(Index)); // Başarılıysa listeye dön
            }
            return View(book); // Hata varsa sayfada kal
        }
    }

}