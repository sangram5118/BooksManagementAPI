using BooksManagementAPI.Data;
using BooksManagementAPI.Model;
using BooksManagementAPI.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace BooksManagementAPI.Repository.ServiceRepository
{
    public class ServiceBooks : IBooks
    {
        public readonly ApplicationDbContext _dbContext;
        public ServiceBooks(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<Books> GetBooks()
        {
            return  await _dbContext.AllBooks.ToListAsync();
            
        }

        Task<Books> IBooks.GetBooks(int Id)
        {
            throw new NotImplementedException();
        }
    }
}
