using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission6_Nottingham.Models
{
    public class Movie
    {
        [Key]
        [Required]
        public int MovieId { get; set; }

        [ForeignKey("CategoryId")]
        public int? CategoryId { get; set; }
        public Category CategoryName { get; set; }

        [Required(ErrorMessage = "Title is required.")]

        public string Title { get; set; }
        [Required(ErrorMessage = "Year is required.")]

        public string? Year { get; set; }
        //[Required(ErrorMessage = "Director is required.")]

        public string? Director { get; set; }
        [Required(ErrorMessage = "Rating is required.")]

        public string? Rating { get; set; }
        public bool Edited { get; set; }

        public string? LentTo { get; set; }
        public bool CopiedToPlex { get; set; }
        [MaxLength(25)]
        public string? Notes { get; set; }

    }
}
