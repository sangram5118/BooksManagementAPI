using BooksManagementAPI.Model;
using Microsoft.EntityFrameworkCore;

namespace BooksManagementAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Books> AllBooks  { get; set; }

    }
}
