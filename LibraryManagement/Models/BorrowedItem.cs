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
    public class BorrowedItem
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "BorrowDate is required")]
        public DateTime BorrowDate { get; set; }

        [Required(ErrorMessage = "DueDate is required")]
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public BorrowStatus Status { get; set; }
        public bool IsOverdue => DueDate < DateTime.Now;     


        #region Relations
        [ForeignKey("Book")]
        public int BookId { get; set; }
        public Book? Book { get; set; } 

        [ForeignKey("BorrowTransaction")]
        public int TransactionId { get; set; }
        public BorrowTransaction? BorrowTransaction { get; set; } 
        #endregion
    }
}
