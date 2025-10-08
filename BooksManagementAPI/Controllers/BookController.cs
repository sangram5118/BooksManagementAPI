using BooksManagementAPI.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace BooksManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        public readonly IBooks _books;
        public BookController(IBooks books)
        {
            _books = books;
        }
        // GET api/<BookController>/5
        [HttpGet]
        public Task<IActionResult> GetAllBooks(int id)
        {
            return _books
        }
        // GET api/<BookController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }
    }
}
