using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestFullApiDemo.Data;
using RestFullApiDemo.Helper;
using RestFullApiDemo.Models;

namespace RestFullApiDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoversController : ControllerBase
    {
        public readonly ApplicationDBContext _context;
        public CoversController(ApplicationDBContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<IActionResult> Post([FromForm] BookCover cover)
        {
            string imagePath = await FileHelper.UploadImage(cover.ImageFile);
            cover.ImageUrl = imagePath;

            await _context.BookCovers.AddAsync(cover);
            await _context.SaveChangesAsync();

            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpGet]
        public async Task<IActionResult> GetCovers(int? pageNumber, int? pageSize)
        {
            int currentPageNumber = pageNumber ?? 1;
            int currentPageSize = pageSize ?? 5;
            var covers = await (from cover in _context.BookCovers
                                select new
                                {
                                    Id = cover.Id,
                                    Name = cover.Title,
                                    ImageUrl = cover.ImageUrl,
                                    WritterId = cover.BookWritterId
                                }).ToListAsync();
            return Ok(covers.Skip((currentPageNumber-1)*currentPageSize).Take(currentPageSize));
        }
        [HttpGet("[action]")]
        public async Task<IActionResult> CoverDetails(int id)
        {
            var cover = await (_context.BookCovers.Include(x => x.Books)
                       .Where(y => y.Id == id).FirstOrDefaultAsync());

            return Ok(cover);
        }
    }
}
