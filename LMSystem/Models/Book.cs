using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace LMSystem.Models
{
    public class Book
    {
        // BindNever: this must never be settable from user input / form posts.
        [BindNever]
        public int BookId { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author is required")]
        [StringLength(150)]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "ISBN is required")]
        [StringLength(20)]
        [RegularExpression(@"^[0-9\-]{10,20}$", ErrorMessage = "Enter a valid ISBN (digits and hyphens only).")]
        public string ISBN { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Category { get; set; }

        [StringLength(150)]
        public string? Publisher { get; set; }

        [Required(ErrorMessage = "Published date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Published Date")]
        public DateTime PublishedDate { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [StringLength(500)]
        [Display(Name = "Cover Image URL")]
        public string? ImageUrl { get; set; }

        // BindNever: availability is only ever flipped by server-side borrow/return logic.
        [BindNever]
        public bool IsAvailable { get; set; } = true;

        [BindNever]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
    }
}
