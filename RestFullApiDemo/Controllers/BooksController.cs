using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestFullApiDemo.Data;
using RestFullApiDemo.Helper;
using RestFullApiDemo.Models;

namespace RestFullApiDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        public readonly ApplicationDBContext _context;
        public BooksController(ApplicationDBContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<IActionResult> Post([FromForm] Book book)
        {
            book.ImageUrl = await FileHelper.UploadImage(book.ImageFile);
            book.BookUrl = await FileHelper.UploadBookFile(book.BookFile);
           
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();
            //Book Controller

            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpGet]
        public async Task<IActionResult> GetBooks(int? pageNumber, int? pageSize)
        {
            int currentPageNumber = pageNumber ?? 1;
            int currentPageSize = pageSize ?? 5;
            var books = await (from book in _context.Books
                               select new
                               {
                                   Id = book.Id,
                                   Title = book.Title,
                                   Description = book.Description,
                                   ImageUrl = book.ImageUrl,
                                   BookFile = book.BookFile

                               }).ToListAsync();
            return Ok(books.Skip((currentPageNumber-1)*currentPageSize).Take(currentPageSize));
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> BookDetails(int id)
        {
            var book = await (_context.Books
                .Where(x => x.Id == id).FirstOrDefaultAsync());

            return Ok(book);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> TrendingBooks()
        {
            var books = await (from book in _context.Books
                               where book.Trending == true
                               select new
                               {
                                   Id = book.Id,
                                   Title = book.Title,
                                   Description = book.Description,
                                   ImageUrl = book.ImageUrl,
                                   BookFile = book.BookFile
                               }).ToListAsync();
            return Ok(books);
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> NewBooks()
        {
            var books = await (from book in _context.Books
                               orderby book.CreatedDate descending
                               select new
                               {
                                   Id = book.Id,
                                   Title = book.Title,
                                   Description = book.Description,
                                   ImageUrl = book.ImageUrl,
                                   BookFile = book.BookFile
                               }).Take(5).ToListAsync();
            return Ok(books);
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> SearchBooks(string query)
        {
            var books = await (from book in _context.Books
                               where book.Title.StartsWith(query)
                               select new
                               {
                                   Id = book.Id,
                                   Title = book.Title,
                                   Description = book.Description,
                                   ImageUrl = book.ImageUrl,
                                   BookFile = book.BookFile
                               }).Take(5).ToListAsync();
                return Ok(books);
        }
    }
}
