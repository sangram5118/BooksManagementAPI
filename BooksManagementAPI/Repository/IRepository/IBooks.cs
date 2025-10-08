using BooksManagementAPI.Model;

namespace BooksManagementAPI.Repository.IRepository
{
    public interface IBooks
    {
        public Task<Books> GetBooks();
        public Task<Books> GetBooks(int Id);
      
    }
}
