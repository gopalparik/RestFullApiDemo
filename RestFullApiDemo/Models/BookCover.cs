using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestFullApiDemo.Models
{
    public class BookCover
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public string? ImageUrl { get; set; }
        [NotMapped]
        public IFormFile ImageFile { get; set; }
        public int? BookWritterId { get; set; }
        public BookWritter? BookWritter { get; set; } 
        public ICollection<Book>? Books { get; set; } = new List<Book>();
    }
}
