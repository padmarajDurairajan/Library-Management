using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Title { get; set; } =  "";

        [Required, MaxLength(100)]
        public string Author { get; set; } = "";

        [MaxLength(20)]
        public string? Isbn { get; set; }

        public int AvailableCopies { get; set; } = 1;
    }
}
