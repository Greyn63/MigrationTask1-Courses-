using Microsoft.EntityFrameworkCore;

namespace lesson59
{
    internal class Program
    {
        static void Main(string[] args)
        {

        }
    }
    class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Description { get; set; }
    }

    class ApplicationContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=db;Trusted_Connection=True;");
        }
    }
}
