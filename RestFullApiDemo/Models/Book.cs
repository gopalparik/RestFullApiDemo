using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace RestFullApiDemo.Models
{
    public class Book
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public string Description { get; set; }
        public string? ImageUrl { get; set; }
        public string? BookUrl { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public string ISBNNumber { get; set; }
        public bool Trending { get; set; }
        [NotMapped]
        public IFormFile ImageFile { get; set; }
        [NotMapped]
        public IFormFile BookFile { get; set; }
        public int? BookWritterId { get; set; }
        [JsonIgnore]
        public BookWritter? BookWritter { get; set; }
        public int BookCoverId { get; set; }
        [JsonIgnore]
        public BookCover? BookCover { get; set; }
    }
}
