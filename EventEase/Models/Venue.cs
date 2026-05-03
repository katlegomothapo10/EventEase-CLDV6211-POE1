using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventEase.Models
{
    public class Venue
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public string Location { get; set; } = string.Empty;

        [Range(1, 10000)]
        public int Capacity { get; set; }

        // This stores the blob image filename
        public string? ImageFileName { get; set; }

        // This is for the file upload in the form
        [NotMapped]
        [Display(Name = "Venue Image")]
        public IFormFile? ImageFile { get; set; }

        // Helper to get the full image URL
        [NotMapped]
        public string? ImageUrl { get; set; }
    }
}