
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public class BorrowRecord
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Borrower name is required.")]
        [StringLength(100)]
        public string BorrowerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Borrower phone is required.")]
        [StringLength(20, MinimumLength = 8,
            ErrorMessage = "Phone number must be between 8 and 20 characters.")]
        public string BorrowerPhone { get; set; } = string.Empty;

        [Required]
        public int BookId { get; set; }

        [ForeignKey("BookId")]
        public Book? Book { get; set; }

        [Required]
        public DateTime BorrowDate { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        [Required]
        public string Status { get; set; } = "Borrowed";
    }
}
