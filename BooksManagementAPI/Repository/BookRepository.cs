using BooksManagementAPI.Data;
using BooksManagementAPI.Models;
using BooksManagementAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace BooksManagementAPI.Repositories {
    public class BookRepository : IBookRepository {
        private readonly ApplicationDbContext _db;
        public BookRepository(ApplicationDbContext db) { _db = db; }
        public async Task AddAsync(Book book) { await _db.Books.AddAsync(book); await _db.SaveChangesAsync(); }
        public async Task DeleteAsync(Book book) { _db.Books.Remove(book); await _db.SaveChangesAsync(); }
        public async Task<IEnumerable<Book>> GetAllAsync() => await _db.Books.AsNoTracking().ToListAsync();
        public async Task<Book?> GetByIdAsync(int id) => await _db.Books.FindAsync(id);
        public async Task UpdateAsync(Book book) { _db.Books.Update(book); await _db.SaveChangesAsync(); }
        public async Task<bool> ExistsAsync(int id) => await _db.Books.AnyAsync(b => b.Id == id);
    }
}
