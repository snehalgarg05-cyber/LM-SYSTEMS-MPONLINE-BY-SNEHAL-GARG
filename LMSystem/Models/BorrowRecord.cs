using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace LMSystem.Models
{
    public class BorrowRecord
    {
        [BindNever]
        public int BorrowRecordId { get; set; }

        [Required]
        public int BookId { get; set; }

        [ForeignKey(nameof(BookId))]
        public Book? Book { get; set; }

        [Required(ErrorMessage = "Borrower name is required")]
        [StringLength(150)]
        [Display(Name = "Borrower Name")]
        public string BorrowerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Enter a valid phone number")]
        [StringLength(20)]
        [Display(Name = "Phone Number")]
        public string BorrowerPhone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Enter a valid email address")]
        [StringLength(150)]
        [Display(Name = "Email (optional)")]
        public string? BorrowerEmail { get; set; }

        // BindNever: these are all set by server-side controller logic only.
        [BindNever]
        [Display(Name = "Borrow Date")]
        public DateTime BorrowDate { get; set; } = DateTime.Now;

        [BindNever]
        [Display(Name = "Due Date")]
        public DateTime DueDate { get; set; } = DateTime.Now.AddDays(14);

        [BindNever]
        [Display(Name = "Return Date")]
        public DateTime? ReturnDate { get; set; }

        [BindNever]
        public string Status { get; set; } = "Borrowed";
    }
}
