using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace kütühane.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Book> Books { get; set; }
    }
}