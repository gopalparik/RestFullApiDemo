using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestFullApiDemo.Data;
using RestFullApiDemo.Models;

namespace RestFullApiDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WrittersController : ControllerBase
    {
        public readonly ApplicationDBContext _context;
        public WrittersController(ApplicationDBContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<IActionResult> Post([FromForm] BookWritter writter)
        {
            writter.ImageUrl = await Helper.FileHelper.UploadImage(writter.ImageFile);
            
            await _context.BookWritters.AddAsync(writter);
            await _context.SaveChangesAsync();

            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpGet]
        public async Task<IActionResult> Get(int? pageSize,int? pageNumber)
        {
            int currentPageNumber = pageNumber ?? 1;
            int currentPageSize = pageSize ?? 5;
            var writters = await (from writer in _context.BookWritters
                                  select new
                                  {
                                      Id = writer.Id,
                                      Name = writer.Name,
                                      ImageUrl = writer.ImageUrl,

                                  }).ToListAsync();
            return Ok(writters.Skip((currentPageNumber-1)*currentPageSize).Take(currentPageSize));
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> WritterDetails(int id)
        {
            var writter = await (_context.BookWritters.Include(x => x.Books)
                      .Where(x => x.Id == id).FirstOrDefaultAsync());
            return Ok(writter);
        }
    }
}
