using BooksManagementAPI.DTOs;
using BooksManagementAPI.Models;
using BooksManagementAPI.Repositories;
using BooksManagementAPI.Services;

namespace BooksApi.Services {
    public class BookService : IBookService {
        private readonly IBookRepository _repo;
        public BookService(IBookRepository repo) { _repo = repo; }

        public async Task<BookReadDto> CreateAsync(BookCreateDto dto) {
            var book = new Book { Title = dto.Title, Author = dto.Author, PublishedYear = dto.PublishedYear };
            await _repo.AddAsync(book);
            return new BookReadDto { Id = book.Id, Title = book.Title, Author = book.Author, PublishedYear = book.PublishedYear };
        }
        public async Task<bool> DeleteAsync(int id) {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;
            await _repo.DeleteAsync(existing);
            return true;
        }
        public async Task<IEnumerable<BookReadDto>> GetAllAsync() {
            var list = await _repo.GetAllAsync();
            return list.Select(b => new BookReadDto { Id = b.Id, Title = b.Title, Author = b.Author, PublishedYear = b.PublishedYear });
        }
        public async Task<BookReadDto?> GetByIdAsync(int id) {
            var b = await _repo.GetByIdAsync(id);
            if (b == null) return null;
            return new BookReadDto { Id = b.Id, Title = b.Title, Author = b.Author, PublishedYear = b.PublishedYear };
        }
        public async Task<bool> UpdateAsync(int id, BookUpdateDto dto) {
            var book = await _repo.GetByIdAsync(id);
            if (book == null) return false;
            book.Title = dto.Title;
            book.Author = dto.Author;
            book.PublishedYear = dto.PublishedYear;
            await _repo.UpdateAsync(book);
            return true;
        }
    }
}
