using LibraryManagement.Utilities.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }

        [Required(ErrorMessage = "BookTitle is required")]
        [MaxLength(200 , ErrorMessage = "BookTitle cannot be more than 200 characters")]
        public string? BookTitle { get; set;}
        public string? ISBN { get; set; }

        [Range(0,double.MaxValue,ErrorMessage = "Price cannot be less than 0")]
        public double? Price { get; set; }
        public string? Description { get; set; }

        [Required(ErrorMessage = "Category is required")]
        public BookCategory Category { get; set; }
        public string? BookLocation { get; set; }

        [Required(ErrorMessage = "Authors field is required")]
        public string? Authors { get; set; }

        public bool IsAvailable => BorrowHistory.All(b => b.ReturnDate != null);
        public string BookInfo => BookTitle + " -- " + ISBN;

        #region Relations
        //[ForeignKey("BookAuthor")]
        //public int AuthorId { get; set; }
        //public Author BookAuthor { get; set; } = new();
        //public int BookLocId { get; set; }
        //public BookLocation BookLocation { get; set; } = new();
        public List<BorrowedItem> BorrowHistory { get; set; } = new();
        #endregion
    }
}
